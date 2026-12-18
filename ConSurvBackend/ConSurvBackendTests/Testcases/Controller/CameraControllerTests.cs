using ConSurvBackend.Core.Controller;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Model.RecordModes;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.Services.Logger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace ConSurvBackend.Tests.Testcases.Controller
{
    [TestClass]
    public class CameraControllerTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestCreateCamera()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            cameraServiceMock.Setup(mock => mock.CreateCamera("NewCamera", "rtsp://mycamera.example.com/stream")).Returns(cameraId);
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.CreateCamera();

            // assert
            OkObjectResult? okObjectResult = actualResult as OkObjectResult;
            Assert.IsNotNull(okObjectResult);
            Assert.AreEqual(cameraId, (string?)okObjectResult.Value);
            cameraServiceMock.Verify(mock => mock.CreateCamera("NewCamera", "rtsp://mycamera.example.com/stream"));
            cameraServiceMock.VerifyNoOtherCalls();
        }

        private static CameraController GetController(Mock<IBusinessLogicService> cameraServiceMock)
        {
            return new CameraController(ServerLog.GetTransientLog(), new Mock<IPersistence>().Object, cameraServiceMock.Object, new Mock<IRuntimeData>(MockBehavior.Strict).Object);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(true)]
        [DataRow(false)]
        public void GetMotionDetectionIsEnabled_ReturnsTheValueOfTheCamera(bool motionDetectionIsEnabled)
        {
            // arrange
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            cameraServiceMock.Setup(mock => mock.GetCameraById("camera1")).Returns(new Camera("camera1", "name") { MotionDetectionIsEnabled = motionDetectionIsEnabled });

            // act
            IActionResult actualResult = GetController(cameraServiceMock).GetMotionDetectionIsEnabled("camera1");

            // assert
            Assert.AreEqual(motionDetectionIsEnabled, (bool?)(actualResult as OkObjectResult)?.Value);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void SetMotionDetectionIsEnabled_PassesTheValueToTheBusinessLogic()
        {
            // arrange
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            cameraServiceMock.Setup(mock => mock.SetMotionDetectionIsEnabled("camera1", false));

            // act
            IActionResult actualResult = GetController(cameraServiceMock).SetMotionDetectionIsEnabled("camera1", false);

            // assert
            Assert.IsInstanceOfType<OkResult>(actualResult);
            cameraServiceMock.Verify(mock => mock.SetMotionDetectionIsEnabled("camera1", false), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void GetMotionDetections_PassesTheTimeFrameAndReturnsTheMoments()
        {
            // arrange
            DateTimeOffset from = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
            DateTimeOffset until = new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero);
            DateTimeOffset[] moments = new[] { from.AddHours(1), from.AddHours(2) };
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            cameraServiceMock.Setup(mock => mock.GetMotionDetections("camera1", from, until)).Returns(new List<DateTimeOffset>(moments));
            cameraServiceMock.Setup(mock => mock.GetMotionDetections("camera1", null, null)).Returns(new List<DateTimeOffset>());

            // act
            IActionResult resultWithTimeFrame = GetController(cameraServiceMock).GetMotionDetections("camera1", from, until);
            IActionResult resultWithoutTimeFrame = GetController(cameraServiceMock).GetMotionDetections("camera1", null, null);

            // assert
            CollectionAssert.AreEqual(moments, (DateTimeOffset[]?)(resultWithTimeFrame as OkObjectResult)?.Value);
            Assert.AreEqual(0, ((DateTimeOffset[]?)(resultWithoutTimeFrame as OkObjectResult)?.Value)?.Length);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void MotionDetectionActions_UnknownCamera_ReturnNotFound()
        {
            // arrange
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            cameraServiceMock.Setup(mock => mock.GetCameraById("unknown")).Throws(new KeyNotFoundException());
            cameraServiceMock.Setup(mock => mock.SetMotionDetectionIsEnabled("unknown", true)).Throws(new KeyNotFoundException());
            cameraServiceMock.Setup(mock => mock.GetMotionDetections("unknown", null, null)).Throws(new KeyNotFoundException());
            CameraController controller = GetController(cameraServiceMock);

            // act & assert
            Assert.IsInstanceOfType<NotFoundResult>(controller.GetMotionDetectionIsEnabled("unknown"));
            Assert.IsInstanceOfType<NotFoundResult>(controller.SetMotionDetectionIsEnabled("unknown", true));
            Assert.IsInstanceOfType<NotFoundResult>(controller.GetMotionDetections("unknown", null, null));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void GetPreview_UnknownCamera_ReturnsNotFound()
        {
            // Regression-test for finding CSV-03: a preview for a camera-id which does not exist must not be served.
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string unknownCameraId = Guid.NewGuid().ToString();
            cameraServiceMock.Setup(mock => mock.GetAllCameras()).Returns(new Dictionary<string, Camera>());
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.GetPreview(unknownCameraId);

            // assert
            NotFoundResult? notFoundResult = actualResult as NotFoundResult;
            Assert.IsNotNull(notFoundResult);
            cameraServiceMock.Verify(mock => mock.GetAllCameras(), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
            runtimeData.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestRemoveCamera()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            cameraServiceMock.Setup(mock => mock.RemoveCamera(cameraId));
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.RemoveCamera(cameraId);

            // assert
            OkResult? okResult = actualResult as OkResult;
            Assert.IsNotNull(okResult);
            cameraServiceMock.Verify(mock => mock.RemoveCamera(cameraId), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestUpdateCamera()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            UpdateCameraDTO updateCameraDTO = new UpdateCameraDTO
            {
                CameraId = cameraId,
                Name = "Updated camera",
                VideoInformationDTO = new UpdateVideoInformationDTO
                {
                    StreamURL = "rtsp://updated.example.com/stream",
                    SupportsPTZViaONVIF = false,
                },
                RecordModeDTO = new RecordModeDTO { RecordMode = nameof(RecordAlways) },
            };
            cameraServiceMock.Setup(mock => mock.GetCameraById(cameraId)).Returns(new Camera(cameraId, "Camera"));
            cameraServiceMock.Setup(mock => mock.UpdateCamera(It.Is<Camera>(c => c.Id == cameraId)));
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.UpdateCamera(updateCameraDTO);

            // assert
            OkResult? okResult = actualResult as OkResult;
            Assert.IsNotNull(okResult);
            cameraServiceMock.Verify(mock => mock.GetCameraById(cameraId), Times.Once);
            cameraServiceMock.Verify(mock => mock.UpdateCamera(It.Is<Camera>(c => c.Id == cameraId)), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestGetCameraById()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            Camera camera = new Camera(cameraId, "Test camera");
            CameraDTO cameraDTO = new CameraDTO { CameraId = cameraId, Name = "Test camera" };
            cameraServiceMock.Setup(mock => mock.GetCameraById(cameraId)).Returns(camera);
            cameraServiceMock.Setup(mock => mock.ToDTO(camera)).Returns(cameraDTO);
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.Camera(cameraId);

            // assert
            OkObjectResult? okObjectResult = actualResult as OkObjectResult;
            Assert.IsNotNull(okObjectResult);
            Assert.AreEqual(cameraDTO, okObjectResult.Value);
            cameraServiceMock.Verify(mock => mock.GetCameraById(cameraId), Times.Once);
            cameraServiceMock.Verify(mock => mock.ToDTO(camera), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestGetAllCameras()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            Camera camera = new Camera(cameraId, "Test camera");
            CameraDTO cameraDTO = new CameraDTO { CameraId = cameraId, Name = "Test camera" };
            IDictionary<string, Camera> cameras = new Dictionary<string, Camera> { { cameraId, camera } };
            cameraServiceMock.Setup(mock => mock.GetAllCameras()).Returns(cameras);
            cameraServiceMock.Setup(mock => mock.ToDTO(camera)).Returns(cameraDTO);
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.Cameras();

            // assert
            OkObjectResult? okObjectResult = actualResult as OkObjectResult;
            Assert.IsNotNull(okObjectResult);
            List<CameraDTO>? resultList = okObjectResult.Value as List<CameraDTO>;
            Assert.IsNotNull(resultList);
            Assert.AreEqual(1, resultList.Count);
            Assert.AreEqual(cameraDTO, resultList[0]);
            cameraServiceMock.Verify(mock => mock.GetAllCameras(), Times.Once);
            cameraServiceMock.Verify(mock => mock.ToDTO(camera), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestListVideos()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            IDictionary<string, IList<string>> videos = new Dictionary<string, IList<string>>
            {
                { cameraId, new List<string> { "video1.mp4", "video2.mp4" } }
            };
            cameraServiceMock.Setup(mock => mock.GetVideos()).Returns(videos);
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.ListVideos();

            // assert
            OkObjectResult? okObjectResult = actualResult as OkObjectResult;
            Assert.IsNotNull(okObjectResult);
            Assert.AreEqual(videos, okObjectResult.Value);
            cameraServiceMock.Verify(mock => mock.GetVideos(), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestListVideosOfCamera()
        {
            // arrange
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            VideoFileDTO video = new VideoFileDTO("video1.mp4", DateTimeOffset.UtcNow, 600);
            cameraServiceMock.Setup(mock => mock.GetVideosOfCamera("camera1")).Returns(new List<VideoFileDTO> { video });
            cameraServiceMock.Setup(mock => mock.GetVideosOfCamera("DoesNotExist")).Throws(new KeyNotFoundException());
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), new Mock<IPersistence>().Object, cameraServiceMock.Object, new Mock<IRuntimeData>(MockBehavior.Strict).Object);

            // act
            OkObjectResult? result = controller.ListVideosOfCamera("camera1") as OkObjectResult;
            IActionResult resultForUnknownCamera = controller.ListVideosOfCamera("DoesNotExist");

            // assert
            Assert.IsNotNull(result);
            CollectionAssert.AreEqual(new VideoFileDTO[] { video }, (VideoFileDTO[])result.Value!);
            Assert.IsInstanceOfType<NotFoundResult>(resultForUnknownCamera);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestDownloadVideo()
        {
            // arrange
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            using System.IO.MemoryStream content = new System.IO.MemoryStream(new byte[] { 1, 2, 3 });
            cameraServiceMock.Setup(mock => mock.GetVideo("camera1", "video1.mp4")).Returns(content);
            cameraServiceMock.Setup(mock => mock.GetVideo("camera1", "DoesNotExist.mp4")).Throws(new KeyNotFoundException());
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), new Mock<IPersistence>().Object, cameraServiceMock.Object, new Mock<IRuntimeData>(MockBehavior.Strict).Object);

            // act
            FileStreamResult? result = controller.DownloadVideo("camera1", "video1.mp4") as FileStreamResult;
            IActionResult resultForUnknownFile = controller.DownloadVideo("camera1", "DoesNotExist.mp4");

            // assert
            Assert.IsNotNull(result);
            Assert.AreSame(content, result.FileStream);
            Assert.AreEqual("video/mp4", result.ContentType);
            Assert.AreEqual("video1.mp4", result.FileDownloadName);
            Assert.IsTrue(result.EnableRangeProcessing);
            Assert.IsInstanceOfType<NotFoundResult>(resultForUnknownFile);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TestRemoveVideo()
        {
            // arrange
            Mock<IPersistence> persistence = new Mock<IPersistence>();
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            Mock<IRuntimeData> runtimeData = new Mock<IRuntimeData>(MockBehavior.Strict);
            string cameraId = Guid.NewGuid().ToString();
            string filename = "video1.mp4";
            cameraServiceMock.Setup(mock => mock.RemoveVideo(cameraId, filename));
            CameraController controller = new CameraController(ServerLog.GetTransientLog(), persistence.Object, cameraServiceMock.Object, runtimeData.Object);

            // act
            IActionResult actualResult = controller.RemoveVideo(cameraId, filename);

            // assert
            OkResult? okResult = actualResult as OkResult;
            Assert.IsNotNull(okResult);
            cameraServiceMock.Verify(mock => mock.RemoveVideo(cameraId, filename), Times.Once);
            cameraServiceMock.VerifyNoOtherCalls();
        }
    }
}
