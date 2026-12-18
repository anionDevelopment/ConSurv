namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>
    /// Data transfer object for the video-source configuration of a camera which is sent to clients.
    /// It carries only what a client needs to know and deliberately has no property for the stream-URL (it can contain a
    /// username and a password), the ONVIF-address or the ONVIF-password: those are secrets of the camera which the
    /// server must never send to a client under any circumstances (see the specification "security-architecture").
    /// A client sets them with <see cref="UpdateVideoInformationDTO"/>.
    /// </summary>
    public class VideoInformationDTO
    {
        public bool SupportsPTZViaONVIF { get; set; }
        public string? ONVIFUsername { get; set; }
    }
}
