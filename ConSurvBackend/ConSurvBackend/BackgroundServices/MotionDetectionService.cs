using ConSurvBackend.Core.Configuration;
using ConSurvBackend.Core.Misc.Logger;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.Internals;
using ConSurvBackend.Core.MotionDetection;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.BaseServices;
using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities.InitializationStates;
using GRYLibrary.Core.Logging.GRYLogger;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace ConSurvBackend.Core.BackgroundServices
{
    /// <summary>
    /// Keeps the configured <see cref="IMotionDetector"/> running for every camera whose stream is available
    /// and reacts to the motion it reports.
    /// </summary>
    public class MotionDetectionService : IteratingBackgroundService, IMotionDetectionService
    {
        private readonly IBusinessLogicService _CameraService;
        private readonly IRuntimeData _RuntimeData;
        private readonly IInitializationService<CommandlineParameter> _InitializationService;
        private readonly CommandlineParameter _CommandlineParameter;
        private readonly IMotionDetector _MotionDetector;
        private readonly IAuditLog _AuditLog;
        private readonly IBusinessMetrics _BusinessMetrics;
        private readonly IGRYLog _Log;
        private readonly ConcurrentDictionary<string/*camera-id*/, Camera> _CamerasUnderObservation = new ConcurrentDictionary<string, Camera>();
        private readonly Dictionary<string/*camera-id*/, string/*stream-url*/> _StreamUrlsInUse = new Dictionary<string, string>();

        /// <summary>
        /// Initializes a new instance of <see cref="MotionDetectionService"/> with all required dependencies.
        /// </summary>
        /// <param name="constants">Application-wide constants used to retrieve the execution mode.</param>
        /// <param name="logger">Logger passed to the base class.</param>
        /// <param name="cameraService">Service used to enumerate all configured cameras.</param>
        /// <param name="runtimeData">Shared in-memory runtime state containing the streams of the cameras.</param>
        /// <param name="initializationService">Service that tracks the application initialization state.</param>
        /// <param name="commandlineParameter">Parsed command-line parameters; used to check whether a real run is active.</param>
        /// <param name="configuration">Persisted configuration which defines the motion-detector.</param>
        /// <param name="auditLog">Audit log used to record detected motion events.</param>
        /// <param name="businessMetrics">Business-level metrics used to count detected motion events.</param>
        public MotionDetectionService(IApplicationConstants constants, IMotionDetectionServiceLog logger, IBusinessLogicService cameraService, IRuntimeData runtimeData, IInitializationService<CommandlineParameter> initializationService, CommandlineParameter commandlineParameter, IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> configuration, IAuditLog auditLog, IBusinessMetrics businessMetrics) : base(constants.ExecutionMode, logger.Logger)
        {
            this.Enabled = true;
            this.AdditionalDelay = TimeSpan.FromSeconds(2);
            this._CameraService = cameraService;
            this._RuntimeData = runtimeData;
            this._InitializationService = initializationService;
            this._CommandlineParameter = commandlineParameter;
            this._AuditLog = auditLog;
            this._BusinessMetrics = businessMetrics;
            this._Log = logger.Logger;
            this._MotionDetector = configuration.ApplicationSpecificConfiguration.MotionDetector;
            this._MotionDetector.MotionStateChanged += this.OnMotionStateChanged;
            this._MotionDetector.DetectionFailed += this.OnDetectionFailed;
        }

        /// <inheritdoc />
        protected override void Run()
        {
            if (!(this._CommandlineParameter.RealRun && this._InitializationService.GetInitializationState() is Initialized))
            {
                return;
            }
            IDictionary<string, Camera> cameras = this._CameraService.GetAllCameras();
            foreach (string cameraId in this._StreamUrlsInUse.Keys.Where(id => !cameras.ContainsKey(id)).ToList())
            {
                this.StopDetection(cameraId);
            }
            foreach (Camera camera in cameras.Values)
            {
                //motion is only detected for the cameras for which it is enabled.
                string? streamUrl = camera.MotionDetectionIsEnabled ? this.GetStreamUrlIfAvailable(camera.Id) : null;
                if (streamUrl is null)
                {
                    this.StopDetection(camera.Id);
                }
                else if (!this._StreamUrlsInUse.TryGetValue(camera.Id, out string? urlInUse) || urlInUse != streamUrl)
                {
                    this._CamerasUnderObservation[camera.Id] = camera;
                    this._StreamUrlsInUse[camera.Id] = streamUrl;
                    this._MotionDetector.StartDetection(camera.Id, streamUrl);
                }
            }
        }

        private string? GetStreamUrlIfAvailable(string cameraId)
        {
            if (this._RuntimeData.InternalsAreAvailable(cameraId) && this._RuntimeData.GetCameraInternals(cameraId) is Available available)
            {
                return available.MediaMTXURL;
            }
            return null;
        }

        private void StopDetection(string cameraId)
        {
            if (this._StreamUrlsInUse.Remove(cameraId))
            {
                this._MotionDetector.StopDetection(cameraId);
                this._CamerasUnderObservation.TryRemove(cameraId, out _);
            }
        }

        private void OnMotionStateChanged(object? sender, MotionStateChangedEventArgs e)
        {
            if (!this._CamerasUnderObservation.TryGetValue(e.CameraId, out Camera? camera))
            {
                return;
            }
            if (e.MotionDetected)
            {
                this._AuditLog.Logger.Log($"Motion detected for camera '{camera.Name}'. (Camera-id: {camera.Id})");
                this._BusinessMetrics.RegisterMotionEvent(camera);
                this.StoreMotionDetection(camera, e.Timestamp);
            }
            else
            {
                this._AuditLog.Logger.Log($"Motion ended for camera '{camera.Name}'. (Camera-id: {camera.Id})");
            }
        }

        /// <summary>Stores the moment of a detected motion, so that it can be retrieved afterwards when which camera detected motion.</summary>
        /// <remarks>A failure is only logged, because it must not stop the motion-detector which raised the event.</remarks>
        private void StoreMotionDetection(Camera camera, DateTimeOffset detectedMoment)
        {
            try
            {
                this._CameraService.AddMotionDetection(camera.Id, detectedMoment);
            }
            catch (Exception exception)
            {
                this._Log.Log($"The motion which was detected for camera '{camera.Id}' could not be stored.", exception, LogLevel.Error);
            }
        }

        private void OnDetectionFailed(object? sender, MotionDetectionFailedEventArgs e)
        {
            this._Log.Log($"The motion-detection for camera '{e.CameraId}' failed and will be retried: {e.Exception.Message}", LogLevel.Warning);
        }

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this._MotionDetector.MotionStateChanged -= this.OnMotionStateChanged;
                this._MotionDetector.DetectionFailed -= this.OnDetectionFailed;
                this._MotionDetector.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
