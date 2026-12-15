using ConSurvBackend.Core.Services;
using GRYLibrary.Core.Misc;

namespace ConSurvBackend.Core.Miscellaneous
{
    /// <summary>
    /// Base class for database-type-specific SQL providers that load SQL scripts from embedded
    /// resources located under <c>ConSurvBackend.Core.Resources.Database.{databaseType}.Statements</c>.
    /// </summary>
    public abstract class SQLProvider : AbstractSQLProvider, ISQLProvider
    {
        /// <summary>
        /// Initializes a new instance of <see cref="SQLProvider"/> and configures the embedded-resource
        /// namespace for the given database type.
        /// </summary>
        /// <param name="databaseType">
        /// The database-type folder name (e.g. <c>MariaDB</c>, <c>PostgreSQL</c>) used to build the
        /// embedded-resource path.
        /// </param>
        public SQLProvider(string databaseType) : base($"ConSurvBackend.Core.Resources.Database.{databaseType}.Statements") { }

        public string GetScriptAddAccessToken()
        {
            return this.LoadSQLScript("AddAccessToken");
        }

        public string GetScriptAddRoleToUser()
        {
            return this.LoadSQLScript("AddRoleToUser");
        }

        public string GetScriptAddUser()
        {
            return this.LoadSQLScript("AddUser");
        }

        public string GetScriptCreateCamera()
        {
            return this.LoadSQLScript("CreateCamera");
        }

        public string GetScriptRemoveCamera()
        {
            return this.LoadSQLScript("RemoveCamera");
        }

        public string GetScriptUpdateCamera()
        {
            return this.LoadSQLScript("UpdateCamera");
        }

        public string GetScriptGetAccessToken()
        {
            return this.LoadSQLScript("GetAccessToken");
        }

        public string GetScriptRemoveAccessToken()
        {
            return this.LoadSQLScript("RemoveAccessToken");
        }

        public string GetScriptGetAllAccessTokenForUser()
        {
            return this.LoadSQLScript("GetAllAccessTokenForUser");
        }

        public string GetScriptGetAllCameras()
        {
            return this.LoadSQLScript("GetAllCameras");
        }

        public string GetScriptGetAllInheritedRoleIds()
        {
            return this.LoadSQLScript("GetAllInheritedRoleIds");
        }

        public string GetScriptGetAllRoles()
        {
            return this.LoadSQLScript("GetAllRoles");
        }

        public string GetScriptGetDirectlyInheritedRoleIds()
        {
            return this.LoadSQLScript("GetDirectlyInheritedRoleIds");
        }

        public string GetScriptGetRoleById()
        {
            return this.LoadSQLScript("GetRoleById");
        }

        public string GetScriptGetRoleByName()
        {
            return this.LoadSQLScript("GetRoleByName");
        }

        public string GetScriptGetUserById()
        {
            return this.LoadSQLScript("GetUserById");
        }

        public string GetScriptGetUserByName()
        {
            return this.LoadSQLScript("GetUserByName");
        }

        /// <inheritdoc />
        public string GetScriptGetUserByExternalLogin()
        {
            return this.LoadSQLScript("GetUserByExternalLogin");
        }

        public string GetScriptGetThemeOfUser()
        {
            return this.LoadSQLScript("GetThemeOfUser");
        }

        public string GetScriptSetThemeOfUser()
        {
            return this.LoadSQLScript("SetThemeOfUser");
        }

        public string GetScriptRemoveThemeOfUser()
        {
            return this.LoadSQLScript("RemoveThemeOfUser");
        }

        public string GetScriptGetTimeFormatOfUser()
        {
            return this.LoadSQLScript("GetTimeFormatOfUser");
        }

        public string GetScriptSetTimeFormatOfUser()
        {
            return this.LoadSQLScript("SetTimeFormatOfUser");
        }

        public string GetScriptRemoveTimeFormatOfUser()
        {
            return this.LoadSQLScript("RemoveTimeFormatOfUser");
        }

        public string GetScriptGetCultureOfUser()
        {
            return this.LoadSQLScript("GetCultureOfUser");
        }

        public string GetScriptSetCultureOfUser()
        {
            return this.LoadSQLScript("SetCultureOfUser");
        }

        public string GetScriptRemoveCultureOfUser()
        {
            return this.LoadSQLScript("RemoveCultureOfUser");
        }

        public string GetScriptGetSetting()
        {
            return this.LoadSQLScript("GetSetting");
        }

        public string GetScriptSetSetting()
        {
            return this.LoadSQLScript("SetSetting");
        }

        public string GetScriptGetProfilePictureOfUser()
        {
            return this.LoadSQLScript("GetProfilePictureOfUser");
        }

        public string GetScriptSetProfilePictureOfUser()
        {
            return this.LoadSQLScript("SetProfilePictureOfUser");
        }

        public string GetScriptAddUserAccessToken()
        {
            return this.LoadSQLScript("AddUserAccessToken");
        }

        public string GetScriptGetUserAccessTokensOfUser()
        {
            return this.LoadSQLScript("GetUserAccessTokensOfUser");
        }

        public string GetScriptGetUserAccessTokenByValueHash()
        {
            return this.LoadSQLScript("GetUserAccessTokenByValueHash");
        }

        public string GetScriptDeleteUserAccessToken()
        {
            return this.LoadSQLScript("DeleteUserAccessToken");
        }

        public string GetScriptSetMotionDetectionIsEnabledOfCamera()
        {
            return this.LoadSQLScript("SetMotionDetectionIsEnabledOfCamera");
        }

        public string GetScriptAddMotionDetection()
        {
            return this.LoadSQLScript("AddMotionDetection");
        }

        public string GetScriptGetMotionDetectionsOfCamera()
        {
            return this.LoadSQLScript("GetMotionDetectionsOfCamera");
        }

        public string GetScriptSetNameOfPersonOfUser()
        {
            return this.LoadSQLScript("SetNameOfPersonOfUser");
        }

        public string GetScriptInsertRole()
        {
            return this.LoadSQLScript("InsertRole");
        }

        public string GetScriptIsCamera()
        {
            return this.LoadSQLScript("IsCamera");
        }

        public string GetScriptResetDatabase()
        {
            return this.LoadSQLScript("ResetDatabase");
        }

        public string GetScriptRoleExists()
        {
            return this.LoadSQLScript("RoleExists");
        }

        public string GetScriptAddDirectlyInheritedRoles()
        {
            return this.LoadSQLScript("AddDirectlyInheritedRoles");
        }

        public string GetScriptDeleteDirectlyInheritedRoles()
        {
            return this.LoadSQLScript("DeleteDirectlyInheritedRoles");
        }

        public string GetScriptUpdateRole()
        {
            return this.LoadSQLScript("UpdateRole");
        }

        public string GetScriptUserHasRole()
        {
            return this.LoadSQLScript("UserHasRole");
        }

        public string GetScriptUserWithIdExists()
        {
            return this.LoadSQLScript("UserWithIdExists");
        }

        public string GetScriptUserWithNameExists()
        {
            return this.LoadSQLScript("UserWithNameExists");
        }
    }
}
