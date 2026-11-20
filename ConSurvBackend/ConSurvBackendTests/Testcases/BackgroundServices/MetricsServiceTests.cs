using ConSurvBackend.Core.BackgroundServices;
using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Misc.Logger;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.ExecutionModes;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.Logging.GRYLogger;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace ConSurvBackend.Tests.Testcases.BackgroundServices
{
    [TestClass]
    public class MetricsServiceTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CalculateHealthAndMetricsUpdatesAllGaugesTest()
        {
            // arrange
            Mock<IApplicationConstants<CodeUnitSpecificConstants>> constantsMock = new Mock<IApplicationConstants<CodeUnitSpecificConstants>>();
            constantsMock.Setup(constants => constants.ExecutionMode).Returns(TestRun.Instance);
            Mock<IMetricsServiceLog> logMock = new Mock<IMetricsServiceLog>();
            logMock.Setup(log => log.Logger).Returns(new Mock<IGRYLog>().Object);
            Mock<IBusinessLogicService> cameraServiceMock = new Mock<IBusinessLogicService>();
            IDictionary<string, Camera> cameras = new Dictionary<string, Camera>
            {
                { "id1", new Camera("id1", "Camera1") },
                { "id2", new Camera("id2", "Camera2") },
                { "id3", new Camera("id3", "Camera3") },
            };
            cameraServiceMock.Setup(cameraService => cameraService.GetAllCameras()).Returns(cameras);
            cameraServiceMock.Setup(cameraService => cameraService.GetAmountOfStreamingCameras()).Returns(2);
            cameraServiceMock.Setup(cameraService => cameraService.GetSizeOfAllRecordingsInBytes()).Returns(123456789);
            Mock<IBusinessMetrics> businessMetricsMock = new Mock<IBusinessMetrics>();
            MetricsService metricsService = new MetricsService(constantsMock.Object, logMock.Object, cameraServiceMock.Object, businessMetricsMock.Object);

            // act
            metricsService.CalculateHealthAndMetrics();

            // assert
            businessMetricsMock.Verify(businessMetrics => businessMetrics.SetAmountOfDefinedCameras(3), Times.Once);
            businessMetricsMock.Verify(businessMetrics => businessMetrics.SetAmountOfStreamingCameras(2), Times.Once);
            businessMetricsMock.Verify(businessMetrics => businessMetrics.SetSizeOfRecordings(123456789), Times.Once);
            businessMetricsMock.VerifyNoOtherCalls();
        }
    }
}
