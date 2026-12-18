using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.Services.Trans;
using System;
using System.Collections.Generic;
using System.Linq;
using GUtilities = GRYLibrary.Core.Misc.Utilities;

namespace ConSurvBackend.Core.Services
{
    public sealed class TransientPersistence : IPersistence
    {
        private readonly IDictionary<string, Camera> _Cameras = new Dictionary<string, Camera>();
        private readonly IDictionary<string/*userid*/, string/*theme*/> _ThemesOfUsers = new Dictionary<string, string>();
        private readonly IDictionary<string/*userid*/, TimeFormat> _TimeFormatsOfUsers = new Dictionary<string, TimeFormat>();
        private readonly IDictionary<string/*userid*/, string/*culture*/> _CulturesOfUsers = new Dictionary<string, string>();
        private readonly IDictionary<string/*key*/, string/*value*/> _Settings = new Dictionary<string, string>();
        private readonly IDictionary<string/*userid*/, ProfilePicture> _ProfilePicturesOfUsers = new Dictionary<string, ProfilePicture>();
        private readonly IDictionary<string/*id*/, UserAccessToken> _UserAccessTokens = new Dictionary<string, UserAccessToken>();
        private readonly IList<(string CameraId, DateTimeOffset DetectedMoment)> _MotionDetections = new List<(string, DateTimeOffset)>();
        private readonly IAuthenticationServicePersistence<User> _TransientAuthenticationServicePersistence;

        public TransientPersistence(IAuthenticationServicePersistence<User> transientAuthenticationServicePersistence)
        {
            this._TransientAuthenticationServicePersistence = transientAuthenticationServicePersistence;
            this._Cameras = new Dictionary<string, Camera>();
            this.Initialize();
        }

        private void Initialize()
        {
            this.Reset();
        }

        public void Reset()
        {
            this._Cameras.Clear();
            this._ThemesOfUsers.Clear();
            this._TimeFormatsOfUsers.Clear();
            this._CulturesOfUsers.Clear();
            this._Settings.Clear();
            this._ProfilePicturesOfUsers.Clear();
            this._UserAccessTokens.Clear();
            this._MotionDetections.Clear();
        }

        /// <inheritdoc />
        public void AddUserAccessToken(UserAccessToken userAccessToken)
        {
            //the same constraints as in the database.
            if (this._UserAccessTokens.ContainsKey(userAccessToken.Id))
            {
                throw new ArgumentException($"An access-token with id '{userAccessToken.Id}' already exists.");
            }
            if (this._UserAccessTokens.Values.Any(token => token.ValueHash == userAccessToken.ValueHash))
            {
                throw new ArgumentException("An access-token with the same value already exists.");
            }
            this._UserAccessTokens[userAccessToken.Id] = userAccessToken;
        }

        /// <inheritdoc />
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId)
        {
            return this._UserAccessTokens.Values.Where(token => token.UserId == userId).OrderBy(token => token.Id, StringComparer.Ordinal).ToList();
        }

        /// <inheritdoc />
        public UserAccessToken? GetUserAccessTokenByValueHash(string valueHash)
        {
            return this._UserAccessTokens.Values.SingleOrDefault(token => token.ValueHash == valueHash);
        }

        /// <inheritdoc />
        public bool DeleteUserAccessToken(string userId, string userAccessTokenId)
        {
            if (this._UserAccessTokens.TryGetValue(userAccessTokenId, out UserAccessToken? token) && token.UserId == userId)
            {
                return this._UserAccessTokens.Remove(userAccessTokenId);
            }
            return false;
        }

        /// <inheritdoc />
        public string? GetThemeOfUser(string userId)
        {
            return this._ThemesOfUsers.TryGetValue(userId, out string? theme) ? theme : null;
        }

        /// <inheritdoc />
        public void SetThemeOfUser(string userId, string theme)
        {
            this._ThemesOfUsers[userId] = theme;
        }

        /// <inheritdoc />
        public void RemoveThemeOfUser(string userId)
        {
            this._ThemesOfUsers.Remove(userId);
        }

