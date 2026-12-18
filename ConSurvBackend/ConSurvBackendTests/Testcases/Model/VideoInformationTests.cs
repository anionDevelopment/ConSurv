using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Model.RecordModes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace ConSurvBackend.Tests.Testcases.Model
{
    [TestClass]
    public class VideoInformationTests
    {
        private const string StreamUrlWithPassword = "rtsp://tpuser:StreamSecret123@cam.example.com/stream";
        private const string OnvifUrl = "http://cam.example.com:2020";
        private const string OnvifPassword = "OnvifSecret456";

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ToDTO_MapsTheFieldsWhichCanBeShared()
        {
            // arrange
            VideoInformation videoInformation = new VideoInformation
            {
                StreamURL = StreamUrlWithPassword,
                SupportsPTZViaONVIF = true,
                ONVIFUrl = OnvifUrl,
                ONVIFUsername = "admin",
                ONVIFPassword = OnvifPassword,
            };

            // act
            VideoInformationDTO result = videoInformation.ToDTO();

            // assert
            Assert.IsTrue(result.SupportsPTZViaONVIF);
            Assert.AreEqual("admin", result.ONVIFUsername);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ToDTO_NeverContainsASecretOfTheCamera()
        {
            // arrange
            VideoInformation videoInformation = new VideoInformation
            {
                StreamURL = StreamUrlWithPassword,
                Certificate = "this-must-not-leak",
                SupportsPTZViaONVIF = true,
                ONVIFUrl = OnvifUrl,
                ONVIFUsername = "admin",
                ONVIFPassword = OnvifPassword,
            };

            // act
            string json = System.Text.Json.JsonSerializer.Serialize(videoInformation.ToDTO());

            // assert
            foreach (string secret in new string[] { StreamUrlWithPassword, "StreamSecret123", "cam.example.com", "this-must-not-leak", OnvifUrl, OnvifPassword })
            {
                Assert.IsFalse(json.Contains(secret), $"The serialized DTO contains \"{secret}\": {json}");
            }
            Assert.IsFalse(typeof(VideoInformationDTO).GetProperties().Any(property => property.Name is "StreamURL" or "ONVIFUrl" or "ONVIFPassword" or "Certificate"));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CameraDTO_NeverContainsASecretOfTheCamera()
        {
            // arrange
            CameraDTO cameraDTO = new CameraDTO()
            {
                CameraId = "cam-001",
                Name = "Entrance cam",
                VideoInformationDTO = new VideoInformation
                {
                    StreamURL = StreamUrlWithPassword,
                    ONVIFUrl = OnvifUrl,
                    ONVIFPassword = OnvifPassword,
                }.ToDTO(),
            };

            // act
            string json = System.Text.Json.JsonSerializer.Serialize(cameraDTO);

            // assert
            foreach (string secret in new string[] { "StreamSecret123", "rtsp://", OnvifUrl, OnvifPassword })
            {
                Assert.IsFalse(json.Contains(secret), $"The serialized DTO contains \"{secret}\": {json}");
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UpdateVideoInformationDTO_ApplyTo_TakesTheProvidedValues()
        {
            // arrange
            VideoInformation current = new VideoInformation { StreamURL = "rtsp://old", ONVIFUrl = "http://old", ONVIFUsername = "old", ONVIFPassword = "old", Certificate = "certificate" };
            UpdateVideoInformationDTO dto = new UpdateVideoInformationDTO
            {
                StreamURL = StreamUrlWithPassword,
                SupportsPTZViaONVIF = true,
                ONVIFUrl = OnvifUrl,
                ONVIFUsername = "admin",
                ONVIFPassword = OnvifPassword,
            };

            // act
            VideoInformation result = dto.ApplyTo(current);

            // assert
            Assert.AreEqual(StreamUrlWithPassword, result.StreamURL);
            Assert.IsTrue(result.SupportsPTZViaONVIF);
            Assert.AreEqual(OnvifUrl, result.ONVIFUrl);
            Assert.AreEqual("admin", result.ONVIFUsername);
            Assert.AreEqual(OnvifPassword, result.ONVIFPassword);
            Assert.AreEqual("certificate", result.Certificate);
            Assert.AreEqual("rtsp://old", current.StreamURL);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(null)]
        [DataRow("")]
        public void UpdateVideoInformationDTO_ApplyTo_KeepsTheSecretsWhichAreNotProvided(string? notProvided)
        {
            // arrange
            VideoInformation current = new VideoInformation { StreamURL = StreamUrlWithPassword, ONVIFUrl = OnvifUrl, ONVIFPassword = OnvifPassword };
            UpdateVideoInformationDTO dto = new UpdateVideoInformationDTO
            {
                StreamURL = notProvided,
                SupportsPTZViaONVIF = true,
                ONVIFUrl = notProvided,
                ONVIFUsername = "admin",
                ONVIFPassword = notProvided,
            };

            // act
            VideoInformation result = dto.ApplyTo(current);

            // assert
            Assert.AreEqual(StreamUrlWithPassword, result.StreamURL);
            Assert.AreEqual(OnvifUrl, result.ONVIFUrl);
            Assert.AreEqual(OnvifPassword, result.ONVIFPassword);
            Assert.AreEqual("admin", result.ONVIFUsername);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UpdateCameraDTO_ToCamera_MapsAllFieldsAndKeepsTheSecretsWhichAreNotProvided()
        {
            // arrange
            string cameraId = "cam-001";
            Camera current = new Camera(cameraId, "Old name");
            current.VideoInformation.StreamURL = StreamUrlWithPassword;
            UpdateCameraDTO dto = new UpdateCameraDTO
            {
                CameraId = cameraId,
                Name = "Entrance cam",
                VideoInformationDTO = new UpdateVideoInformationDTO
                {
                    SupportsPTZViaONVIF = true,
                    ONVIFUrl = OnvifUrl,
                },
                RecordModeDTO = new RecordModeDTO { RecordMode = nameof(RecordAlways) },
            };

            // act
            Camera result = dto.ToCamera(current);

            // assert
            Assert.AreEqual(cameraId, result.Id);
            Assert.AreEqual("Entrance cam", result.Name);
            Assert.IsInstanceOfType(result.RecordMode, typeof(RecordAlways));
            Assert.AreEqual(StreamUrlWithPassword, result.VideoInformation.StreamURL);
            Assert.IsTrue(result.VideoInformation.SupportsPTZViaONVIF);
            Assert.AreEqual(OnvifUrl, result.VideoInformation.ONVIFUrl);
        }
    }
}
