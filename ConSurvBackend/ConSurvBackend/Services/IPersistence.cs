using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.Services;
using GRYLibrary.Core.APIServer.Services.Trans;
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

        /// <summary>Returns the format in which the given user wants timestamps to be shown, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored time-format, or <see langword="null"/> if the user has none.</returns>
        public TimeFormat? GetTimeFormatOfUser(string userId);

        /// <summary>Stores (inserts or updates) the format in which the given user wants timestamps to be shown.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="timeFormat">The time-format to store.</param>
        public void SetTimeFormatOfUser(string userId, TimeFormat timeFormat);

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
