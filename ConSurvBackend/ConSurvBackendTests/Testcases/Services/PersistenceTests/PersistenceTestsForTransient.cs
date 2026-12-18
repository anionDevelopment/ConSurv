using ConSurvBackend.Core.Services;
using ConSurvBackend.Tests.TestUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace ConSurvBackend.Tests.Testcases.Services.PersistenceTests
{
    [TestClass]
    public class PersistenceTestsForTransient : PersistenceTestsBase
    {
        internal override PersistenceDisposable GetPersistence()
        {
            (TransientPersistence, ISet<IDisposable>) result = TestUtilities.Utilities.GetTransientPersistence();
            return new PersistenceDisposable(result.Item1, result.Item2);
        }

        [TestMethod(DisplayName =nameof(PersistenceTestsForTransient) + "." + nameof(CreateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void CreateCameraTest()
        {
            this.CreateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(RemoveCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void RemoveCameraTest()
        {
            this.RemoveCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(MotionDetectionIsEnabledIsStoredPerCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionIsEnabledIsStoredPerCameraTest()
        {
            this.MotionDetectionIsEnabledIsStoredPerCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest()
        {
            this.MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrame();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(UpdateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void UpdateCameraTest()
        {
            this.UpdateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(GetAllCamerasTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetAllCamerasTest()
        {
            this.GetAllCameras();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(ResetTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void ResetTest()
        {
            this.Reset();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest()
        {
            this.NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest()
        {
            this.ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest()
        {
            this.TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest()
        {
            this.CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(SettingIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void SettingIsStoredAndReplacedTest()
        {
            this.SettingIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest()
        {
            this.LogoutEndsOnlyTheSessionOfTheGivenAccessToken();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(UserAccessTokensAreGeneratedCheckedAndDeletedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserAccessTokensAreGeneratedCheckedAndDeletedTest()
        {
            this.UserAccessTokensAreGeneratedCheckedAndDeleted();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(ProfilePictureOfUserIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ProfilePictureOfUserIsStoredAndReplacedTest()
        {
            this.ProfilePictureOfUserIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForTransient) + "." + nameof(UserCanNotDoAdministratorOnlyActionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserCanNotDoAdministratorOnlyActionTest()
        {
            this.UserCanNotDoAdministratorOnlyAction();
        }
    }
}
