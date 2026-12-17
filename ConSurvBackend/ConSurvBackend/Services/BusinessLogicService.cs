using GRYLibrary.Core.APIServer.Utilities;
using ConSurvBackend.Core.Configuration;
using ConSurvBackend.Core.Misc;
using ConSurvBackend.Core.Model.Base;
using ConSurvBackend.Core.Model.BusinessTypes;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Model.Internals;
using ConSurvBackend.Core.Model.RecordModes;
using ConSurvBackend.Core.Model.RecordStates;
using ConSurvBackend.Core.Model.SpecialFunctions.ONVIF.Commands;
using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.Crypto;
using GRYLibrary.Core.Exceptions;
using GRYLibrary.Core.Logging.GRYLogger;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Globalization;
using System.Threading;

namespace ConSurvBackend.Core.Services
{
    public class BusinessLogicService : IBusinessLogicService
    {
        private static readonly SemaphoreSlim _Semaphore = new SemaphoreSlim(1, 1);
        private const int _AmountOfRecordingsWhichAreReadAtTheSameTime = 8;
        private readonly IGRYLog _Log;
        private readonly IAuthenticationService<User> _AuthenticationService;
        private readonly IPersistence _Persistence;
        private readonly ITimeService _TimeService;
        private readonly IAuditLog _AuditLog;
        private readonly IRandomnessProvider _RandomnessProvider;
        private readonly IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> _CodeUnitSpecificConfiguration;
        private readonly IRuntimeData _RuntimeData;
        private readonly IApplicationConstants<Constants.CodeUnitSpecificConstants> _Constants;

        /// <inheritdoc />
        public GeneratedUserAccessToken GenerateUserAccessToken(string userId, string? name, DateTimeOffset? expiredMoment, AccessTokenPermissions permissions)
        {
            string? trimmedName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            if (trimmedName != null && Constants.CodeUnitSpecificConstants.UserAccessTokenMaximalNameLength < trimmedName.Length)
            {
                throw new BadRequestException($"The name of an access-token must not be longer than {Constants.CodeUnitSpecificConstants.UserAccessTokenMaximalNameLength} characters.");
            }
            if (expiredMoment.HasValue && expiredMoment.Value <= this._TimeService.GetCurrentTimeInUTCAsDateTimeOffset())
            {
                throw new BadRequestException("The expiration-moment of an access-token must be in the future.");
            }
            string value = GRYLibrary.Core.Misc.Utilities.GenerateSecureRandomValue(Constants.CodeUnitSpecificConstants.UserAccessTokenPrefix, Constants.CodeUnitSpecificConstants.UserAccessTokenAmountOfRandomCharacters);
            UserAccessToken token = new UserAccessToken(GRYLibrary.Core.Misc.Utilities.GenerateSecureRandomValue(), userId, trimmedName, HashUserAccessTokenValue(value), expiredMoment, permissions);
            this._Persistence.AddUserAccessToken(token);
            this._AuditLog.Logger.Log($"User with id {userId} generated the access-token with id {token.Id} (allowed to modify: {permissions.IsAllowedToModify}, allowed to retrieve sensitive data: {permissions.IsAllowedToRetrieveSensitiveData}).", LogLevel.Information);
            return new GeneratedUserAccessToken(token, value);
        }

        /// <inheritdoc />
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId)
        {
            return this._Persistence.GetUserAccessTokensOfUser(userId);
        }

        /// <inheritdoc />
        public void DeleteUserAccessToken(string userId, string userAccessTokenId)
        {
            if (!this._Persistence.DeleteUserAccessToken(userId, userAccessTokenId))
            {
                throw new KeyNotFoundException($"The user has no access-token with id '{userAccessTokenId}'.");
            }
            this._AuditLog.Logger.Log($"User with id {userId} deleted the access-token with id {userAccessTokenId}.", LogLevel.Information);
        }

        /// <inheritdoc />
        public UserAccessToken? GetUsableUserAccessToken(string value)
        {
            if (!value.StartsWith(Constants.CodeUnitSpecificConstants.UserAccessTokenPrefix + "_", StringComparison.Ordinal))
            {
                return null;
            }
            UserAccessToken? token = this._Persistence.GetUserAccessTokenByValueHash(HashUserAccessTokenValue(value));
            if (token == null || token.IsExpiredAt(this._TimeService.GetCurrentTimeInUTCAsDateTimeOffset()))
            {
                return null;
            }
            return token;
        }

