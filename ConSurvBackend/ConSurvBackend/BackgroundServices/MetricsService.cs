using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Misc.Logger;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.BaseServices;
using GRYLibrary.Core.APIServer.Settings;
using System;

namespace ConSurvBackend.Core.BackgroundServices
{
    public class MetricsService : IteratingBackgroundService, IMetricsService
    {
        private readonly IBusinessLogicService _CameraService;
        private readonly IBusinessMetrics _BusinessMetrics;
        /// <summary>
        /// Initializes a new instance of <see cref="MetricsService"/>.
        /// </summary>
        /// <param name="constants">Application-wide constants used to retrieve the execution mode.</param>
        /// <param name="logger">Logger passed to the base class.</param>
        /// <param name="cameraService">Service used to query the current state of the cameras and recordings.</param>
        /// <param name="businessMetrics">The business-level metrics which are updated by this service.</param>
        public MetricsService(IApplicationConstants<CodeUnitSpecificConstants> constants, IMetricsServiceLog logger, IBusinessLogicService cameraService, IBusinessMetrics businessMetrics) : base(constants.ExecutionMode, logger.Logger)
        {
            this.Enabled = true;
            this.AdditionalDelay = TimeSpan.FromMinutes(1);
            this._CameraService = cameraService;
            this._BusinessMetrics = businessMetrics;
        }

        /// <summary>
        /// Queries the current state of the cameras and recordings and updates the business-level gauges.
        /// The motion-events are not updated here because they are counted at the moment they are detected.
        /// Any exception raised during the calculation is caught and logged without propagating.
        /// </summary>
        public void CalculateHealthAndMetrics()
        {
            try
            {
                this._BusinessMetrics.SetAmountOfDefinedCameras(this._CameraService.GetAllCameras().Count);
                this._BusinessMetrics.SetAmountOfStreamingCameras(this._CameraService.GetAmountOfStreamingCameras());
                this._BusinessMetrics.SetSizeOfRecordings(this._CameraService.GetSizeOfAllRecordingsInBytes());
            }
            catch (Exception exception)
            {
                this._Logger.Log("Error while calculating metrics", exception);
            }
        }

        /// <inheritdoc />
        protected override void Run()
        {
            this.CalculateHealthAndMetrics();
        }
        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                //add dispose logic here if required
            }
            base.Dispose(disposing);
        }
    }
}