        /// <inheritdoc />
        public TimeFormat? GetTimeFormatOfUser(string userId)
        {
            return this._TimeFormatsOfUsers.TryGetValue(userId, out TimeFormat timeFormat) ? timeFormat : null;
        }

        /// <inheritdoc />
        public void SetTimeFormatOfUser(string userId, TimeFormat timeFormat)
        {
            this._TimeFormatsOfUsers[userId] = timeFormat;
        }

        /// <inheritdoc />
        public void RemoveTimeFormatOfUser(string userId)
        {
            this._TimeFormatsOfUsers.Remove(userId);
        }

        /// <inheritdoc />
        public string? GetCultureOfUser(string userId)
        {
            return this._CulturesOfUsers.TryGetValue(userId, out string? culture) ? culture : null;
        }

        /// <inheritdoc />
        public void SetCultureOfUser(string userId, string culture)
        {
            this._CulturesOfUsers[userId] = culture;
        }

        /// <inheritdoc />
        public void RemoveCultureOfUser(string userId)
        {
            this._CulturesOfUsers.Remove(userId);
        }

        /// <inheritdoc />
        public string? GetSetting(string key)
        {
            return this._Settings.TryGetValue(key, out string? value) ? value : null;
        }

        /// <inheritdoc />
        public void SetSetting(string key, string value)
        {
            this._Settings[key] = value;
        }

        /// <inheritdoc />
        public ProfilePicture? GetProfilePictureOfUser(string userId)
        {
            return this._ProfilePicturesOfUsers.TryGetValue(userId, out ProfilePicture? profilePicture) ? profilePicture : null;
        }

        /// <inheritdoc />
        public void SetProfilePictureOfUser(ProfilePicture profilePicture)
        {
            this._ProfilePicturesOfUsers[profilePicture.UserId] = profilePicture;
        }

        public void CreateCamera(Camera camera)
        {
            this._Cameras[camera.Id] = camera;
        }

        public void RemoveCamera(string cameraId)
        {
            this._Cameras.Remove(cameraId);
            //the moments of a camera are removed together with the camera, like in the database.
            foreach ((string CameraId, DateTimeOffset DetectedMoment) motionDetection in this._MotionDetections.Where(entry => entry.CameraId == cameraId).ToList())
            {
                this._MotionDetections.Remove(motionDetection);
            }
        }

        public void UpdateCamera(Camera camera)
        {
            //updating a camera does not change whether motion is detected for it, like in the database.
            if (this._Cameras.TryGetValue(camera.Id, out Camera? existingCamera))
            {
                camera.MotionDetectionIsEnabled = existingCamera.MotionDetectionIsEnabled;
            }
            this._Cameras[camera.Id] = camera;
        }

        /// <inheritdoc />
        public void SetMotionDetectionIsEnabled(string cameraId, bool motionDetectionIsEnabled)
        {
            if (this._Cameras.TryGetValue(cameraId, out Camera? camera))
            {
                camera.MotionDetectionIsEnabled = motionDetectionIsEnabled;
            }
        }

        /// <inheritdoc />
        public void AddMotionDetection(string id, string cameraId, DateTimeOffset detectedMoment)
        {
            this._MotionDetections.Add((cameraId, detectedMoment));
        }

        /// <inheritdoc />
        public IList<DateTimeOffset> GetMotionDetections(string cameraId, DateTimeOffset? fromMoment, DateTimeOffset? untilMoment)
        {
            return this._MotionDetections
                .Where(entry => entry.CameraId == cameraId && (fromMoment == null || fromMoment <= entry.DetectedMoment) && (untilMoment == null || entry.DetectedMoment <= untilMoment))
                .Select(entry => entry.DetectedMoment)
                .OrderBy(moment => moment)
                .ToList();
        }

        public void Dispose()
        {
            GUtilities.NoOperation();
        }

        public (bool, Exception?) IsAvailable()
        {
            return (true, null);
        }

        public bool UserWithNameExists(string username)
        {
            return this._TransientAuthenticationServicePersistence.UserWithNameExists(username);
        }

        public IDictionary<string, Camera> GetAllCameras()
        {
            return this._Cameras;
        }

