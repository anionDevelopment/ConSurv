namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>
    /// Data transfer object that exposes basic identity and role information about
    /// a logged-in user to the client.
    /// </summary>
    public class UserInformationDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>The given name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? GivenName { get; set; }
        /// <summary>The family name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? FamilyName { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsModerator { get; set; }

        /// <summary>
        /// Initializes a new <see cref="UserInformationDTO"/>.
        /// </summary>
        /// <param name="id">The unique identifier of the user.</param>
        /// <param name="name">The user-name of the user.</param>
        /// <param name="givenName">The given name of the person the user belongs to, if known.</param>
        /// <param name="familyName">The family name of the person the user belongs to, if known.</param>
        /// <param name="isAdmin">Whether the user holds administrator privileges.</param>
        /// <param name="isModerator">Whether the user holds moderator privileges.</param>
        public UserInformationDTO(string id, string name, string? givenName, string? familyName, bool isAdmin, bool isModerator)
        {
            this.Id = id;
            this.Name = name;
            this.GivenName = givenName;
            this.FamilyName = familyName;
            this.IsAdmin = isAdmin;
            this.IsModerator = isModerator;
        }
    }
}
