using ConSurvBackend.Tests.TestUtilities;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConSurvBackend.Tests.Testcases.Services.PersistenceTests
{
    [TestClass]
    public class PersistenceTestsForMariaDB : PersistenceTestsBaseForDatabase
    {
        private DatabaseTestFrameworkForMariaDB? _DatabaseFramework;

        [TestInitialize]
        public void TestInitialize()
        {
            _DatabaseFramework = ConSurvBackend.Tests.TestUtilities.Utilities.GetDatabaseTestFrameworkForMariaDB();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _DatabaseFramework?.Dispose();
            _DatabaseFramework = null;
        }

        protected override DatabaseTestFrameworkTemplate GetDatabaseTestFramework()
        {
            return _DatabaseFramework!;
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(CreateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void CreateCameraTest()
        {
            this.CreateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(RemoveCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void RemoveCameraTest()
        {
            this.RemoveCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(MotionDetectionIsEnabledIsStoredPerCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionIsEnabledIsStoredPerCameraTest()
        {
            this.MotionDetectionIsEnabledIsStoredPerCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest()
        {
            this.MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrame();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(UpdateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void UpdateCameraTest()
        {
            this.UpdateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(GetAllCamerasTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetAllCamerasTest()
        {
            this.GetAllCameras();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(ResetTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void ResetTest()
        {
            this.Reset();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest()
        {
            this.NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest()
        {
            this.ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest()
        {
            this.TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest()
        {
            this.CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(SettingIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void SettingIsStoredAndReplacedTest()
        {
            this.SettingIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest()
        {
            this.LogoutEndsOnlyTheSessionOfTheGivenAccessToken();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(UserAccessTokensAreGeneratedCheckedAndDeletedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserAccessTokensAreGeneratedCheckedAndDeletedTest()
        {
            this.UserAccessTokensAreGeneratedCheckedAndDeleted();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(ProfilePictureOfUserIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ProfilePictureOfUserIsStoredAndReplacedTest()
        {
            this.ProfilePictureOfUserIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForMariaDB) + "." + nameof(UserCanNotDoAdministratorOnlyActionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserCanNotDoAdministratorOnlyActionTest()
        {
            this.UserCanNotDoAdministratorOnlyAction();
        }


    }
}
