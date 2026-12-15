using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.Services;
using GRYLibrary.Core.APIServer.Services.Trans;
using System;
using System.Collections.Generic;

namespace ConSurvBackend.Core.Services
{
    public interface IPersistence : IExternalService, IAuthenticationServicePersistence<User>
    {
        /// <summary>
        /// Resets the persistence store to a clean state, removing all camera data.
        /// </summary>
        public void Reset();

        /// <summary>Returns the color-scheme which the given user chose, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored color-scheme, or <see langword="null"/> if the user has none.</returns>
        public string? GetThemeOfUser(string userId);

        /// <summary>Stores (inserts or updates) the color-scheme of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="theme">The color-scheme to store. Only "system", "light" and "dark" can be stored.</param>
        public void SetThemeOfUser(string userId, string theme);

        /// <summary>Removes the color-scheme of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveThemeOfUser(string userId);

        /// <summary>Returns the format in which the given user wants timestamps to be shown, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored time-format, or <see langword="null"/> if the user has none.</returns>
        public TimeFormat? GetTimeFormatOfUser(string userId);

        /// <summary>Stores (inserts or updates) the format in which the given user wants timestamps to be shown.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="timeFormat">The time-format to store.</param>
        public void SetTimeFormatOfUser(string userId, TimeFormat timeFormat);

        /// <summary>Removes the time-format of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveTimeFormatOfUser(string userId);

        /// <summary>Returns the culture which the given user chose as the language of the user-interface, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored culture-identifier, or <see langword="null"/> if the user has none.</returns>
        public string? GetCultureOfUser(string userId);

        /// <summary>Stores (inserts or updates) the culture of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="culture">The culture-identifier to store, for example "en" or "de-AT".</param>
        public void SetCultureOfUser(string userId, string culture);

        /// <summary>Removes the culture of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveCultureOfUser(string userId);

        /// <summary>Returns the value of the setting with the given key, or <see langword="null"/> if the setting is not set.</summary>
        /// <param name="key">The key of the setting.</param>
        /// <returns>The stored value, or <see langword="null"/> if no value is stored for the key.</returns>
        public string? GetSetting(string key);

        /// <summary>Stores (inserts or updates) the value of the setting with the given key.</summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="value">The value to store.</param>
        public void SetSetting(string key, string value);

        /// <summary>Returns the stored profile-picture of the given user, or <see langword="null"/> if the profile-picture-provider was never asked for it.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored entry (which may state that the provider had no picture), or <see langword="null"/> if there is none.</returns>
        public ProfilePicture? GetProfilePictureOfUser(string userId);

        /// <summary>Stores (inserts or updates) the profile-picture of a user.</summary>
        /// <param name="profilePicture">The entry to store.</param>
        public void SetProfilePictureOfUser(ProfilePicture profilePicture);

        /// <summary>Stores a new access-token which a user generated.</summary>
        /// <param name="userAccessToken">The token to store. Its id and the hash of its value must not be used by another token.</param>
        public void AddUserAccessToken(UserAccessToken userAccessToken);

        /// <summary>Returns all access-tokens which the given user generated, ordered by their id.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The tokens of the user, including the expired ones.</returns>
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId);

        /// <summary>Returns the access-token (generated by a user) with the given hash of its value, or <see langword="null"/> if there is none.</summary>
        /// <param name="valueHash">The hex-encoded sha256-hash of the value of the token.</param>
        /// <returns>The token (which may be expired), or <see langword="null"/>.</returns>
        public UserAccessToken? GetUserAccessTokenByValueHash(string valueHash);

        /// <summary>Deletes the access-token with the given id if it belongs to the given user.</summary>
        /// <param name="userId">The id of the user who wants to delete the token.</param>
        /// <param name="userAccessTokenId">The id of the token.</param>
        /// <returns><see langword="true"/> if the token was deleted, <see langword="false"/> if the user has no token with this id.</returns>
        public bool DeleteUserAccessToken(string userId, string userAccessTokenId);

        /// <summary>
        /// Persists a new camera in the store.
        /// </summary>
        /// <param name="camera">The camera to create.</param>
        public void CreateCamera(Camera camera);

        /// <summary>
        /// Updates an existing camera in the store.
        /// </summary>
        /// <param name="camera">The camera with updated values.</param>
        public void UpdateCamera(Camera camera);

        /// <summary>
        /// Removes the camera with the given id from the store.
        /// </summary>
        /// <param name="cameraId">The id of the camera to remove.</param>
        public void RemoveCamera(string cameraId);

        /// <summary>
        /// Returns all cameras stored in the persistence layer.
        /// </summary>
        /// <remarks>
        /// dictionary-key: camera-id
        /// dictionary-value: camera-object
        /// </remarks>
        /// <returns>A dictionary mapping camera id to the corresponding <see cref="Camera"/> object.</returns>
        public IDictionary<string, Camera> GetAllCameras();

        /// <summary>
        /// Determines whether an entity with the given id is a camera.
        /// </summary>
        /// <param name="id">The id to check.</param>
        /// <returns><c>true</c> if the id belongs to a camera; otherwise <c>false</c>.</returns>
        public bool IsCamera(string id);

        /// <summary>Sets whether motion is detected for a camera.</summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="motionDetectionIsEnabled">Whether motion is detected for the camera.</param>
        public void SetMotionDetectionIsEnabled(string cameraId, bool motionDetectionIsEnabled);

        /// <summary>Stores a moment at which motion was detected for a camera.</summary>
        /// <param name="id">The id of the new entry.</param>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="detectedMoment">The moment at which the motion was detected.</param>
        public void AddMotionDetection(string id, string cameraId, DateTimeOffset detectedMoment);

        /// <summary>Returns the moments at which motion was detected for a camera, in ascending order.</summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="fromMoment">The first moment of the time-frame (inclusive), or <see langword="null"/> for no lower bound.</param>
        /// <param name="untilMoment">The last moment of the time-frame (inclusive), or <see langword="null"/> for no upper bound.</param>
        public IList<DateTimeOffset> GetMotionDetections(string cameraId, DateTimeOffset? fromMoment, DateTimeOffset? untilMoment);

        /// <summary>
        /// Returns the user that is linked to the given external OIDC provider and subject.
        /// Returns <see langword="null"/> if no such user exists.
        /// </summary>
        public User? GetUserByExternalLogin(string providerId, string subject);

        /// <summary>Stores the given name and the family name of the person the given user belongs to. A value which is <see langword="null"/> removes the stored one.</summary>
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName);

        /// <summary>Returns whether a user with the given external login exists.</summary>
        public bool UserWithExternalLoginExists(string providerId, string subject);

    }
}
