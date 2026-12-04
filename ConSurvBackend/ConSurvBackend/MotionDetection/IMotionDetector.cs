using System;

namespace ConSurvBackend.Core.MotionDetection
{
    /// <summary>
    /// Detects motion in the stream of cameras. The implementation which is used is chosen by the value of
    /// <c>MotionDetector</c> in the configuration-file; the parameters of an implementation are its public properties.
    /// </summary>
    /// <remarks>
    /// Implementations are used as configuration-objects and as runtime-objects at the same time. Everything which
    /// belongs to the runtime must not be a public property with a setter, because such properties are written into the configuration-file.
    /// </remarks>
    public interface IMotionDetector : IDisposable
    {
        /// <summary>
        /// Is raised when the motion of a camera starts or ends. The event is raised on a thread of the detector.
        /// </summary>
        event EventHandler<MotionStateChangedEventArgs>? MotionStateChanged;

        /// <summary>
        /// Is raised when the analysis of a camera failed. The detector tries again after a delay as long as the detection is not stopped.
        /// </summary>
        event EventHandler<MotionDetectionFailedEventArgs>? DetectionFailed;

        /// <summary>
        /// Starts to analyze the stream of a camera. Does nothing if the camera is already analyzed with the same stream-url.
        /// </summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="streamUrl">The (internal) url of the stream which should be analyzed.</param>
        void StartDetection(string cameraId, string streamUrl);

        /// <summary>
        /// Stops the analysis of a camera. Raises <see cref="MotionStateChanged"/> if the camera currently shows motion. Does nothing if the camera is not analyzed.
        /// </summary>
        /// <param name="cameraId">The id of the camera.</param>
        void StopDetection(string cameraId);

        /// <summary>
        /// Returns whether the stream of the camera is currently analyzed.
        /// </summary>
        /// <param name="cameraId">The id of the camera.</param>
        bool IsDetecting(string cameraId);

        /// <summary>
        /// Returns whether the camera currently shows motion.
        /// </summary>
        /// <param name="cameraId">The id of the camera.</param>
        bool IsMotionDetected(string cameraId);
    }

    /// <summary>
    /// Describes a change of the motion-state of a camera.
    /// </summary>
    public class MotionStateChangedEventArgs : EventArgs
    {
        public MotionStateChangedEventArgs(string cameraId, bool motionDetected, DateTimeOffset timestamp)
        {
            this.CameraId = cameraId;
            this.MotionDetected = motionDetected;
            this.Timestamp = timestamp;
        }

        public string CameraId { get; }

        /// <summary><see langword="true"/> if the motion started, <see langword="false"/> if it ended.</summary>
        public bool MotionDetected { get; }

        public DateTimeOffset Timestamp { get; }
    }

    /// <summary>
    /// Describes a failed analysis of a camera.
    /// </summary>
    public class MotionDetectionFailedEventArgs : EventArgs
    {
        public MotionDetectionFailedEventArgs(string cameraId, Exception exception)
        {
            this.CameraId = cameraId;
            this.Exception = exception;
        }

        public string CameraId { get; }

        public Exception Exception { get; }
    }
}