        /// <summary>Returns the hex-encoded sha256-hash of the value of an access-token, which is the only thing about the value which is stored.</summary>
        /// <remarks>A salt is not required because the value is a long random value and not a password chosen by a person.</remarks>
        private static string HashUserAccessTokenValue(string value)
        {
            return GRYLibrary.Core.Misc.Utilities.ByteArrayToHexString(new SHA256().Hash(GRYLibrary.Core.Misc.Utilities.StringToByteArray(value)));
        }

        /// <inheritdoc />
        public string? GetThemeOfUser(string userId)
        {
            // A value which is not valid anymore (because the set of the accepted values changed) is treated like a
            // value which was never chosen, so that the user-interface never has to deal with an unknown value.
            string? value = this._Persistence.GetThemeOfUser(userId);
            if (value == null || !Constants.CodeUnitSpecificConstants.Themes.Contains(value))
            {
                return null;
            }
            return value;
        }

        /// <inheritdoc />
        public void SetThemeOfUser(string userId, string? theme)
        {
            if (theme == null)
            {
                this._Persistence.RemoveThemeOfUser(userId);
                return;
            }
            if (!Constants.CodeUnitSpecificConstants.Themes.Contains(theme))
            {
                throw new BadRequestException($"'{theme}' is not a valid color-scheme. Valid are: {string.Join(", ", Constants.CodeUnitSpecificConstants.Themes)}.");
            }
            this._Persistence.SetThemeOfUser(userId, theme);
        }

        /// <inheritdoc />
        public TimeFormat? GetTimeFormatOfUser(string userId)
        {
            return this._Persistence.GetTimeFormatOfUser(userId);
        }

        /// <inheritdoc />
        public void SetTimeFormatOfUser(string userId, string? timeFormat)
        {
            if (timeFormat == null)
            {
                this._Persistence.RemoveTimeFormatOfUser(userId);
                return;
            }
            this._Persistence.SetTimeFormatOfUser(userId, ParseTimeFormat(timeFormat));
        }

        private static TimeFormat ParseTimeFormat(string timeFormat)
        {
            //the check for a defined name is required additionally, because the name of a number (for example "7") would be parsed too.
            if (!Enum.TryParse(timeFormat, false, out TimeFormat parsedTimeFormat) || !Enum.IsDefined(parsedTimeFormat) || parsedTimeFormat.ToString() != timeFormat)
            {
                throw new BadRequestException($"'{timeFormat}' is not a valid time-format. Valid are: {string.Join(", ", Enum.GetNames<TimeFormat>())}.");
            }
            return parsedTimeFormat;
        }

        /// <inheritdoc />
        public string? GetCultureOfUser(string userId)
        {
            return this._Persistence.GetCultureOfUser(userId);
        }

        /// <inheritdoc />
        public void SetCultureOfUser(string userId, string? culture)
        {
            if (culture == null)
            {
                this._Persistence.RemoveCultureOfUser(userId);
                return;
            }
            EnsureIsCultureIdentifier(culture);
            this._Persistence.SetCultureOfUser(userId, culture);
        }

        /// <inheritdoc />
        public void SetPreferencesOfUser(string userId, string? timeFormat, string? culture)
        {
            //every value is checked before the first one is stored, so that a refused request does not change a part of the preferences.
            if (timeFormat != null)
            {
                ParseTimeFormat(timeFormat);
            }
            if (culture != null)
            {
                EnsureIsCultureIdentifier(culture);
            }
            this.SetTimeFormatOfUser(userId, timeFormat);
            this.SetCultureOfUser(userId, culture);
        }

        private static void EnsureIsCultureIdentifier(string culture)
        {
            if (!Constants.CodeUnitSpecificConstants.CultureIdentifierRegex().IsMatch(culture))
            {
                throw new BadRequestException($"'{culture}' is not a valid culture-identifier. Valid are for example: en, de-AT.");
            }
        }

