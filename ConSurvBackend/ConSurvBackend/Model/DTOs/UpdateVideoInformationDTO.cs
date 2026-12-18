using ConSurvBackend.Core.Model.Base;

namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>
    /// Data transfer object with which a client changes the video-source configuration of a camera. It is only ever
    /// received by the server and never sent, because the stream-URL, the ONVIF-address and the ONVIF-password must
    /// not leave the server (see <see cref="VideoInformationDTO"/>).
    /// A client can not read the current values, so a secret which is <see langword="null"/> or empty is not changed.
    /// </summary>
    public class UpdateVideoInformationDTO
    {
        public string? StreamURL { get; set; }
        public bool SupportsPTZViaONVIF { get; set; }
        public string? ONVIFUrl { get; set; }
        public string? ONVIFUsername { get; set; }
        public string? ONVIFPassword { get; set; }

        /// <summary>
        /// Applies the requested change to the video-source configuration which is currently stored.
        /// </summary>
        /// <param name="current">The stored configuration. It is not modified.</param>
        /// <returns>A new configuration: the stream-URL, the ONVIF-address and the ONVIF-password are taken from this
        /// DTO if it provides a value and are kept from <paramref name="current"/> otherwise; everything else (also
        /// the certificate, which a client can not set) is kept or taken from this DTO respectively.</returns>
        internal VideoInformation ApplyTo(VideoInformation current)
        {
            return new VideoInformation()
            {
                StreamURL = KeepIfEmpty(this.StreamURL, current.StreamURL)!,
                Certificate = current.Certificate,
                SupportsPTZViaONVIF = this.SupportsPTZViaONVIF,
                ONVIFUrl = KeepIfEmpty(this.ONVIFUrl, current.ONVIFUrl),
                ONVIFUsername = this.ONVIFUsername,
                ONVIFPassword = KeepIfEmpty(this.ONVIFPassword, current.ONVIFPassword),
            };
        }

        private static string? KeepIfEmpty(string? requested, string? current)
        {
            return string.IsNullOrEmpty(requested) ? current : requested;
        }
    }
}
