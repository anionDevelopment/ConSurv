using ConSurvBackend.Core.Model.Base;

namespace ConSurvBackend.Core.Services
{
    /// <summary>
    /// Holds the business-level Prometheus-metrics of ConSurv, so that every part of the application which produces
    /// a value of such a metric reports it at one central place.
    /// </summary>
    public interface IBusinessMetrics
    {
        /// <summary>
        /// Sets the amount of cameras which are defined in ConSurv.
        /// </summary>
        /// <param name="amountOfDefinedCameras">The amount of defined cameras.</param>
        public void SetAmountOfDefinedCameras(int amountOfDefinedCameras);

        /// <summary>
        /// Sets the amount of cameras which currently provide a stream.
        /// </summary>
        /// <param name="amountOfStreamingCameras">The amount of cameras which currently provide a stream.</param>
        public void SetAmountOfStreamingCameras(int amountOfStreamingCameras);

        /// <summary>
        /// Sets the disk-space which is used by all recordings of all cameras.
        /// </summary>
        /// <param name="sizeInBytes">The used disk-space in bytes.</param>
        public void SetSizeOfRecordings(long sizeInBytes);

        /// <summary>
        /// Counts one detected motion-event of the given camera.
        /// </summary>
        /// <param name="camera">The camera which detected the motion.</param>
        public void RegisterMotionEvent(Camera camera);
    }
}
