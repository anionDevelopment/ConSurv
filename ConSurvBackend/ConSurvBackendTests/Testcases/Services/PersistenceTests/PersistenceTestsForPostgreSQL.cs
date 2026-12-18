using ConSurvBackend.Tests.TestUtilities;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConSurvBackend.Tests.Testcases.Services.PersistenceTests
{
    [TestClass]
    public class PersistenceTestsForPostgreSQL : PersistenceTestsBaseForDatabase
    {

        private DatabaseTestFrameworkForPostgreSQL? _DatabaseFramework;

        [TestInitialize]
        public void TestInitialize()
        {
            _DatabaseFramework = ConSurvBackend.Tests.TestUtilities.Utilities.GetDatabaseTestFrameworkForPostgreSQL();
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

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(CreateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void CreateCameraTest()
        {
            this.CreateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(RemoveCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void RemoveCameraTest()
        {
            this.RemoveCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(MotionDetectionIsEnabledIsStoredPerCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionIsEnabledIsStoredPerCameraTest()
        {
            this.MotionDetectionIsEnabledIsStoredPerCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrameTest()
        {
            this.MotionDetectionsAreStoredPerCameraAndFilteredByTimeFrame();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(UpdateCameraTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void UpdateCameraTest()
        {
            this.UpdateCamera();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(GetAllCamerasTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetAllCamerasTest()
        {
            this.GetAllCameras();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(ResetTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void ResetTest()
        {
            this.Reset();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest()
        {
            this.NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest()
        {
            this.ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest()
        {
            this.TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest()
        {
            this.CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(SettingIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void SettingIsStoredAndReplacedTest()
        {
            this.SettingIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void LogoutEndsOnlyTheSessionOfTheGivenAccessTokenTest()
        {
            this.LogoutEndsOnlyTheSessionOfTheGivenAccessToken();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(UserAccessTokensAreGeneratedCheckedAndDeletedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserAccessTokensAreGeneratedCheckedAndDeletedTest()
        {
            this.UserAccessTokensAreGeneratedCheckedAndDeleted();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(ProfilePictureOfUserIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ProfilePictureOfUserIsStoredAndReplacedTest()
        {
            this.ProfilePictureOfUserIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(PersistenceTestsForPostgreSQL) + "." + nameof(UserCanNotDoAdministratorOnlyActionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserCanNotDoAdministratorOnlyActionTest()
        {
            this.UserCanNotDoAdministratorOnlyAction();
        }

    }
}
