using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Model.Base;
using Prometheus;

namespace ConSurvBackend.Core.Services
{
    /// <summary>
    /// Implements <see cref="IBusinessMetrics"/> using the default registry of prometheus-net, so that the metrics are
    /// published by the metrics-endpoint of the application.
    /// </summary>
    public class BusinessMetrics : IBusinessMetrics
    {
        private readonly Gauge _DefinedCameras;
        private readonly Gauge _StreamingCameras;
        private readonly Gauge _RecordingsSize;
        private readonly Counter _MotionEvents;

        /// <summary>
        /// Initializes a new instance of <see cref="BusinessMetrics"/> and registers all business-level metrics.
        /// </summary>
        public BusinessMetrics()
        {
            this._DefinedCameras = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameDefinedCameras, "Amount of cameras which are defined in ConSurv.");
            this._StreamingCameras = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameStreamingCameras, "Amount of cameras which currently provide a stream.");
            this._RecordingsSize = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameRecordingsSize, "Disk-space in bytes which is used by the recordings of all cameras.");
            this._MotionEvents = Metrics.CreateCounter(CodeUnitSpecificConstants.MetricsNameMotionEvents, "Amount of detected motion-events per camera.", CodeUnitSpecificConstants.MetricsLabelCameraId, CodeUnitSpecificConstants.MetricsLabelCameraName);
        }

        /// <inheritdoc />
        public void SetAmountOfDefinedCameras(int amountOfDefinedCameras)
        {
            this._DefinedCameras.Set(amountOfDefinedCameras);
        }

        /// <inheritdoc />
        public void SetAmountOfStreamingCameras(int amountOfStreamingCameras)
        {
            this._StreamingCameras.Set(amountOfStreamingCameras);
        }

        /// <inheritdoc />
        public void SetSizeOfRecordings(long sizeInBytes)
        {
            this._RecordingsSize.Set(sizeInBytes);
        }

        /// <inheritdoc />
        public void RegisterMotionEvent(Camera camera)
        {
            this._MotionEvents.WithLabels(camera.Id, camera.Name).Inc();
        }
    }
}
