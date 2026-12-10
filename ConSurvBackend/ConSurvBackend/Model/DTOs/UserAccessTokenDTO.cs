using ConSurvBackend.Core.Model.BusinessTypes;
using System;

namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for an access-token which a user generated. It never contains the value of the token.</summary>
    public class UserAccessTokenDTO
    {
        /// <summary>The id of the token.</summary>
        public string Id { get; set; }

        /// <summary>The name of the token, or <see langword="null"/> if it has no name.</summary>
        public string? Name { get; set; }

        /// <summary>The moment from which on the token is rejected, or <see langword="null"/> if it never expires.</summary>
        public DateTimeOffset? ExpiredMoment { get; set; }

        /// <summary>Initializes a new instance of <see cref="UserAccessTokenDTO"/>.</summary>
        /// <param name="id">The id of the token.</param>
        /// <param name="name">The name of the token, or <see langword="null"/>.</param>
        /// <param name="expiredMoment">The moment from which on the token is rejected, or <see langword="null"/>.</param>
        public UserAccessTokenDTO(string id, string? name, DateTimeOffset? expiredMoment)
        {
            this.Id = id;
            this.Name = name;
            this.ExpiredMoment = expiredMoment;
        }

        /// <summary>Creates the DTO of a token.</summary>
        /// <param name="token">The token.</param>
        /// <returns>The DTO, which contains everything of the token except the hash of its value and its user.</returns>
        internal static UserAccessTokenDTO From(UserAccessToken token)
        {
            return new UserAccessTokenDTO(token.Id, token.Name, token.ExpiredMoment);
        }
    }
}
