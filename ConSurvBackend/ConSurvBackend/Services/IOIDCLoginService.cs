using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using ConSurvBackend.Core.Model.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConSurvBackend.Core.Services
{
    /// <summary>Application-level service that orchestrates OIDC login and ConSurv user provisioning.</summary>
    public interface IOIDCLoginService
    {
        /// <summary>Returns the publicly visible list of configured OIDC providers.</summary>
        IReadOnlyList<OIDCProviderDTO> GetProviders();

        /// <summary>
        /// Initiates an OIDC login for the given provider.
        /// Returns the authorization URL to redirect the user to, plus the state value for CSRF protection.
        /// </summary>
        Task<OIDCInitiationDTO> InitiateLoginAsync(string providerId);

        /// <summary>
        /// Exchanges the OIDC authorization code for a ConSurv access token.
        /// Creates a new ConSurv user on first login if none exists for this external account.
        /// </summary>
        Task<AccessToken> ExchangeCodeAsync(string providerId, string code, string state);
    }
}