        public BusinessLogicService(IPersistence persistence, IServerLog log, ITimeService timeService, IAuthenticationService<User> authenticationService, IRandomnessProvider randomnessProvider, IAuditLog auditLog, IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> codeUnitSpecificConfiguration, IRuntimeData runtimeData, IApplicationConstants<Constants.CodeUnitSpecificConstants> constants)
        {
            this._Persistence = persistence;
            this._Log = log.Logger;
            this._TimeService = timeService;
            this._AuthenticationService = authenticationService;
            this._RandomnessProvider = randomnessProvider;
            this._AuditLog = auditLog;
            this._CodeUnitSpecificConfiguration = codeUnitSpecificConfiguration;
            this._RuntimeData = runtimeData;
            this._Constants = constants;
        }

        /// <summary>
        /// Characters that must not occur in a camera-name because they would break the FFmpeg command
        /// lines (shell/filter meta-characters) the camera-management-service builds from the name.
        /// </summary>
        private static readonly char[] _ForbiddenCameraNameCharacters = new char[] { '\'', '"', '|', '&', '*', '/', '\\' };

        /// <summary>
        /// Ensures the given camera-name does not contain any character which would either break the FFmpeg
        /// command-lines built from it or which is not visible in the user-interface. Throws a
        /// <see cref="BadRequestException"/> otherwise.
        /// </summary>
        /// <param name="name">The camera-name to validate.</param>
        /// <exception cref="BadRequestException">Thrown when the name is null or contains a forbidden character.</exception>
        private static void EnsureCameraNameIsValid(string name)
        {
            if (name is null)
            {
                throw new BadRequestException("The camera-name must not be null.");
            }
            foreach (char character in name)
            {
                if (CharacterIsForbiddenInACameraName(character))
                {
                    throw new BadRequestException($"The camera-name \"{name}\" contains the character U+{(int)character:X4}, which is not allowed. A camera-name must not contain whitespace, control-characters (which includes carriage-return and line-feed), invisible characters or any of the following characters: single-quote, double-quote, pipe, ampersand, asterisk, slash, backslash.");
                }
            }
        }

