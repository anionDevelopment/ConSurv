using ConSurvBackend.Core.Model.BusinessTypes;
using ConSurvBackend.Tests.TestUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;

namespace ConSurvBackend.Tests.Testcases.Model
{
    [TestClass]
    public class VideoFileTests
    {
        private static T Evaluate<T>(byte[] content, Func<VideoFile, T> function)
        {
            string file = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(file, content);
            try
            {
                return function(new VideoFile(new FileInfo(file)));
            }
            finally
            {
                File.Delete(file);
            }
        }

        private static bool IsComplete(byte[] content) => Evaluate(content, video => video.IsComplete());

        private static TimeSpan? GetDuration(byte[] content) => Evaluate(content, video => video.GetDuration());

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void FinishedVideoIsComplete()
        {
            Assert.IsTrue(IsComplete(VideoTestFile.Complete));
            Assert.IsTrue(IsComplete(VideoTestFile.Concat(VideoTestFile.Box("ftyp", 8), VideoTestFile.BoxWithExtendedSize("mdat", 100), VideoTestFile.Box("moov", 0))));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UnfinishedOrInvalidVideoIsNotComplete()
        {
            Assert.IsFalse(IsComplete(new byte[0]));
            Assert.IsFalse(IsComplete(new byte[] { 0, 0, 0 }));
            Assert.IsFalse(IsComplete(VideoTestFile.Incomplete));
            Assert.IsFalse(IsComplete(VideoTestFile.Complete.Take(50).ToArray()));
            //a size which is smaller than the header must not lead to an endless loop.
            Assert.IsFalse(IsComplete(VideoTestFile.Concat(VideoTestFile.Header(4, "free"), VideoTestFile.Box("moov", 0))));
            Assert.IsFalse(IsComplete(VideoTestFile.Concat(VideoTestFile.Header(1, "mdat"), VideoTestFile.Box("moov", 0))));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void RemovedVideoIsNotComplete()
        {
            Assert.IsFalse(new VideoFile(new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()))).IsComplete());
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void DurationIsReadFromTheMetadata()
        {
            Assert.AreEqual(TimeSpan.FromSeconds(600.5), GetDuration(VideoTestFile.Complete));
            Assert.AreEqual(TimeSpan.FromHours(100), GetDuration(VideoTestFile.Concat(VideoTestFile.Box("ftyp", 8), VideoTestFile.MovieBoxWithExtendedNumbers(90000, 90000UL * 360000))));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void DurationIsUnknownWithoutValidMetadata()
        {
            Assert.IsNull(GetDuration(VideoTestFile.Incomplete));
            Assert.IsNull(GetDuration(VideoTestFile.Box("moov", 0)));
            Assert.IsNull(GetDuration(VideoTestFile.MovieBox(0, 0)));
            Assert.IsNull(GetDuration(VideoTestFile.MovieBox(0, 10)));
            Assert.IsNull(new VideoFile(new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()))).GetDuration());
        }
    }
}
