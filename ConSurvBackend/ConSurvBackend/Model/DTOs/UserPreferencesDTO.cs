namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the preferences which a user chose for themselves.</summary>
    public class UserPreferencesDTO
    {
        /// <summary>The format in which timestamps are shown: "Iso8601", "American" or "European".</summary>
        public string TimeFormat { get; set; }

        /// <summary>Initializes a new instance of <see cref="UserPreferencesDTO"/>.</summary>
        /// <param name="timeFormat">The format in which timestamps are shown: "Iso8601", "American" or "European".</param>
        public UserPreferencesDTO(string timeFormat)
        {
            this.TimeFormat = timeFormat;
        }
    }
}
