using ConSurvBackend.Core.Services;
using ConSurvBackend.Tests.TestUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConSurvBackend.Core.Configuration;
using ConSurvBackend.Core.Constants;
using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using GRYLibrary.Core.Misc;
using GRYLibrary.Core.Exceptions;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.ExecutionModes;
using GRYLibrary.Core.APIServer.Services.Res;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.Logging.GRYLogger;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer;
using GRYLibrary.Core.ExecutePrograms;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Model.Internals;

namespace ConSurvBackend.Tests.Testcases.Services
{
    [TestClass]
    public class BusinessLogicServiceTests
    {
        private void InitializeServices(bool registrationIsEnabled, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence)
        {
            ITimeService timeService = new TimeService();
            (TransientPersistence, ISet<IDisposable>) databasePersistence = ConSurvBackend.Tests.TestUtilities.Utilities.GetTransientPersistence();
            persistence = databasePersistence.Item1;
            persistence.Reset();
            ServicesForTests.CreateServices(persistence, timeService, registrationIsEnabled, out businessLogicService, out initializationService, out IAuthenticationService<User> _);
        }

        /// <remarks>
        /// The health-check reports a camera as available by this method. It must use the state which the camera-management-service determined
        /// for the camera, and not the record-state of the camera, which only says whether the camera records.
        /// </remarks>
        [TestMethod(DisplayName = nameof(CameraIsAvailableOnlyWhileTheCameraManagementServiceDeterminedItAsAvailableTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void CameraIsAvailableOnlyWhileTheCameraManagementServiceDeterminedItAsAvailableTest()
        {
            // arrange
            ITimeService timeService = new TimeService();
            IPersistence persistence = ConSurvBackend.Tests.TestUtilities.Utilities.GetTransientPersistence().Item1;
            persistence.Reset();
            ServicesForTests.CreateServices(persistence, timeService, true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _, out IRuntimeData runtimeData, out string _);
            initializationService.Initialize(new CommandlineParameter());
            string cameraId = businessLogicService.CreateCamera("camera", "rtsp://camera.example.com/stream1");
            Camera camera = businessLogicService.GetCameraById(cameraId);
            ExternalProgramExecutor ffmpegProcess = new ExternalProgramExecutor("ffmpeg");
            ExternalProgramExecutor mediaMTXProcess = new ExternalProgramExecutor("mediamtx");
            string mediaMTXURL = "rtsp://localhost:8554/camera";

            // act & assert
            Assert.IsFalse(businessLogicService.IsAvailable(camera).Item1, "The camera-management-service did not determine a state yet.");

            runtimeData.SetCameraInternals(new Starting(camera, ffmpegProcess, mediaMTXProcess, mediaMTXURL));
            Assert.IsFalse(businessLogicService.IsAvailable(camera).Item1);

            runtimeData.SetCameraInternals(new Available(camera, ffmpegProcess, mediaMTXProcess, mediaMTXURL));
            (bool available, Exception? exception) = businessLogicService.IsAvailable(camera);
            Assert.IsTrue(available);
            Assert.IsNull(exception);

            runtimeData.SetCameraInternals(new NotAvailable(camera));
            (available, exception) = businessLogicService.IsAvailable(camera);
            Assert.IsFalse(available);
            Assert.IsInstanceOfType<DependencyNotAvailableException>(exception);
        }

        /// <summary>Provides a camera with an empty recordings-folder and removes that folder when the test is finished.</summary>
        private static void RunWithCameraWhichHasARecordingsFolder(Action<IBusinessLogicService, string, string> test)
        {
            IPersistence persistence = ConSurvBackend.Tests.TestUtilities.Utilities.GetTransientPersistence().Item1;
            persistence.Reset();
            ServicesForTests.CreateServices(persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _, out IRuntimeData _, out string dataFolder);
            initializationService.Initialize(new CommandlineParameter());
            string cameraId = businessLogicService.CreateCamera("camera", $"rtsp://camera.example.com/{Guid.NewGuid():N}");
            string cameraFolder = Path.Combine(dataFolder, "CameraData", cameraId);
            string recordingsFolder = Path.Combine(cameraFolder, "Recordings");
            Directory.CreateDirectory(recordingsFolder);
            try
            {
                test(businessLogicService, cameraId, recordingsFolder);
            }
            finally
            {
                Directory.Delete(cameraFolder, true);
            }
        }

        /// <summary>Writes a file after a short delay, so that every file has another creation-time.</summary>
        private static void WriteRecording(string recordingsFolder, string filename, byte[] content)
        {
            Thread.Sleep(TimeSpan.FromMilliseconds(50));
            File.WriteAllBytes(Path.Combine(recordingsFolder, filename), content);
        }

        [TestMethod(DisplayName = nameof(VideosOfCameraAreReadFromTheFilesystemNewestFirstTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void VideosOfCameraAreReadFromTheFilesystemNewestFirstTest()
        {
            RunWithCameraWhichHasARecordingsFolder((businessLogicService, cameraId, recordingsFolder) =>
            {
                // arrange
                // The names are in another order than the creation, because the order must not depend on the names.
                DateTimeOffset begin = DateTimeOffset.UtcNow;
                WriteRecording(recordingsFolder, "b.mp4", VideoTestFile.Complete);
                WriteRecording(recordingsFolder, "c.mp4", VideoTestFile.Complete);
                WriteRecording(recordingsFolder, "a.mp4", VideoTestFile.Complete);
                WriteRecording(recordingsFolder, "other.txt", VideoTestFile.Complete);

                // act
                IList<VideoFileDTO> videos = businessLogicService.GetVideosOfCamera(cameraId);

                // assert
                CollectionAssert.AreEqual(new string[] { "a.mp4", "c.mp4", "b.mp4" }, videos.Select(video => video.Filename).ToArray());
                foreach (VideoFileDTO video in videos)
                {
                    Assert.AreEqual(600.5, video.DurationInSeconds);
                    Assert.AreEqual(TimeSpan.Zero, video.Timestamp.Offset);
                    Assert.IsTrue((video.Timestamp - begin).Duration() < TimeSpan.FromMinutes(1), $"Unexpected timestamp: {video.Timestamp}");
                }
            });
        }

        /// <remarks>
        /// FFmpeg makes a recording playable only when it finishes it, so the recording which is currently written must not be offered.
        /// </remarks>
        [TestMethod(DisplayName = nameof(VideosOfCameraDoNotContainTheRecordingWhichIsBeingWrittenTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void VideosOfCameraDoNotContainTheRecordingWhichIsBeingWrittenTest()
        {
            RunWithCameraWhichHasARecordingsFolder((businessLogicService, cameraId, recordingsFolder) =>
            {
                // arrange
                WriteRecording(recordingsFolder, "finished.mp4", VideoTestFile.Complete);
                WriteRecording(recordingsFolder, "current.mp4", VideoTestFile.Incomplete);

                // act
                IList<VideoFileDTO> videos = businessLogicService.GetVideosOfCamera(cameraId);

                // assert
                CollectionAssert.AreEqual(new string[] { "finished.mp4" }, videos.Select(video => video.Filename).ToArray());
            });
        }

        [TestMethod(DisplayName = nameof(VideosOfCameraWithoutRecordingsFolderAreEmptyTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void VideosOfCameraWithoutRecordingsFolderAreEmptyTest()
        {
            RunWithCameraWhichHasARecordingsFolder((businessLogicService, cameraId, recordingsFolder) =>
            {
                Directory.Delete(recordingsFolder);
                Assert.AreEqual(0, businessLogicService.GetVideosOfCamera(cameraId).Count);
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.GetVideosOfCamera("DoesNotExist"));
            });
        }

        [TestMethod(DisplayName = nameof(GetVideoReturnsOnlyRecordingsOfTheCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void GetVideoReturnsOnlyRecordingsOfTheCameraTest()
        {
            RunWithCameraWhichHasARecordingsFolder((businessLogicService, cameraId, recordingsFolder) =>
            {
                // arrange
                WriteRecording(recordingsFolder, "video.mp4", VideoTestFile.Complete);
                File.WriteAllText(Path.Combine(recordingsFolder, "..", "secret.mp4"), "secret");

                // act
                using MemoryStream content = new MemoryStream();
                using (Stream video = businessLogicService.GetVideo(cameraId, "video.mp4"))
                {
                    video.CopyTo(content);
                }

                // assert
                CollectionAssert.AreEqual(VideoTestFile.Complete, content.ToArray());
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.GetVideo(cameraId, "DoesNotExist.mp4"));
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.GetVideo("DoesNotExist", "video.mp4"));
                foreach (string invalidFilename in new string[] { "../secret.mp4", @"..\secret.mp4", "..", "" })
                {
                    Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.GetVideo(cameraId, invalidFilename), $"\"{invalidFilename}\" must not be accepted.");
                }
            });
        }

        [TestMethod(DisplayName = nameof(DatabaseInitializationTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void DatabaseInitializationTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence _);
            string adminUserName = CodeUnitSpecificConstants.UsernameAdmin;

            // act
            initializationService.Initialize(new CommandlineParameter());

            // assert
            Assert.IsTrue(businessLogicService.UserWithNameExists(adminUserName));
            // TODO add more assertions
        }

        [TestMethod(DisplayName = nameof(RegisterTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void RegisterTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string user = "someuser";
            string password = "somepassword";
            Assert.IsFalse(persistence.UserWithNameExists(user));

            // act
            string userId = businessLogicService.Register(user, password);

            // assert
            Assert.IsTrue(persistence.UserWithIdExists(userId));
            Assert.IsTrue(businessLogicService.UserWithNameExists(user));
            // TODO add more assertions
        }

        /// <remarks>
        /// A duplicate name must be refused by the business-logic, not only by the unique-constraint of the
        /// database: the constraint does not exist in the transient persistence and its violation would surface
        /// as an internal error instead of a usable one.
        /// </remarks>
        [TestMethod(DisplayName = nameof(RegisterWithAlreadyTakenUsernameIsRejectedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void RegisterWithAlreadyTakenUsernameIsRejectedTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string user = "someuser";
            string userId = businessLogicService.Register(user, "somepassword");

            // act & assert
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.Register(user, "anotherpassword"));

            // assert: the existing account is untouched and no second one was created
            Assert.IsTrue(persistence.UserWithIdExists(userId));
        }

        [TestMethod(DisplayName = nameof(RegisterWithUsernameWhichDoesNotBeginAndEndWithAPrintableCharacterIsRejectedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow(" someuser")]
        [DataRow("someuser ")]
        [DataRow("\tsomeuser")]
        [DataRow("someuser\n")]
        [DataRow("\u200Bsomeuser")]
        public void RegisterWithUsernameWhichDoesNotBeginAndEndWithAPrintableCharacterIsRejectedTest(string username)
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());

            // act & assert
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.Register(username, "somepassword"));
            Assert.IsFalse(persistence.UserWithNameExists(username));
        }

        [TestMethod(DisplayName = nameof(RegisterWithUsernameWhichBeginsAndEndsWithAPrintableCharacterIsAcceptedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        [DataRow("a")]
        [DataRow("some user")]
        [DataRow("some.user-1")]
        [DataRow("someuser@example.com")]
        public void RegisterWithUsernameWhichBeginsAndEndsWithAPrintableCharacterIsAcceptedTest(string username)
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence _);
            initializationService.Initialize(new CommandlineParameter());

            // act
            businessLogicService.Register(username, "somepassword");

            // assert
            Assert.IsTrue(businessLogicService.UserWithNameExists(username));
        }

        [TestMethod(DisplayName = nameof(RegisterExternalUserCreatesAnAccountWithoutPasswordTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void RegisterExternalUserCreatesAnAccountWithoutPasswordTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());

            // act
            ConSurvBackend.Core.Model.BusinessTypes.User user = businessLogicService.RegisterExternalUser("externaluser", "exampleprovider", "examplesubject", "externaluser@example.com");

            // assert
            Assert.IsTrue(persistence.UserWithIdExists(user.Id));
            ConSurvBackend.Core.Model.BusinessTypes.User? storedUser = persistence.GetUserByExternalLogin("exampleprovider", "examplesubject");
            Assert.IsNotNull(storedUser);
            Assert.AreEqual(user.Id, storedUser.Id);
            Assert.AreEqual("externaluser", storedUser.Name);
            Assert.IsNull(storedUser.PasswordHash);
        }

        /// <remarks>
        /// The rules for a username are the same for every way of creating an account, so an account which is
        /// created by a login through an external login-provider is refused for the same reasons as a registration.
        /// </remarks>
        [TestMethod(DisplayName = nameof(RegisterExternalUserAppliesTheSameUsernameRulesAsRegisterTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void RegisterExternalUserAppliesTheSameUsernameRulesAsRegisterTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            businessLogicService.Register("someuser", "somepassword");

            // act & assert
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.RegisterExternalUser("someuser", "exampleprovider", "subject1", null));
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.RegisterExternalUser(" externaluser", "exampleprovider", "subject2", null));
            Assert.IsNull(persistence.GetUserByExternalLogin("exampleprovider", "subject1"));
            Assert.IsNull(persistence.GetUserByExternalLogin("exampleprovider", "subject2"));
        }

        /// <remarks>
        /// The set of accepted color-schemes is a closed one. A value which is not part of it must be refused here,
        /// because the user-interface has no way to deal with an unknown value afterwards.
        /// </remarks>
        [TestMethod(DisplayName = nameof(SetThemeOfUserRejectsAnUnknownColorSchemeTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void SetThemeOfUserRejectsAnUnknownColorSchemeTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string userId = businessLogicService.Register("someuser", "somepassword");

            // act & assert
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetThemeOfUser(userId, "neon-green"));

            // assert: the setting of the user is untouched
            Assert.IsNull(businessLogicService.GetThemeOfUser(userId));
        }

        [TestMethod(DisplayName = nameof(SetThemeOfUserStoresEveryAcceptedColorSchemeTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void SetThemeOfUserStoresEveryAcceptedColorSchemeTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string userId = businessLogicService.Register("someuser", "somepassword");

            // act & assert
            foreach (string theme in CodeUnitSpecificConstants.Themes)
            {
                businessLogicService.SetThemeOfUser(userId, theme);
                Assert.AreEqual(theme, businessLogicService.GetThemeOfUser(userId), $"The color-scheme \"{theme}\" was not stored.");
            }
        }

        /// <remarks>
        /// The color-scheme is optional. A user who never chose one must get no value instead of a default, because
        /// otherwise the user-interface could not tell a default from a choice of the user.
        /// </remarks>
        [TestMethod(DisplayName = nameof(GetThemeOfUserReturnsNoValueWhenNothingWasChosenTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void GetThemeOfUserReturnsNoValueWhenNothingWasChosenTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string userId = businessLogicService.Register("someuser", "somepassword");

            // act
            string? theme = businessLogicService.GetThemeOfUser(userId);

            // assert
            Assert.IsNull(theme);
        }

        /// <remarks>
        /// The camera-name ends up in the FFmpeg command-lines which are built for that camera and it is shown in the
        /// user-interface. A name which contains whitespace, a control-character (which includes carriage-return and
        /// line-feed), an invisible character or one of the shell-relevant characters has to be refused therefore.
        /// </remarks>
        [TestMethod(DisplayName = nameof(CreateCameraRejectsANameWhichWouldBreakTheCommandLineTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void CreateCameraRejectsANameWhichWouldBreakTheCommandLineTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string[] invalidNames = new string[] { "camera with space", "camera'name", "camera\"name", "camera|name", "camera&name", "camera*name", "camera/name", @"camera\name", "camera\rname", "camera\nname", "camera\tname", "camera\u0000name", "camera\u0007name", "camera\u007Fname", "camera\u200Bname", "camera\u00ADname" };

            // act & assert
            foreach (string invalidName in invalidNames)
            {
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.CreateCamera(invalidName, "rtsp://example.local/stream"), $"The camera-name \"{invalidName}\" must not be accepted.");
            }
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.CreateCamera(null, "rtsp://example.local/stream"));
        }

        /// <remarks>
        /// The camera-id is derived from the stream-URL alone. Two cameras which are created with the same URL - which
        /// is always the case for cameras created with the default-URL and adjusted afterwards - must therefore still
        /// get different ids, because the second one would otherwise replace the first one.
        /// </remarks>
        [TestMethod(DisplayName = nameof(TwoCamerasWithTheSameStreamUrlGetDifferentIdsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void TwoCamerasWithTheSameStreamUrlGetDifferentIdsTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence persistence);
            initializationService.Initialize(new CommandlineParameter());
            string streamURL = "rtsp://example.local/stream";
            int amountOfCamerasBefore = businessLogicService.GetAllCameras().Count;

            // act
            string firstId = businessLogicService.CreateCamera("first-camera", streamURL);
            string secondId = businessLogicService.CreateCamera("second-camera", streamURL);

            // assert
            Assert.AreNotEqual(firstId, secondId);
            Assert.AreEqual(amountOfCamerasBefore + 2, businessLogicService.GetAllCameras().Count);
        }

        /// <remarks>
        /// A request which is refused because of one of its values must not store the other values of the request.
        /// </remarks>
        [TestMethod(DisplayName = nameof(RefusedPreferencesDoNotChangeAnyPreferenceTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void RefusedPreferencesDoNotChangeAnyPreferenceTest()
        {
            // arrange
            this.InitializeServices(true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IPersistence _);
            initializationService.Initialize(new CommandlineParameter());
            string userId = businessLogicService.Register("someuser", "somepassword");
            businessLogicService.SetPreferencesOfUser(userId, "European", "de-AT");

            // act
            Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetPreferencesOfUser(userId, "American", "not a culture"));

            // assert
            Assert.AreEqual("European", businessLogicService.GetTimeFormatOfUser(userId)?.ToString(), "The time-format of a refused request must not be stored.");
            Assert.AreEqual("de-AT", businessLogicService.GetCultureOfUser(userId));
        }

        //TODO write testcases for the things which are not allowed to verify the user is really not able to do certain things
    }
}
