using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Prometheus;

namespace ConSurvBackend.Tests.Testcases.Services
{
    [TestClass]
    public class BusinessMetricsTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void RegisterMotionEventIncrementsCounterOfTheCameraTest()
        {
            // arrange
            BusinessMetrics businessMetrics = new BusinessMetrics();
            Camera camera = new Camera("BusinessMetricsTestsCameraId", "BusinessMetricsTestsCameraName");
            Camera otherCamera = new Camera("BusinessMetricsTestsOtherCameraId", "BusinessMetricsTestsOtherCameraName");
            // prometheus-net returns the already registered counter when it is created again with the same configuration.
            Counter counter = Metrics.CreateCounter(CodeUnitSpecificConstants.MetricsNameMotionEvents, "Amount of detected motion-events per camera.", CodeUnitSpecificConstants.MetricsLabelCameraId, CodeUnitSpecificConstants.MetricsLabelCameraName);
            double valueBefore = counter.WithLabels(camera.Id, camera.Name).Value;
            double valueOfOtherCameraBefore = counter.WithLabels(otherCamera.Id, otherCamera.Name).Value;

            // act
            businessMetrics.RegisterMotionEvent(camera);
            businessMetrics.RegisterMotionEvent(camera);

            // assert
            Assert.AreEqual(valueBefore + 2, counter.WithLabels(camera.Id, camera.Name).Value);
            Assert.AreEqual(valueOfOtherCameraBefore, counter.WithLabels(otherCamera.Id, otherCamera.Name).Value);
        }
    }
}
