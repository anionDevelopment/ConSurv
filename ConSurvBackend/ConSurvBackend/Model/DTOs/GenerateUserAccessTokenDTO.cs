using System;

namespace ConSurvBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the request to generate an access-token.</summary>
    public class GenerateUserAccessTokenDTO
    {
        /// <summary>The optional name of the token.</summary>
        public string? Name { get; set; }

        /// <summary>The optional moment from which on the token is rejected. It must be in the future.</summary>
        public DateTimeOffset? ExpiredMoment { get; set; }

        /// <summary>Initializes a new instance of <see cref="GenerateUserAccessTokenDTO"/>.</summary>
        /// <param name="name">The optional name of the token.</param>
        /// <param name="expiredMoment">The optional moment from which on the token is rejected.</param>
        public GenerateUserAccessTokenDTO(string? name, DateTimeOffset? expiredMoment)
        {
            this.Name = name;
            this.ExpiredMoment = expiredMoment;
        }
    }
}
