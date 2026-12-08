using ConSurvBackend.Core.MotionDetection;
using ExtendedXmlSerializer;
using ExtendedXmlSerializer.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace ConSurvBackend.Tests.Testcases.MotionDetection
{
    [TestClass]
    public class MotionDetectionTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void StateMachineStartsAfterMinimalDurationAndEndsAfterCooldownTest()
        {
            // arrange
            MotionStateMachine stateMachine = new MotionStateMachine(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10));
            DateTimeOffset start = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

            // act & assert
            Assert.AreEqual(MotionTransition.None, stateMachine.Update(start, true));
            Assert.AreEqual(MotionTransition.Started, stateMachine.Update(start.AddSeconds(2), true));
            Assert.AreEqual(MotionTransition.None, stateMachine.Update(start.AddSeconds(5), false));
            Assert.AreEqual(MotionTransition.None, stateMachine.Update(start.AddSeconds(11), false));
            Assert.AreEqual(MotionTransition.Ended, stateMachine.Update(start.AddSeconds(12), false));
            Assert.IsFalse(stateMachine.MotionActive);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void StateMachineIgnoresShortMotionTest()
        {
            // arrange
            MotionStateMachine stateMachine = new MotionStateMachine(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10));
            DateTimeOffset start = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

            // act
            stateMachine.Update(start, true);
            stateMachine.Update(start.AddSeconds(1), false);
            MotionTransition transition = stateMachine.Update(start.AddSeconds(3), true);

            // assert
            Assert.AreEqual(MotionTransition.None, transition);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CalculateChangedBlockRatioTest()
        {
            // arrange
            byte[] previous = new byte[32 * 32];
            byte[] current = new byte[32 * 32];
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    current[y * 32 + x] = 200;
                }
            }

            // act & assert
            Assert.AreEqual(0.25, FrameDifferencingMotionDetector.CalculateChangedBlockRatio(previous, current, 32, 32, 16, 12), 0.0001);
            Assert.AreEqual(0.0, FrameDifferencingMotionDetector.CalculateChangedBlockRatio(previous, previous, 32, 32, 16, 12), 0.0001);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TryParseSceneScoreTest()
        {
            Assert.IsTrue(FFmpegFilterMotionDetector.TryParseSceneScore("lavfi.scene_score=0.012345", out double score));
            Assert.AreEqual(0.012345, score, 0.0000001);
            Assert.IsFalse(FFmpegFilterMotionDetector.TryParseSceneScore("frame:1 pts:2 pts_time:0.4", out _));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CountMovingBlocksTest()
        {
            // arrange
            AVMotionVector[] vectors =
            {
                new AVMotionVector { motion_x = 8, motion_y = 0, motion_scale = 4 },
                new AVMotionVector { motion_x = 40, motion_y = 0, motion_scale = 4 },
                new AVMotionVector { motion_x = 0, motion_y = 0, motion_scale = 4 },
            };

            // act & assert
            Assert.AreEqual(2, MotionVectorMotionDetector.CountMovingBlocks(vectors, 2));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void DetectorTypeIsSelectableByXmlTest()
        {
            // arrange
            IExtendedXmlSerializer serializer = new ConfigurationContainer().UseOptimizedNamespaces().Create();
            IMotionDetector[] detectors = { new FrameDifferencingMotionDetector(), new MotionVectorMotionDetector(), new FFmpegFilterMotionDetector() };

            foreach (IMotionDetector detector in detectors)
            {
                // act
                string xml = serializer.Serialize(new Holder { MotionDetector = detector });
                Holder restored = serializer.Deserialize<Holder>(xml);

                // assert
                Assert.AreEqual(detector.GetType(), restored.MotionDetector.GetType());
            }
        }

        public class Holder
        {
            public IMotionDetector MotionDetector { get; set; }
        }
    }
}
