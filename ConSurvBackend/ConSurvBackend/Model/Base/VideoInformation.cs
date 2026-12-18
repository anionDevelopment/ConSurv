using ConSurvBackend.Core.Model.DTOs;

namespace ConSurvBackend.Core.Model.Base
{
    /// <summary>
    /// Stores the video-source configuration for a camera, including the stream URL,
    /// an optional TLS certificate, and whether ONVIF PTZ control is available.
    /// </summary>
    public class VideoInformation
    {
        public string StreamURL { get; set; }
        public string? Certificate { get; set; }
        public bool SupportsPTZViaONVIF { get; internal set; }
        public string? ONVIFUrl { get; set; }
        public string? ONVIFUsername { get; set; }
        public string? ONVIFPassword { get; set; }

        /// <summary>
        /// Projects this instance into a <see cref="VideoInformationDTO"/> for client transfer.
        /// The secrets (<see cref="StreamURL"/>, <see cref="Certificate"/>, <see cref="ONVIFUrl"/> and
        /// <see cref="ONVIFPassword"/>) are intentionally excluded from the DTO, which has no property for them.
        /// </summary>
        /// <returns>A DTO containing the video information which can be shared with a client.</returns>
        public VideoInformationDTO ToDTO()
        {
            VideoInformationDTO result = new VideoInformationDTO()
            {
                SupportsPTZViaONVIF = this.SupportsPTZViaONVIF,
                ONVIFUsername = this.ONVIFUsername,
            };
            return result;
        }
    }
}
