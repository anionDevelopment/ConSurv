using System;

namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for a recorded video-file of a camera.</summary>
    public class VideoFileDTO
    {
        /// <summary>The plain file-name of the recording.</summary>
        public string Filename { get; set; }

        /// <summary>The moment at which the recording was started.</summary>
        public DateTimeOffset Timestamp { get; set; }

        /// <summary>The duration of the recording in seconds, or <see langword="null"/> if it is unknown because the recording was not finished properly.</summary>
        public double? DurationInSeconds { get; set; }

        /// <summary>Initializes a new instance of <see cref="VideoFileDTO"/>.</summary>
        /// <param name="filename">The plain file-name of the recording.</param>
        /// <param name="timestamp">The moment at which the recording was started.</param>
        /// <param name="durationInSeconds">The duration of the recording in seconds, or <see langword="null"/> if it is unknown.</param>
        public VideoFileDTO(string filename, DateTimeOffset timestamp, double? durationInSeconds)
        {
            this.Filename = filename;
            this.Timestamp = timestamp;
            this.DurationInSeconds = durationInSeconds;
        }
    }
}