        /// <summary>Indicates whether the given character must not be part of a camera-name.</summary>
        /// <remarks>
        /// Two different reasons are combined here. Quote-, pipe-, ampersand-, asterisk- and slash-characters break the
        /// FFmpeg command-lines which are built from the name. Whitespace, control-characters (which includes
        /// carriage-return and line-feed) and format-characters like the zero-width space are refused because they are
        /// not visible: two cameras whose names differ only in such a character would be indistinguishable in the
        /// user-interface, and a carriage-return or line-feed additionally allows to forge additional lines in every
        /// log-entry and command-line which contains the name.
        /// </remarks>
        private static bool CharacterIsForbiddenInACameraName(char character)
        {
            if (char.IsWhiteSpace(character) || char.IsControl(character))
            {
                return true;
            }
            UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == UnicodeCategory.Format || category == UnicodeCategory.Surrogate || category == UnicodeCategory.PrivateUse)
            {
                return true;
            }
            return _ForbiddenCameraNameCharacters.Contains(character);
        }

        private static void Semaphore(SemaphoreSlim semaphore, Action action)
        {
            semaphore.Wait();
            try { action(); }
            finally { semaphore.Release(); }
        }

        private static T Semaphore<T>(SemaphoreSlim semaphore, Func<T> func)
        {
            semaphore.Wait();
            try { return func(); }
            finally { semaphore.Release(); }
        }

        /// <inheritdoc />
        public string CreateCamera(string name, string streamURL) => Semaphore(_Semaphore, () => this.CreateCameraCore(name, streamURL));
        private string CreateCameraCore(string name, string streamURL)
        {
            EnsureCameraNameIsValid(name);
            Camera camera = new Camera(this.GetUnusedId(streamURL), name);
            camera.VideoInformation.StreamURL = streamURL;
            this._Persistence.CreateCamera(camera);
            this._AuditLog.Logger.Log($"Created camera {camera.Id}.", LogLevel.Information);
            return camera.Id;
        }

        /// <summary>
        /// Computes a short deterministic id from an RTSP link by hashing the URL (after escaping embedded credentials and removing the port) and taking the first 6 hex characters.
        /// </summary>
        /// <param name="rtspLink">The stream URL to derive the id from.</param>
        /// <returns>A 6-character hex string used as the camera id.</returns>
        private string GetId(string rtspLink)
        {
            string linkWhichIdentifiesTheCamera = Misc.Utilities.RemovePortFromLink(Misc.Utilities.EscapeBasicAuthPasswords(rtspLink));
            return GRYLibrary.Core.Misc.Utilities.ByteArrayToHexString(new SHA256().Hash(GRYLibrary.Core.Misc.Utilities.StringToByteArray(linkWhichIdentifiesTheCamera)))[..6];
        }

        /// <summary>
        /// Returns an id which is derived from the given stream-URL and which is not used by an already
        /// existing camera yet. Since the id is derived from the stream-URL alone, two cameras which are
        /// created with the same stream-URL (which is always the case for cameras created with the default
        /// stream-URL and adjusted afterwards) would otherwise get the same id and the second camera would
        /// replace the first one.
        /// </summary>
        /// <param name="rtspLink">The stream URL to derive the id from.</param>
        /// <returns>A 6-character hex string which is not used as a camera-id yet.</returns>
        /// <exception cref="InternalAlgorithmException">Thrown when no unused id could be found.</exception>
        private string GetUnusedId(string rtspLink)
        {
            IDictionary<string, Camera> existingCameras = this.GetAllCamerasCore();
            string result = this.GetId(rtspLink);
            uint discriminator = 0;
            while (existingCameras.ContainsKey(result))
            {
                discriminator = discriminator + 1;
                if (discriminator == uint.MaxValue)
                {
                    throw new InternalAlgorithmException($"Could not calculate an unused camera-id for the given stream-URL.");
                }
                result = this.GetId($"{rtspLink}#{discriminator}");
            }
            return result;
        }

        /// <inheritdoc />
        public (bool, Exception?) IsAvailable(Camera camera) => Semaphore(_Semaphore, () => this.IsAvailableCore(camera));
        private (bool, Exception?) IsAvailableCore(Camera camera)
        {
            // The runtime-data is used here, because it is the state which the camera-management-service really determined for the camera
            // (whether its media-processes run and provide its stream). The record-state is something else: it only says whether the camera records.
            if (this._RuntimeData.GetCameraInternals().TryGetValue(camera.Id, out CameraInternalsBase? cameraInternals))
            {
                if (cameraInternals is Available)
                {
                    return (true, null);
                }
                return (false, new DependencyNotAvailableException($"Camera {camera.Id} is not available. Current state: {cameraInternals.GetType().Name}."));
            }
            return (false, new DependencyNotAvailableException($"Camera {camera.Id} is not available. The camera-management-service did not determine its state yet."));
        }

        /// <inheritdoc />
        public RecordState GetCurrentRecordingInformation(Camera camera) => Semaphore(_Semaphore, () => this.GetCurrentRecordingInformationCore(camera));
        private RecordState GetCurrentRecordingInformationCore(Camera camera)
        {
            try
            {
                return new Idle();//TODO
            }
            catch
            {
                return new Unavailable();
            }
        }

        /// <inheritdoc />
        public void RunONVIFCommand(string cameraId, ONVIFCommand onvifCommand) => Semaphore(_Semaphore, () => this.RunONVIFCommandCore(cameraId, onvifCommand));
        private void RunONVIFCommandCore(string cameraId, ONVIFCommand onvifCommand)
        {
            Camera camera = this.GetCameraByIdCore(cameraId);
            this._Log.Log($"Running ONVIF-command {onvifCommand.GetType().Name} on camera {cameraId}.", LogLevel.Debug);
            if (camera.VideoInformation.SupportsPTZViaONVIF)
            {
                (bool, Exception?) result = onvifCommand.Accept(new RunONVIFCommandVisitor(camera));
                if (!result.Item1)
                {
                    throw result.Item2!;
                }
            }
            else
            {
                throw new BadRequestException($"Camera '{camera.Name}' is not able to process ONVIF-commands.");
            }
        }

        /// <inheritdoc />
        public void RemoveCamera(string cameraId) => Semaphore(_Semaphore, () => this.RemoveCameraCore(cameraId));
        private void RemoveCameraCore(string cameraId)
        {
            //TODO check permission
            Camera camera = this.GetCameraByIdCore(cameraId);
            camera.RecordMode = new NoRecording();
            this._Persistence.RemoveCamera(cameraId);
            this._AuditLog.Logger.Log($"Removed camera {camera.Id}.", LogLevel.Information);
        }

        /// <inheritdoc />
        public void UpdateCamera(Camera camera) => Semaphore(_Semaphore, () => this.UpdateCameraCore(camera));
        private void UpdateCameraCore(Camera camera)
        {
            //TODO check permission
            EnsureCameraNameIsValid(camera.Name);
            this._Persistence.UpdateCamera(camera);
            camera.RecordMode.Accept(new ChangeRecordingModeVisitor(camera, this._RuntimeData));
            this._AuditLog.Logger.Log($"Updated camera {camera.Id}.", LogLevel.Information);//TODO add information about why and by whom this was done
        }

        /// <inheritdoc />
        public Camera GetCameraById(string cameraId) => Semaphore(_Semaphore, () => this.GetCameraByIdCore(cameraId));
        private Camera GetCameraByIdCore(string cameraId)
        {
            //TODO check permission
            if (this.GetAllCamerasCore().TryGetValue(cameraId, out Camera? value))
            {
                return value;
            }
            else
            {
                throw new KeyNotFoundException($"No camera available with id '{cameraId}'.");
            }
        }

        /// <inheritdoc />
        public void SetMotionDetectionIsEnabled(string cameraId, bool motionDetectionIsEnabled) => Semaphore(_Semaphore, () => this.SetMotionDetectionIsEnabledCore(cameraId, motionDetectionIsEnabled));
        private void SetMotionDetectionIsEnabledCore(string cameraId, bool motionDetectionIsEnabled)
        {
            Camera camera = this.GetCameraByIdCore(cameraId);
            this._Persistence.SetMotionDetectionIsEnabled(camera.Id, motionDetectionIsEnabled);
            this._AuditLog.Logger.Log($"Motion-detection of camera {camera.Id} was {(motionDetectionIsEnabled ? "enabled" : "disabled")}.", LogLevel.Information);
        }

        /// <inheritdoc />
        public void AddMotionDetection(string cameraId, DateTimeOffset detectedMoment) => Semaphore(_Semaphore, () => this.AddMotionDetectionCore(cameraId, detectedMoment));
        private void AddMotionDetectionCore(string cameraId, DateTimeOffset detectedMoment)
        {
            this._Persistence.AddMotionDetection(GRYLibrary.Core.Misc.Utilities.GenerateSecureRandomValue(), cameraId, detectedMoment);
        }

        /// <inheritdoc />
        public IList<DateTimeOffset> GetMotionDetections(string cameraId, DateTimeOffset? fromMoment, DateTimeOffset? untilMoment) => Semaphore(_Semaphore, () => this.GetMotionDetectionsCore(cameraId, fromMoment, untilMoment));
        private IList<DateTimeOffset> GetMotionDetectionsCore(string cameraId, DateTimeOffset? fromMoment, DateTimeOffset? untilMoment)
        {
            Camera camera = this.GetCameraByIdCore(cameraId);
            if (fromMoment.HasValue && untilMoment.HasValue && untilMoment.Value < fromMoment.Value)
            {
                throw new BadRequestException("The time-frame must not end before it begins.");
            }
            return this._Persistence.GetMotionDetections(camera.Id, fromMoment, untilMoment);
        }

        /// <inheritdoc />
        public int GetAmountOfStreamingCameras() => Semaphore(_Semaphore, this.GetAmountOfStreamingCamerasCore);
        private int GetAmountOfStreamingCamerasCore()
        {
            // The runtime-data is used here (and not IsAvailableCore), because it is the state which the
            // camera-management-service really determined for each camera. Only defined cameras are counted, so that
            // the runtime-state of a camera which was removed in the meantime is not considered.
            ICollection<string> definedCameraIds = this.GetAllCamerasCore().Keys;
            return this._RuntimeData.GetCameraInternals()
                .Where(kvp => definedCameraIds.Contains(kvp.Key) && kvp.Value is Available)
                .Count();
        }

        /// <inheritdoc />
        public long GetSizeOfAllRecordingsInBytes() => Semaphore(_Semaphore, this.GetSizeOfAllRecordingsInBytesCore);
        private long GetSizeOfAllRecordingsInBytesCore()
        {
            string cameraDataFolder = Path.Combine(this._Constants.GetDataFolder(), "CameraData");
            if (!Directory.Exists(cameraDataFolder))
            {
                return 0;
            }
            long result = 0;
            foreach (string folder in Directory.GetDirectories(cameraDataFolder))
            {
                // The recordings-folder only exists for cameras which are (or were) recording, so its absence is a
                // regular state.
                string recordingsFolder = Path.Combine(folder, "Recordings");
                if (Directory.Exists(recordingsFolder))
                {
                    result += new DirectoryInfo(recordingsFolder).EnumerateFiles("*", SearchOption.AllDirectories).Sum(file => file.Length);
                }
            }
            return result;
        }

        /// <inheritdoc />
        public string Register(string username, string password) => Semaphore(_Semaphore, () => this.RegisterCore(username, password));
        private string RegisterCore(string username, string password)
        {
            this.EnsureUsernameIsUsableForNewUser(username);
            User newUser = User.Create(username, this._AuthenticationService.Hash(password), this._TimeService);
            this._AuthenticationService.AddUserTyped(newUser);
            this._AuditLog.Logger.Log($"User \"{newUser.Name}\" (Id: {newUser.Id}) registered.", LogLevel.Information);
            return newUser.Id;
        }

        /// <inheritdoc />
        public User RegisterExternalUser(string username, string providerId, string subject, string? emailAddress) => Semaphore(_Semaphore, () => this.RegisterExternalUserCore(username, providerId, subject, emailAddress));
        private User RegisterExternalUserCore(string username, string providerId, string subject, string? emailAddress)
        {
            this.EnsureUsernameIsUsableForNewUser(username);
            User newUser = User.CreateExternalUser(username, providerId, subject, this._TimeService);
            newUser.EMailAddress = emailAddress;
            this._AuthenticationService.AddUserTyped(newUser);
            Role userRole = this._AuthenticationService.GetRoleByName(Constants.CodeUnitSpecificConstants.RolenameUsers);
            this._AuthenticationService.EnsureUserHasRole(newUser.Id, userRole.Id);
            this._AuditLog.Logger.Log($"User \"{newUser.Name}\" (Id: {newUser.Id}) created on the first login through the external login-provider \"{providerId}\".", LogLevel.Information);
            return newUser;
        }

        /// <inheritdoc />
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName) => Semaphore(_Semaphore, () => this.SetNameOfPersonOfUserCore(userId, givenName, familyName));
        private void SetNameOfPersonOfUserCore(string userId, string? givenName, string? familyName)
        {
            this._Persistence.SetNameOfPersonOfUser(userId, NormalizeNameOfPerson(givenName), NormalizeNameOfPerson(familyName));
        }

        private static string? NormalizeNameOfPerson(string? name)
        {
            return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        }

        /// <summary>Checks the rules which a username has to meet. Every way of creating an account has to use this function, so that the same rules apply to all of them.</summary>
        private void EnsureUsernameIsUsableForNewUser(string username)
        {
            if (username == null || !Constants.CodeUnitSpecificConstants.UserNameRegex().IsMatch(username))
            {
                throw new BadRequestException("The username is not valid: it must begin and end with a printable character.");
            }
            // Reject a name which is already taken. The database enforces this as well (the unique-constraint on
            // Users.Name), but only the check here can answer with a usable error instead of letting a
            // constraint-violation surface as an internal error. It also covers the transient persistence, which
            // has no constraint at all.
            // Attention: the Core-variant has to be used here, because this method already runs inside the
            // semaphore and a SemaphoreSlim is not re-entrant - calling the public method would deadlock.
            if (this.UserWithNameExistsCore(username))
            {
                throw new BadRequestException($"The username '{username}' is already taken.");
            }
        }

        /// <inheritdoc />
        public bool UserWithNameExists(string username) => Semaphore(_Semaphore, () => this.UserWithNameExistsCore(username));
        private bool UserWithNameExistsCore(string username)
        {
            return this._Persistence.UserWithNameExists(username);
        }

        /// <inheritdoc />
        public bool UserIsAdministrator(string userId) => Semaphore(_Semaphore, () => this.UserIsAdministratorCore(userId));
        private bool UserIsAdministratorCore(string userId)
        {
            return this._AuthenticationService.GetUserTyped(userId).GetAllRoles().Where(role => role.Name == Constants.CodeUnitSpecificConstants.RolenameAdmins).Any();
        }

        /// <inheritdoc />
        public IDictionary<string, Camera> GetAllCameras() => Semaphore(_Semaphore, this.GetAllCamerasCore);
        private IDictionary<string, Camera> GetAllCamerasCore()
        {
            //TODO check permission
            return this._Persistence.GetAllCameras();
        }

        /// <inheritdoc />
        public CameraDTO ToDTO(Camera camera) => Semaphore(_Semaphore, () => this.ToDTOCore(camera));
        private CameraDTO ToDTOCore(Camera camera)
        {
            return new CameraDTO()
            {
                CameraId = camera.Id,
                Name = camera.Name,
                RecordModeDTO = camera.RecordMode.ToDTO(),
                VideoInformationDTO = camera.VideoInformation.ToDTO(),
                RecordStateDTO = this.GetCurrentRecordingInformationCore(camera).ToDTO(),
            };
        }

        /// <inheritdoc />
        public void EnsureUserHasRole(string userId, string roleId) => Semaphore(_Semaphore, () => this.EnsureUserHasRoleCore(userId, roleId));
        private void EnsureUserHasRoleCore(string userId, string roleId)
        {
            this._AuditLog.Logger.Log($"Add role with id {roleId} to user with id {userId}...", LogLevel.Information);
            this._AuthenticationService.EnsureUserHasRole(userId, roleId);
            //TODO add information about why and by whom this was done
        }

        /// <inheritdoc />
        public void EnsureUserDoesNotHaveRole(string userId, string roleId) => Semaphore(_Semaphore, () => this.EnsureUserDoesNotHaveRoleCore(userId, roleId));
        private void EnsureUserDoesNotHaveRoleCore(string userId, string roleId)
        {
            this._AuditLog.Logger.Log($"Unassign role with id {roleId} from user with id {userId}.", LogLevel.Information);
            this._AuthenticationService.EnsureUserDoesNotHaveRole(userId, roleId);
            //TODO add information about why and by whom this was done to auditlog
        }

        /// <inheritdoc />
        public User GetUser(string userId) => Semaphore(_Semaphore, () => this.GetUserCore(userId));
        private User GetUserCore(string userId)
        {
            return this._AuthenticationService.GetUserTyped(userId);
        }

        /// <inheritdoc />
        public AccessToken Login(string username, string password, IPAddress? clientIPAddress) => Semaphore(_Semaphore, () => this.LoginCore(username, password, clientIPAddress));
        private AccessToken LoginCore(string username, string password, IPAddress? clientIPAddress)
        {
            return this._AuthenticationService.Login(username, password, clientIPAddress);
        }

        /// <inheritdoc />
        public IDictionary<string, IList<string>> GetVideos() => Semaphore(_Semaphore, this.GetVideosCore);
        private IDictionary<string, IList<string>> GetVideosCore()
        {
            Dictionary<string, IList<string>> result = new Dictionary<string, IList<string>>();
            string cameraDataFolder = Path.Combine(this._Constants.GetDataFolder(), "CameraData");
            if (!Directory.Exists(cameraDataFolder))
            {
                return result;
            }
            foreach (string folder in Directory.GetDirectories(cameraDataFolder))
            {
                string cameraId = new DirectoryInfo(folder).Name;
                List<string> list = new List<string>();
                // The recordings-folder only exists for cameras which are (or were) recording, so its
                // absence is a regular state and must not let the entire listing fail.
                string recordingsFolder = Path.Combine(folder, "Recordings");
                if (Directory.Exists(recordingsFolder))
                {
                    foreach (string file in Directory.GetFiles(recordingsFolder))
                    {
                        list.Add(Path.GetFileName(file));
                    }
                }
                result.Add(cameraId, list);
            }
            return result;
        }

        /// <summary>
        /// Returns the absolute path of a recording of a camera. The camera-id is resolved against the
        /// existing cameras and the file-name must be a plain file-name, so that neither of both can be
        /// used to leave the recordings-folder of the camera.
        /// </summary>
        /// <param name="cameraId">The id of the camera the recording belongs to.</param>
        /// <param name="filename">The plain file-name of the recording.</param>
        /// <returns>The absolute path of the recording.</returns>
        /// <exception cref="BadRequestException">Thrown when the file-name is not a plain file-name.</exception>
        private string GetRecordingFile(string cameraId, string filename)
        {
            Camera camera = this.GetCameraByIdCore(cameraId);
            if (string.IsNullOrWhiteSpace(filename) || filename.Contains('/') || filename.Contains('\\') || filename != Path.GetFileName(filename) || filename == "." || filename == "..")
            {
                throw new BadRequestException($"\"{filename}\" is not a valid name of a recording.");
            }
            return Path.Combine(this._Constants.GetDataFolder(), "CameraData", camera.Id, "Recordings", filename);
        }

        /// <inheritdoc />
        public void RemoveVideo(string cameraId, string filename) => Semaphore(_Semaphore, () => this.RemoveVideoCore(cameraId, filename));
        private void RemoveVideoCore(string cameraId, string filename)
        {
            string fullPath = this.GetRecordingFile(cameraId, filename);
            if (File.Exists(fullPath))
            {
                this._Log.Log($"Removing recording \"{filename}\" of camera {cameraId}.", LogLevel.Debug);
                File.Delete(fullPath);
            }
            else
            {
                throw new BadRequestException($"File \"{filename}\" does not exist for camera \"{cameraId}\".");
            }
        }

        /// <inheritdoc />
        public byte[] GetPreviewOfVideo(string cameraId, string filename) => Semaphore(_Semaphore, () => this.GetPreviewOfVideoCore(cameraId, filename));
        private byte[] GetPreviewOfVideoCore(string cameraId, string filename)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public IList<VideoFileDTO> GetVideosOfCamera(string cameraId)
        {
            // Only the camera is looked up inside of the semaphore: a camera can have thousands of recordings, and reading
            // their information from the filesystem must not block everything else.
            Camera camera = this.GetCameraById(cameraId);
            DirectoryInfo recordingsFolder = new DirectoryInfo(Path.Combine(this._Constants.GetDataFolder(), "CameraData", camera.Id, "Recordings"));
            // The recordings-folder only exists for cameras which are (or were) recording, so its absence is a regular state.
            if (!recordingsFolder.Exists)
            {
                return new List<VideoFileDTO>();
            }
            List<VideoFile> videos = recordingsFolder.GetFiles($"*{VideoFile.FileExtension}")
                .Select(file => new VideoFile(file))
                .Where(video => video.Exists)
                .OrderByDescending(video => video.Timestamp)
                .ThenByDescending(video => video.Filename, StringComparer.Ordinal)
                .ToList();
            // Only the newest recording can be one which is still being written. It is not playable until it is finished.
            if (videos.Count > 0 && !videos[0].IsComplete())
            {
                videos.RemoveAt(0);
            }
            // Every file has to be opened to read its duration. The time for this is mostly spent on waiting for the filesystem, which is
            // noticeable for thousands of recordings, so several files are read at the same time.
            return videos
                .AsParallel()
                .AsOrdered()
                .WithDegreeOfParallelism(_AmountOfRecordingsWhichAreReadAtTheSameTime)
                .Select(video => new VideoFileDTO(video.Filename, video.Timestamp, video.GetDuration()?.TotalSeconds))
                .ToList();
        }

        /// <inheritdoc />
        public Stream GetVideo(string cameraId, string filename)
        {
            VideoFile video = new VideoFile(new FileInfo(Semaphore(_Semaphore, () => this.GetRecordingFile(cameraId, filename))));
            if (!video.Exists)
            {
                throw new KeyNotFoundException($"File \"{filename}\" does not exist for camera \"{cameraId}\".");
            }
            return video.Open();
        }
    }
}
