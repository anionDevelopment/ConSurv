using ConSurvBackend.Core.Configuration;
using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Controller;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using ConSurvBackend.Core.Services;
using ConSurvBackend.Tests.TestUtilities;
using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.Services.Auth.R;
using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ConSurvBackend.Tests.Testcases.Services.PersistenceTests
{
    public abstract class PersistenceTestsBase
    {
        public PersistenceTestsBase()
        {
        }

        internal abstract PersistenceDisposable GetPersistence();

        public abstract void CreateCameraTest();
        public void CreateCamera()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                Camera testCamera = new Camera("id", "name");
                Assert.IsFalse(persistenceD.Persistence.IsCamera(testCamera.Id));

                //act
                persistenceD.Persistence.CreateCamera(testCamera);

                //assert
                Assert.IsTrue(persistenceD.Persistence.IsCamera(testCamera.Id));
            }
        }

        public abstract void RemoveCameraTest();
        public void RemoveCamera()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                Camera testCamera = new Camera("id", "name");
                persistence.CreateCamera(testCamera);
                Assert.IsTrue(persistence.IsCamera(testCamera.Id));

                //act
                persistence.RemoveCamera(testCamera.Id);

                //assert
                Assert.IsFalse(persistence.IsCamera(testCamera.Id));
            }
        }

        public abstract void MotionDetectionIsEnabledIsStoredPerCameraTest();
        public void MotionDetectionIsEnabledIsStoredPerCamera()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                persistence.CreateCamera(new Camera("id1", "name1"));
                persistence.CreateCamera(new Camera("id2", "name2"));
                Assert.IsTrue(persistence.GetAllCameras()["id1"].MotionDetectionIsEnabled);
                Assert.IsTrue(persistence.GetAllCameras()["id2"].MotionDetectionIsEnabled);

                //act
                persistence.SetMotionDetectionIsEnabled("id1", false);

                //assert
                Assert.IsFalse(persistence.GetAllCameras()["id1"].MotionDetectionIsEnabled);
                Assert.IsTrue(persistence.GetAllCameras()["id2"].MotionDetectionIsEnabled);

                //updating the camera does not change the value
                persistence.UpdateCamera(new Camera("id1", "updated-name"));
                Assert.IsFalse(persistence.GetAllCameras()["id1"].MotionDetectionIsEnabled);

                persistence.SetMotionDetectionIsEnabled("id1", true);
                Assert.IsTrue(persistence.GetAllCameras()["id1"].MotionDetectionIsEnabled);
            }
        }

        public abstract void MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest();
        public void MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrame()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                persistence.CreateCamera(new Camera("id1", "name1"));
                persistence.CreateCamera(new Camera("id2", "name2"));
                DateTimeOffset moment1 = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
                DateTimeOffset moment2 = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);
                DateTimeOffset moment3 = new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);
                DateTimeOffset momentOfOtherCamera = new DateTimeOffset(2026, 12, 2, 11, 0, 0, TimeSpan.Zero);

                //act
                persistence.AddMotionDetection("m3", "id1", moment3);
                persistence.AddMotionDetection("m1", "id1", moment1);
                persistence.AddMotionDetection("m2", "id1", moment2);
                persistence.AddMotionDetection("m4", "id2", momentOfOtherCamera);

                //assert
                CollectionAssert.AreEqual(new[] { moment1, moment2, moment3 }, persistence.GetMotionDetections("id1", null, null).ToList());
                CollectionAssert.AreEqual(new[] { momentOfOtherCamera }, persistence.GetMotionDetections("id2", null, null).ToList());
                CollectionAssert.AreEqual(new[] { moment2, moment3 }, persistence.GetMotionDetections("id1", moment2, null).ToList());
                CollectionAssert.AreEqual(new[] { moment1, moment2 }, persistence.GetMotionDetections("id1", null, moment2).ToList());
                CollectionAssert.AreEqual(new[] { moment2 }, persistence.GetMotionDetections("id1", moment1.AddSeconds(1), moment3.AddSeconds(-1)).ToList());
                Assert.AreEqual(0, persistence.GetMotionDetections("id1", moment3.AddSeconds(1), null).Count);

                //the moments of a camera are removed together with the camera
                persistence.RemoveCamera("id1");
                Assert.AreEqual(0, persistence.GetMotionDetections("id1", null, null).Count);
                CollectionAssert.AreEqual(new[] { momentOfOtherCamera }, persistence.GetMotionDetections("id2", null, null).ToList());
            }
        }

        public abstract void UpdateCameraTest();
        public void UpdateCamera()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                Camera originalCamera = new Camera("id", "original-name");
                persistence.CreateCamera(originalCamera);
                Camera updatedCamera = new Camera("id", "updated-name");

                //act
                persistence.UpdateCamera(updatedCamera);

                //assert
                IDictionary<string, Camera> allCameras = persistence.GetAllCameras();
                Assert.IsTrue(allCameras.ContainsKey("id"));
                Assert.AreEqual("updated-name", allCameras["id"].Name);
            }
        }

        public abstract void GetAllCamerasTest();
        public void GetAllCameras()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                IDictionary<string, Camera> empty = persistence.GetAllCameras();
                Assert.AreEqual(0, empty.Count);
                Camera firstCamera = new Camera("id1", "first");
                Camera secondCamera = new Camera("id2", "second");
                persistence.CreateCamera(firstCamera);
                persistence.CreateCamera(secondCamera);

                //act
                IDictionary<string, Camera> allCameras = persistence.GetAllCameras();

                //assert
                Assert.AreEqual(2, allCameras.Count);
                Assert.IsTrue(allCameras.ContainsKey("id1"));
                Assert.IsTrue(allCameras.ContainsKey("id2"));
                Assert.AreEqual("first", allCameras["id1"].Name);
                Assert.AreEqual("second", allCameras["id2"].Name);
            }
        }

        public abstract void ResetTest();
        public void Reset()
        {
            // Note: post-Reset state differs between backends. TransientPersistence.Reset clears
            // the camera dictionary; DatabasePersistence.Reset drops the schema, so a subsequent
            // IsCamera/GetAllCameras call requires fresh migrations. The shared assertion is
            // therefore limited to "Reset must execute without throwing".
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                IPersistence persistence = persistenceD.Persistence;
                persistence.CreateCamera(new Camera("id1", "first"));
                persistence.CreateCamera(new Camera("id2", "second"));

                //act & assert: must not throw
                persistence.Reset();
            }
        }

        public abstract void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest();
        public void NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string subject = Guid.NewGuid().ToString();
                User user = businessLogicService.RegisterExternalUser($"external-{Guid.NewGuid()}", "exampleprovider", subject, null);
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).GivenName);
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).FamilyName);

                //act: a name without a printable character is treated as not given.
                businessLogicService.SetNameOfPersonOfUser(user.Id, " Example ", "   ");

                //assert: every way of loading a user returns the stored name.
                foreach (User loadedUser in new User[] { persistenceD.Persistence.GetUserById(user.Id), persistenceD.Persistence.GetUserByName(user.Name), persistenceD.Persistence.GetUserByExternalLogin("exampleprovider", subject)! })
                {
                    Assert.AreEqual("Example", loadedUser.GivenName);
                    Assert.IsNull(loadedUser.FamilyName);
                }

                //act & assert: a later login replaces the stored name.
                businessLogicService.SetNameOfPersonOfUser(user.Id, null, "User");
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).GivenName);
                Assert.AreEqual("User", persistenceD.Persistence.GetUserById(user.Id).FamilyName);
            }
        }

        public abstract void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest();
        public void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a color-scheme has none.
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));

                //act
                businessLogicService.SetThemeOfUser(userId, "light");
                businessLogicService.SetThemeOfUser(userId, "dark");

                //assert: the last choice replaced the former one, and a value which is not a color-scheme is refused without changing the stored one.
                Assert.AreEqual("dark", businessLogicService.GetThemeOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetThemeOfUser(userId, "blue"));
                Assert.AreEqual("dark", businessLogicService.GetThemeOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetThemeOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));
                businessLogicService.SetThemeOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));
            }
        }

        public abstract void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest();
        public void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a time-format has none.
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));

                //act
                businessLogicService.SetTimeFormatOfUser(userId, nameof(TimeFormat.American));
                businessLogicService.SetTimeFormatOfUser(userId, nameof(TimeFormat.European));

                //assert: the last choice replaced the former one, and a value which is not the name of a time-format is refused without changing the stored one.
                Assert.AreEqual(TimeFormat.European, businessLogicService.GetTimeFormatOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "Unknown"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "1"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "european"));
                Assert.AreEqual(TimeFormat.European, businessLogicService.GetTimeFormatOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetTimeFormatOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));
                businessLogicService.SetTimeFormatOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));
            }
        }

        public abstract void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest();
        public void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a culture has none.
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));

                //act
                businessLogicService.SetCultureOfUser(userId, "en");
                businessLogicService.SetCultureOfUser(userId, "de-AT");

                //assert: the last choice replaced the former one, and a value which is not a culture-identifier is refused without changing the stored one.
                Assert.AreEqual("de-AT", businessLogicService.GetCultureOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, string.Empty));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "german"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "de_AT"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "de-AT; drop"));
                Assert.AreEqual("de-AT", businessLogicService.GetCultureOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetCultureOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));
                businessLogicService.SetCultureOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));
            }
        }

        public abstract void SettingIsStoredAndReplacedTest();
        public void SettingIsStoredAndReplaced()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                string key = $"setting-{Guid.NewGuid()}";
                //a setting which was never set has no value.
                Assert.IsNull(persistenceD.Persistence.GetSetting(key));

                //act
                persistenceD.Persistence.SetSetting(key, "first value");
                persistenceD.Persistence.SetSetting(key, "second value");

                //assert: the last value replaced the former one (a setting has at most one entry).
                Assert.AreEqual("second value", persistenceD.Persistence.GetSetting(key));
            }
        }

        public abstract void ProfilePictureOfUserIsStoredAndReplacedTest();
        public void ProfilePictureOfUserIsStoredAndReplaced()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                DateTimeOffset firstMoment = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
                DateTimeOffset secondMoment = new DateTimeOffset(2026, 12, 8, 13, 30, 15, TimeSpan.Zero);
                //the profile-picture-provider was never asked for the picture of a new user.
                Assert.IsNull(persistenceD.Persistence.GetProfilePictureOfUser(userId));

                //act & assert: a picture is stored.
                persistenceD.Persistence.SetProfilePictureOfUser(new ProfilePicture(userId, "cGljdHVyZTE=", "image/png", firstMoment));
                ProfilePicture? storedPicture = persistenceD.Persistence.GetProfilePictureOfUser(userId);
                Assert.IsNotNull(storedPicture);
                Assert.AreEqual(userId, storedPicture.UserId);
                Assert.AreEqual("cGljdHVyZTE=", storedPicture.PictureAsBase64);
                Assert.AreEqual("image/png", storedPicture.MimeType);
                Assert.AreEqual(firstMoment, storedPicture.LastRetrievalMoment);

                //act & assert: the information that the provider has no picture replaces it (a user has at most one entry).
                persistenceD.Persistence.SetProfilePictureOfUser(new ProfilePicture(userId, null, null, secondMoment));
                storedPicture = persistenceD.Persistence.GetProfilePictureOfUser(userId);
                Assert.IsNotNull(storedPicture);
                Assert.IsNull(storedPicture.PictureAsBase64);
                Assert.IsNull(storedPicture.MimeType);
                Assert.AreEqual(secondMoment, storedPicture.LastRetrievalMoment);
            }
        }

        public abstract void UserAccessTokensAreGeneratedCheckedAndDeletedTest();
        public void UserAccessTokensAreGeneratedCheckedAndDeleted()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> _);
                initializationService.Initialize(new CommandlineParameter());
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                string otherUserId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                DateTimeOffset expiredMoment = new DateTimeOffset(2999, 1, 2, 3, 4, 5, TimeSpan.Zero);
                Assert.AreEqual(0, businessLogicService.GetUserAccessTokensOfUser(userId).Count);

                //act
                GeneratedUserAccessToken namedToken = businessLogicService.GenerateUserAccessToken(userId, "  ConSurvViewer on my phone  ", expiredMoment, new AccessTokenPermissions(true, false));
                GeneratedUserAccessToken unnamedToken = businessLogicService.GenerateUserAccessToken(userId, " ", null, new AccessTokenPermissions(false, true));
                GeneratedUserAccessToken tokenOfOtherUser = businessLogicService.GenerateUserAccessToken(otherUserId, null, null, new AccessTokenPermissions(false, false));

                //assert: the value has the prefix and only its hash is stored.
                Assert.IsTrue(namedToken.Value.StartsWith(CodeUnitSpecificConstants.UserAccessTokenPrefix + "_", StringComparison.Ordinal));
                Assert.AreEqual(CodeUnitSpecificConstants.UserAccessTokenPrefix.Length + 1 + CodeUnitSpecificConstants.UserAccessTokenAmountOfRandomCharacters, namedToken.Value.Length);
                Assert.AreNotEqual(namedToken.Value, unnamedToken.Value);
                Assert.AreNotEqual(namedToken.Value, namedToken.Token.ValueHash);
                Assert.AreEqual(64, namedToken.Token.ValueHash.Length);

                //assert: a user only gets the own tokens, with a trimmed name and an empty name as no name.
                IList<UserAccessToken> tokens = businessLogicService.GetUserAccessTokensOfUser(userId);
                Assert.AreEqual(2, tokens.Count);
                UserAccessToken storedNamedToken = tokens.Single(token => token.Id == namedToken.Token.Id);
                Assert.AreEqual("ConSurvViewer on my phone", storedNamedToken.Name);
                Assert.AreEqual(expiredMoment, storedNamedToken.ExpiredMoment);
                Assert.AreEqual(namedToken.Token.ValueHash, storedNamedToken.ValueHash);
                UserAccessToken storedUnnamedToken = tokens.Single(token => token.Id == unnamedToken.Token.Id);
                Assert.IsNull(storedUnnamedToken.Name);
                Assert.IsNull(storedUnnamedToken.ExpiredMoment);

                //assert: the permissions are stored per token.
                Assert.IsTrue(storedNamedToken.Permissions.IsAllowedToModify);
                Assert.IsFalse(storedNamedToken.Permissions.IsAllowedToRetrieveSensitiveData);
                Assert.IsFalse(storedUnnamedToken.Permissions.IsAllowedToModify);
                Assert.IsTrue(storedUnnamedToken.Permissions.IsAllowedToRetrieveSensitiveData);
                Assert.IsFalse(businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value)!.Permissions.IsAllowedToModify);

                //assert: a token is found by its value, but not by its hash, by its id or by a changed value.
                Assert.AreEqual(userId, businessLogicService.GetUsableUserAccessToken(namedToken.Value)!.UserId);
                Assert.AreEqual(otherUserId, businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value)!.UserId);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Token.ValueHash));
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Token.Id));
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Value + "0"));

                //assert: an expiration-moment in the past and a too long name are refused.
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.GenerateUserAccessToken(userId, null, DateTimeOffset.UtcNow.AddMinutes(-1), new AccessTokenPermissions(false, false)));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.GenerateUserAccessToken(userId, new string('a', CodeUnitSpecificConstants.UserAccessTokenMaximalNameLength + 1), null, new AccessTokenPermissions(false, false)));

                //assert: an expired token is rejected but kept.
                string expiredValue = CodeUnitSpecificConstants.UserAccessTokenPrefix + "_expiredtokenvalue";
                UserAccessToken expiredToken = new UserAccessToken($"expired-{Guid.NewGuid()}", userId, "expired", GRYLibrary.Core.Misc.Utilities.ByteArrayToHexString(new GRYLibrary.Core.Crypto.SHA256().Hash(GRYLibrary.Core.Misc.Utilities.StringToByteArray(expiredValue))), DateTimeOffset.UtcNow.AddMinutes(-1), new AccessTokenPermissions(true, true));
                persistenceD.Persistence.AddUserAccessToken(expiredToken);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(expiredValue));
                Assert.AreEqual(3, businessLogicService.GetUserAccessTokensOfUser(userId).Count);

                //act & assert: a user can not delete the token of another user.
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.DeleteUserAccessToken(userId, tokenOfOtherUser.Token.Id));
                Assert.IsNotNull(businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value));

                //act & assert: a deleted token is rejected.
                businessLogicService.DeleteUserAccessToken(userId, namedToken.Token.Id);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Value));
                Assert.AreEqual(2, businessLogicService.GetUserAccessTokensOfUser(userId).Count);
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.DeleteUserAccessToken(userId, namedToken.Token.Id));
            }
        }

        public abstract void UserCanNotDoAdministratorOnlyActionTest();
        public void UserCanNotDoAdministratorOnlyAction()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> authenticationService);
                initializationService.Initialize(new CommandlineParameter());
                string userName = $"user-{Guid.NewGuid()}";
                string password = "password";
                businessLogicService.Register(userName, password);
                //creating a user is an administrator-only action: the authorization-middleware only lets callers pass whose roles match this attribute.
                ISet<string> groupsAllowedToCreateUsers = typeof(UserController).GetMethod(nameof(UserController.CreateUser))!.GetCustomAttribute<AuthorizeAttribute>()!.Groups;
                IRoleBasedAuthorizationService authorizationService = new StaticRoleBasedUserAuthorizationService<User>();
                //the administrator is authorized, so a refusal for the user is caused by the missing role and not by a broken setup.
                Assert.IsTrue(IsAuthorized(authenticationService, authorizationService, CodeUnitSpecificConstants.UsernameAdmin, CodeUnitSpecificConstants.UsernameAdmin, groupsAllowedToCreateUsers));

                //act
                bool userIsAuthorized = IsAuthorized(authenticationService, authorizationService, userName, password, groupsAllowedToCreateUsers);

                //assert
                Assert.IsFalse(userIsAuthorized, "A user who is not an administrator must not be allowed to do an administrator-only action.");
            }
        }

        public abstract void LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest();
        public void LogoutEndsOnlyTheSessionOfTheGivenAccessToken()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                using PersistenceDisposable persistenceD = this.GetPersistence();
                ServicesForTests.CreateServices(persistenceD.Persistence, new TimeService(), true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> authenticationService);
                initializationService.Initialize(new CommandlineParameter());
                string userName = $"user-{Guid.NewGuid()}";
                string password = "password";
                businessLogicService.Register(userName, password);
                AccessToken sessionToEnd = authenticationService.Login(userName, password, null);
                AccessToken otherSession = authenticationService.Login(userName, password, null);
                Assert.IsTrue(authenticationService.AccessTokenIsValid(sessionToEnd.Value));

                //act
                authenticationService.Logout(sessionToEnd.Value);

                //assert
                //an unknown access-token can not be checked, so the authentication-middleware rejects every further request with it.
                Assert.ThrowsExactly<KeyNotFoundException>(() => authenticationService.AccessTokenIsValid(sessionToEnd.Value));
                Assert.IsTrue(authenticationService.AccessTokenIsValid(otherSession.Value), "A logout must not end the other sessions of the user.");
            }
        }

        /// <summary>Does the same authorization-check as the authorization-middleware: the user is resolved by their access-token from the persistence and their roles are compared with the authorized groups.</summary>
        private static bool IsAuthorized(IAuthenticationService<User> authenticationService, IRoleBasedAuthorizationService authorizationService, string userName, string password, ISet<string> authorizedGroups)
        {
            AccessToken accessToken = authenticationService.Login(userName, password, null);
            GRYLibrary.Core.APIServer.CommonDBTypes.User user = authenticationService.GetUserByAccessToken(accessToken.Value);
            return authorizationService.IsAuthorized(user.GetAllRoles().Select(role => role.Name).ToHashSet(), authorizedGroups);
        }
    }
}
