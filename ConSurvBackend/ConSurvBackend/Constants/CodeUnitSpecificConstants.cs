using System;
using System.Text.RegularExpressions;

namespace ConSurvBackend.Core.Constants
{
    public partial class CodeUnitSpecificConstants
    {
        /// <summary>
        /// The prefix of the resource-names of the embedded configuration-file-migrations of this codeunit.
        /// </summary>
        internal const string ConfigurationFileMigrationsResourceNamePrefix = "ConSurvBackend.ConfigurationFileMigrations.";

        /// <summary>
        /// The rotation-interval of the logfiles: every day (in UTC) gets its own logfile.
        /// </summary>
        internal static readonly TimeSpan RotationIntervalOfLogFiles = TimeSpan.FromDays(1);

        /// <summary>
        /// The amount of days a rotated logfile is kept.
        /// </summary>
        internal const uint RetentionOfRotatedLogFilesInDays = 7;

        /// <summary>
        /// The amount of days a rotated logfile of the audit-log is kept (10 years), because the audit-log has to stay traceable for a long time.
        /// </summary>
        internal const uint RetentionOfRotatedAuditLogFilesInDays = 3650;

        public const string ProductName = "ConSurv";
        public const string UsernameAdmin = "admin";
        public const string RolenameAdmins = "Administrators";
        public const string RolenameModerators = "CameraManagers";
        public const string RolenameUsers = "Users";
        public const string WebControllerRoute = "Web";

        /// <summary>The maximal size of a binary result (for example a video) which a tool of the MCP-server returns (10 MiB). A result is transferred as base64 into the context of an AI, so a larger one would only exhaust it.</summary>
        public const int MCPMaximalSizeOfBinaryToolResultInBytes = 10 * 1024 * 1024;

        /// <summary>The scheme of the uri which identifies a binary result of a tool of the MCP-server.</summary>
        public const string MCPResourceScheme = "consurv";

        /// <summary>The prefix of the value of every access-token which a user generates (see <see cref="Model.BusinessTypes.UserAccessToken"/>). It lets a client and the authentication recognize such a token.</summary>
        public const string UserAccessTokenPrefix = "consurv";
        /// <summary>The amount of random hex-characters of the value of an access-token which a user generates (256 bit).</summary>
        public const int UserAccessTokenAmountOfRandomCharacters = 64;
        /// <summary>The maximal length of the name of an access-token which a user generates (the length of the column in the database).</summary>
        public const int UserAccessTokenMaximalNameLength = 255;
        public const string BusinessMetricsPrefix = $"{GeneralConstants.CodeUnitName}_Business";
        public const string MetricsNameDefinedCameras = $"{BusinessMetricsPrefix}_DefinedCameras";
        public const string MetricsNameStreamingCameras = $"{BusinessMetricsPrefix}_StreamingCameras";
        public const string MetricsNameMotionEvents = $"{BusinessMetricsPrefix}_MotionEvents_total";
        public const string MetricsNameRecordingsSize = $"{BusinessMetricsPrefix}_RecordingsSize_bytes";
        public const string MetricsLabelCameraId = "camera_id";
        public const string MetricsLabelCameraName = "camera_name";

        /// <summary>Key of the setting which controls whether the profile-pictures of the users are retrieved from Gravatar.</summary>
        internal const string SettingKeyProfilePicturesFromGravatarAreEnabled = "ProfilePicturesFromGravatarAreEnabled";

        /// <summary>The color-scheme of a user who did not choose one. It follows the setting of the operating-system of that user.</summary>
        public const string ThemeSystem = "system";

        /// <summary>The color-scheme which is always light, regardless of the setting of the operating-system.</summary>
        public const string ThemeLight = "light";

        /// <summary>The color-scheme which is always dark, regardless of the setting of the operating-system.</summary>
        public const string ThemeDark = "dark";

        /// <summary>All values which are accepted as color-scheme of a user.</summary>
        public static readonly System.Collections.Generic.ISet<string> Themes = new System.Collections.Generic.HashSet<string>() { ThemeSystem, ThemeLight, ThemeDark };

        /// <summary>Matches a culture-identifier: a language of two or three letters, optionally followed by further parts like a script or a region, for example "en", "de-AT" or "zh-Hans-CN".</summary>
        [GeneratedRegex(@"\A[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8}){0,3}\z")]
        public static partial Regex CultureIdentifierRegex();

        /// <summary>A username has to begin and to end with a printable character, which means neither with a whitespace nor with a control- or format-character. The characters in between are not restricted.</summary>
        [GeneratedRegex(@"\A[^\s\p{Cc}\p{Cf}]([\s\S]*[^\s\p{Cc}\p{Cf}])?\z")]
        public static partial Regex UserNameRegex();
    }
}
