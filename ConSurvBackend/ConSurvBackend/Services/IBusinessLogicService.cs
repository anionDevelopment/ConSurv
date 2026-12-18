using GRYLibrary.Core.APIServer.Utilities;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Model.RecordStates;
using ConSurvBackend.Core.Model.SpecialFunctions.ONVIF.Commands;
using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace ConSurvBackend.Core.Services
{
    public interface IBusinessLogicService
    {
        /// <summary>Generates a new access-token for the given user. Only the hash of its value is stored.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="name">The optional name of the token. It is trimmed; an empty name is treated as no name.</param>
        /// <param name="expiredMoment">The optional moment from which on the token is rejected. It must be in the future.</param>
        /// <param name="permissions">The permissions of the token. They can not be changed afterwards.</param>
        /// <returns>The stored token and its value, which is available only now.</returns>
        public GeneratedUserAccessToken GenerateUserAccessToken(string userId, string? name, DateTimeOffset? expiredMoment, AccessTokenPermissions permissions);

        /// <summary>Returns all access-tokens which the given user generated, including the expired ones.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The tokens, ordered by their id.</returns>
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId);

        /// <summary>Deletes an access-token of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="userAccessTokenId">The id of the token.</param>
        /// <exception cref="KeyNotFoundException">If the user has no token with this id (also if the token belongs to another user).</exception>
        public void DeleteUserAccessToken(string userId, string userAccessTokenId);

        /// <summary>Returns the access-token with the given value if it can be used for an authentication.</summary>
        /// <param name="value">The value which a client sent.</param>
        /// <returns>The token, or <see langword="null"/> if the value is not the value of a token or if the token is expired.</returns>
        public UserAccessToken? GetUsableUserAccessToken(string value);

        /// <summary>Returns the color-scheme the given user chose.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>"system", "light" or "dark", or <see langword="null"/> if the user did not choose a color-scheme.</returns>
        public string? GetThemeOfUser(string userId);

        /// <summary>Sets the color-scheme of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="theme">"system", "light" or "dark", or <see langword="null"/> to remove the choice of the user.</param>
        public void SetThemeOfUser(string userId, string? theme);

        /// <summary>Returns the format in which the given user wants timestamps to be shown.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The chosen time-format, or <see langword="null"/> if the user did not choose one.</returns>
        public TimeFormat? GetTimeFormatOfUser(string userId);

        /// <summary>Sets the format in which the given user wants timestamps to be shown.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="timeFormat">The name of a value of <see cref="TimeFormat"/>: "Iso8601", "American" or "European", or <see langword="null"/> to remove the choice of the user.</param>
        public void SetTimeFormatOfUser(string userId, string? timeFormat);

        /// <summary>Returns the culture which the given user chose as the language of the user-interface.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The chosen culture-identifier (for example "en" or "de-AT"), or <see langword="null"/> if the user did not choose one.</returns>
        public string? GetCultureOfUser(string userId);

        /// <summary>Sets the culture which the given user chose as the language of the user-interface.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="culture">A culture-identifier (for example "en" or "de-AT"), or <see langword="null"/> to remove the choice of the user.</param>
        public void SetCultureOfUser(string userId, string? culture);

        /// <summary>Sets all preferences of the given user at once. If one of the values is refused then none of them is stored.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="timeFormat">See <see cref="SetTimeFormatOfUser"/>.</param>
        /// <param name="culture">See <see cref="SetCultureOfUser"/>.</param>
        public void SetPreferencesOfUser(string userId, string? timeFormat, string? culture);

        /// <summary>
        /// Creates a new camera with the given name and stream URL.
        /// </summary>
        /// <param name="name">The display name of the camera.</param>
        /// <param name="streamURL">The RTSP or HTTP stream URL of the camera.</param>
        /// <returns>Returns the id of the created camera</returns>
        public string CreateCamera(string name, string streamURL);

        /// <summary>
        /// Checks whether the given camera is currently reachable.
        /// </summary>
        /// <param name="camera">The camera to check.</param>
        /// <returns>A tuple where the first element indicates availability and the second element contains the exception if unavailable, or <c>null</c> if available.</returns>
        public (bool,Exception?) IsAvailable(Camera camera);

        /// <summary>
        /// Retrieves the current recording state of the given camera.
        /// </summary>
        /// <param name="camera">The camera to query.</param>
        /// <returns>The current <see cref="RecordState"/> of the camera.</returns>
        public RecordState GetCurrentRecordingInformation(Camera camera);

        /// <summary>
        /// Persists changes made to an existing camera and applies the updated recording mode.
        /// </summary>
        /// <param name="camera">The camera object with updated values.</param>
        public void UpdateCamera(Camera camera);

        /// <summary>
        /// Removes the camera with the specified id from the system.
        /// </summary>
        /// <param name="cameraId">The id of the camera to remove.</param>
        public void RemoveCamera(string cameraId);

        /// <summary>
        /// Sends an ONVIF command to the specified camera.
        /// </summary>
        /// <param name="cameraId">The id of the target camera.</param>
        /// <param name="onvifCommand">The ONVIF command to execute.</param>
        /// <exception cref="GRYLibrary.Core.Exceptions.BadRequestException">Thrown when the camera does not support ONVIF commands.</exception>
        public void RunONVIFCommand(string cameraId, ONVIFCommand onvifCommand);

        /// <summary>
        /// Retrieves a camera by its id.
        /// </summary>
        /// <param name="cameraId">The id of the camera to retrieve.</param>
        /// <returns>The <see cref="Camera"/> with the specified id.</returns>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">Thrown when no camera with the given id exists.</exception>
        public Camera GetCameraById(string cameraId);

        /// <summary>Sets whether motion is detected for a camera.</summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="motionDetectionIsEnabled">Whether motion is detected for the camera.</param>
        /// <exception cref="KeyNotFoundException">If no camera with the given id exists.</exception>
        public void SetMotionDetectionIsEnabled(string cameraId, bool motionDetectionIsEnabled);

        /// <summary>Stores that motion was detected for a camera.</summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="detectedMoment">The moment at which the motion was detected.</param>
        public void AddMotionDetection(string cameraId, DateTimeOffset detectedMoment);

        /// <summary>Returns the moments at which motion was detected for a camera, in ascending order.</summary>
        /// <param name="cameraId">The id of the camera.</param>
        /// <param name="fromMoment">The first moment of the time-frame (inclusive), or <see langword="null"/> for no lower bound.</param>
        /// <param name="untilMoment">The last moment of the time-frame (inclusive), or <see langword="null"/> for no upper bound.</param>
        /// <exception cref="KeyNotFoundException">If no camera with the given id exists.</exception>
        /// <exception cref="BadRequestException">If the time-frame ends before it begins.</exception>
        public IList<DateTimeOffset> GetMotionDetections(string cameraId, DateTimeOffset? fromMoment, DateTimeOffset? untilMoment);

        /// <summary>
        /// Returns the amount of defined cameras which currently provide a stream.
        /// </summary>
        /// <returns>The amount of defined cameras whose runtime-state is <see cref="Model.Internals.Available"/>.</returns>
        public int GetAmountOfStreamingCameras();

        /// <summary>
        /// Returns the disk-space which is used by the recordings of all cameras.
        /// </summary>
        /// <returns>The sum of the sizes of all files in the recordings-folders of all cameras in bytes.</returns>
        public long GetSizeOfAllRecordingsInBytes();

        /// <summary>
        /// Registers a new user with the given credentials.
        /// </summary>
        /// <param name="username">The desired username.</param>
        /// <param name="password">The plain-text password, which will be hashed before storage.</param>
        /// <returns>The id of the newly created user.</returns>
        public string Register(string username, string password);

        /// <summary>
        /// Creates the account of a user who logged in through an external login-provider for the first time.
        /// The same rules as for <see cref="Register"/> apply to the username.
        /// </summary>
        /// <param name="username">The desired username.</param>
        /// <param name="providerId">The id of the configured external login-provider the user belongs to.</param>
        /// <param name="subject">The identifier of the user at the external login-provider.</param>
        /// <param name="emailAddress">The email-address of the user, if the external login-provider provided one.</param>
        /// <returns>The newly created user.</returns>
        public Model.BusinessTypes.User RegisterExternalUser(string username, string providerId, string subject, string? emailAddress);

        /// <summary>
        /// Stores the given name and the family name of the person the given user belongs to.
        /// A name without a printable character is treated as not given.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="givenName">The given name.</param>
        /// <param name="familyName">The family name.</param>
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName);

        /// <summary>
        /// Checks whether a user with the given username already exists.
        /// </summary>
        /// <param name="username">The username to check.</param>
        /// <returns><c>true</c> if a user with that name exists; otherwise <c>false</c>.</returns>
        public bool UserWithNameExists(string username);

        /// <summary>
        /// Checks whether the given user is an administrator.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns><c>true</c> if the user has the role of the administrators; otherwise <c>false</c>.</returns>
        public bool UserIsAdministrator(string userId);

        /// <summary>
        /// Returns all cameras registered in the system.
        /// </summary>
        /// <returns>A dictionary mapping camera id to the corresponding <see cref="Camera"/> object.</returns>
        public IDictionary<string, Camera> GetAllCameras();

        /// <summary>
        /// Converts a <see cref="Camera"/> domain object to its DTO representation.
        /// </summary>
        /// <param name="camera">The camera to convert.</param>
        /// <returns>A <see cref="CameraDTO"/> populated with data from the camera.</returns>
        public CameraDTO ToDTO(Camera camera);

        /// <summary>
        /// Ensures that the specified user has the specified role assigned, adding the role if necessary.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="roleId">The id of the role.</param>
        public void EnsureUserHasRole(string userId, string roleId);

        /// <summary>
        /// Ensures that the specified user does not have the specified role.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="roleId">The id of the role.</param>
        public void EnsureUserDoesNotHaveRole(string userId, string roleId);

        /// <summary>
        /// Authenticates a user and returns a new access token on success.
        /// </summary>
        /// <param name="name">The username.</param>
        /// <param name="v">The plain-text password.</param>
        /// <param name="clientIPAddress">The IP address of the client which performs the login, or null if unknown.</param>
        /// <returns>A valid <see cref="AccessToken"/> for the authenticated user.</returns>
        /// <exception cref="GRYLibrary.Core.Exceptions.InvalidCredentialsException">Thrown when the credentials are invalid.</exception>
        public AccessToken Login(string name, string v, IPAddress? clientIPAddress);

        /// <summary>
        /// Retrieves a user by their id.
        /// </summary>
        /// <param name="userId">The id of the user to retrieve.</param>
        /// <returns>The <see cref="User"/> with the specified id.</returns>
        public User GetUser(string userId);

        /// <summary>
        /// Returns all recorded videos grouped by camera.
        /// </summary>
        /// <remarks>
        /// key: camera-id
        /// value: filenames of videos
        /// </remarks>
        public IDictionary<string, IList<string>> GetVideos();

        /// <summary>
        /// Returns the recorded videos of a camera, the newest one first. They are read directly from the filesystem.
        /// </summary>
        /// <remarks>
        /// The recording which is currently being written is not contained, because it is not playable until it is finished.
        /// </remarks>
        /// <param name="cameraId">The id of the camera.</param>
        /// <returns>The recorded videos with the moment at which each of them was started and their duration.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the camera does not exist.</exception>
        public IList<VideoFileDTO> GetVideosOfCamera(string cameraId);

        /// <summary>
        /// Deletes a specific recorded video for a camera.
        /// </summary>
        /// <param name="cameraId">The id of the camera that owns the video.</param>
        /// <param name="filename">The filename of the video to delete.</param>
        /// <exception cref="GRYLibrary.Core.Exceptions.BadRequestException">Thrown when the specified file does not exist.</exception>
        public void RemoveVideo(string cameraId,string filename);

        /// <summary>
        /// Returns a preview image of the specified recorded video.
        /// </summary>
        /// <param name="cameraId">The id of the camera that owns the video.</param>
        /// <param name="filename">The filename of the video.</param>
        /// <returns>A byte array containing the preview image data.</returns>
        byte[] GetPreviewOfVideo(string cameraId, string filename);

        /// <summary>
        /// Opens the specified recorded video file. The caller has to dispose the returned stream.
        /// </summary>
        /// <param name="cameraId">The id of the camera that owns the video.</param>
        /// <param name="filename">The filename of the video to retrieve.</param>
        /// <returns>A seekable stream with the content of the video file.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the camera or the specified file does not exist.</exception>
        /// <exception cref="GRYLibrary.Core.Exceptions.BadRequestException">Thrown when the filename is not a plain filename.</exception>
        Stream GetVideo(string cameraId, string filename);
    }
}