        public IDictionary<string, User> GetAllUsers()
        {
            return this._TransientAuthenticationServicePersistence.GetAllUsers();
        }

        public ISet<Role> GetAllRoles()
        {
            return this._TransientAuthenticationServicePersistence.GetAllRoles();
        }

        public void AddRole(Role role)
        {
            this._TransientAuthenticationServicePersistence.AddRole(role);
        }

        public void UpdateRole(Role role)
        {
            this._TransientAuthenticationServicePersistence.UpdateRole(role);
        }

        public void DeleteRoleByName(string roleName)
        {
            this._TransientAuthenticationServicePersistence.DeleteRoleByName(roleName);
        }

        public bool AccessTokenExists(string accessToken, out User? user)
        {
            return this._TransientAuthenticationServicePersistence.AccessTokenExists(accessToken, out user);
        }

        public void AddUser(User newUser)
        {
            this._TransientAuthenticationServicePersistence.AddUser(newUser);
        }

        public bool UserWithIdExists(string userId)
        {
            return this._TransientAuthenticationServicePersistence.UserWithIdExists(userId);
        }

        public User GetUserById(string userId)
        {
            return this._TransientAuthenticationServicePersistence.GetUserById(userId);
        }

        public User GetUserByName(string userName)
        {
            return this._TransientAuthenticationServicePersistence.GetUserByName(userName);
        }

        public void RemoveUser(string userId)
        {
            this._TransientAuthenticationServicePersistence.RemoveUser(userId);
        }

        public bool RoleExists(string roleName)
        {
            return this._TransientAuthenticationServicePersistence.RoleExists(roleName);
        }

        public void AddRoleToUser(string userId, string roleId)
        {
            this._TransientAuthenticationServicePersistence.AddRoleToUser(userId, roleId);
        }

        public void RemoveRoleFromUser(string userId, string roleId)
        {
            this._TransientAuthenticationServicePersistence.RemoveRoleFromUser(userId, roleId);
        }

        public bool UserHasRole(string userId, string roleId)
        {
            return this._TransientAuthenticationServicePersistence.UserHasRole(userId, roleId);
        }

        public User GetUserByAccessToken(string accessToken)
        {
            return this._TransientAuthenticationServicePersistence.GetUserByAccessToken(accessToken);
        }

        public void UpdateUser(User user)
        {
            this._TransientAuthenticationServicePersistence.UpdateUser(user);
        }

        public AccessToken GetAccessToken(string accessToken)
        {
            return this._TransientAuthenticationServicePersistence.GetAccessToken(accessToken);
        }

        public void AddAccessToken(AccessToken newAccessToken)
        {
            this._TransientAuthenticationServicePersistence.AddAccessToken(newAccessToken);
        }

        public void RemoveAccessToken(string accessToken)
        {
            this._TransientAuthenticationServicePersistence.RemoveAccessToken(accessToken);
        }

        public ISet<AccessToken> GetAllAccessTokenOfUser(string userId)
        {
            return this._TransientAuthenticationServicePersistence.GetAllAccessTokenOfUser(userId);
        }

        public Role GetRoleByName(string roleName)
        {
            return this._TransientAuthenticationServicePersistence.GetRoleByName(roleName);
        }

        public bool IsCamera(string id)
        {
            return this._Cameras.ContainsKey(id);
        }

        public Role GetRoleById(string roleId)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName)
        {
            User user = this._TransientAuthenticationServicePersistence.GetAllUsers()[userId];
            user.GivenName = givenName;
            user.FamilyName = familyName;
        }

        /// <inheritdoc />
        public User? GetUserByExternalLogin(string providerId, string subject)
        {
            foreach (User user in this._TransientAuthenticationServicePersistence.GetAllUsers().Values)
            {
                if (user.ExternalLoginProvider == providerId && user.ExternalLoginSubject == subject)
                {
                    return user;
                }
            }
            return null;
        }

        /// <inheritdoc />
        public bool UserWithExternalLoginExists(string providerId, string subject)
        {
            return this.GetUserByExternalLogin(providerId, subject) != null;
        }
    }
}
