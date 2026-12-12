using ConSurvBackend.Core.Misc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Onvif.Core.Client.Common;
using System;

namespace ConSurvBackend.Tests.Testcases.Misc
{
    [TestClass]
    public class RunONVIFCommandVisitorTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow("http://192.168.1.141:2020", "192.168.1.141:2020")]
        [DataRow("http://192.168.1.141:2020/", "192.168.1.141:2020")]
        [DataRow("http://camera.example.com", "camera.example.com")]
        [DataRow("http://camera.example.com:8080/onvif/device_service", "camera.example.com:8080")]
        public void GetONVIFHostReturnsOnlyHostAndPortOfTheUrl(string onvifUrl, string expectedHost)
        {
            // act
            string actualHost = RunONVIFCommandVisitor.GetONVIFHost(onvifUrl);

            // assert
            // Onvif.Core puts "http://" in front of the host itself, so a scheme in the host would lead to an url like "http://http://...".
            Assert.AreEqual(expectedHost, actualHost);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(-1f, 1f, 0.1f)] // the normalized range which many cameras report
        [DataRow(-170f, 170f, 17f)] // the pan-range in degrees which a Tapo C200 reports
        [DataRow(-32f, 35f, 3.35f)] // the tilt-range in degrees which a Tapo C200 reports
        public void GetStepIsAPartOfTheRangeWhichTheCameraReports(float minimum, float maximum, float expectedStep)
        {
            // act
            float actualStep = RunONVIFCommandVisitor.GetStep(new FloatRange { Min = minimum, Max = maximum });

            // assert
            // a fixed step would be too small to be visible for a camera which reports its range in degrees.
            Assert.AreEqual(expectedStep, actualStep, 0.0001f);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow("192.168.1.141:2020")]
        [DataRow("https://192.168.1.141:2020")]
        [DataRow("")]
        public void GetONVIFHostRejectsAnUrlWhichOnvifCoreCanNotUse(string onvifUrl)
        {
            Assert.ThrowsExactly<ArgumentException>(() => RunONVIFCommandVisitor.GetONVIFHost(onvifUrl));
        }
    }
}
