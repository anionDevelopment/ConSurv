using ConSurvBackend.Core.Model.Base;

namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>
    /// Data transfer object that carries the fields a client wishes to update for an existing camera.
    /// </summary>
    public class UpdateCameraDTO
    {
        public string CameraId { get; set; }
        public string Name { get; set; }
        public UpdateVideoInformationDTO VideoInformationDTO { get; set; }
        public RecordModeDTO RecordModeDTO { get; set; }

        /// <summary>
        /// Maps the DTO fields to a fully initialized <see cref="Camera"/> domain object
        /// that can replace the currently stored camera configuration.
        /// </summary>
        /// <param name="current">The camera as it is currently stored. The values which a client can not read and
        /// which it did not provide (see <see cref="UpdateVideoInformationDTO"/>) are kept from it.</param>
        /// <returns>A new <see cref="Camera"/> instance reflecting the requested update.</returns>
        internal Camera ToCamera(Camera current)
        {
            return new Camera(this.CameraId, this.Name)
            {
                Id = this.CameraId,
                Name = this.Name,
                VideoInformation = this.VideoInformationDTO.ApplyTo(current.VideoInformation),
                RecordMode= this.RecordModeDTO.ToRecordMode(),
            };
        }
    }
}
