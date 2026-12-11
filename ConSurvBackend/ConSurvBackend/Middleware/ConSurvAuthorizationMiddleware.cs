using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using GRYLibrary.Core.APIServer.Mid.AutS;
using GRYLibrary.Core.APIServer.MidT.Auth;
using GRYLibrary.Core.APIServer.Services.Auth.R;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Exceptions;
using GRYLibrary.Core.Logging.GRYLogger;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

namespace ConSurvBackend.Core.Middleware
{
    /// <summary>
    /// The authorization of ConSurv: it does the same role-based check as <see cref="AutSRMiddleware"/>, but it also supports requests which were
    /// authenticated with an access-token which a user generated (see <see cref="ConSurvAuthenticationMiddleware"/>). For them the user is resolved by the
    /// id which the authentication determined, because <see cref="AutSRMiddleware"/> only knows the access-tokens of a login.
    /// </summary>
    public class ConSurvAuthorizationMiddleware : AutSRMiddleware
    {
        private readonly IRoleBasedAuthorizationService _AuthorizationService;
        private readonly IGRYLog _Log;

        public ConSurvAuthorizationMiddleware(RequestDelegate next, IRoleBasedAuthorizationService authorizationService, IAuthenticationService authenticationService, ICredentialsProvider credentialsProvider, IAutSRConfiguration authorizationConfiguration, IServerLog log) : base(next, authorizationService, authenticationService, credentialsProvider, authorizationConfiguration, log)
        {
            this._AuthorizationService = authorizationService;
            this._Log = log.Logger;
        }

        /// <inheritdoc />
        protected override bool IsAuthorized(HttpContext context)
        {
            if (!context.Items.ContainsKey(ConSurvAuthenticationMiddleware.UserAccessTokenIdInformationName))
            {
                return base.IsAuthorized(context);
            }
            if (!this.TryGetAuthorizeAttribute(context, out AuthorizeAttribute authorizeAttribute))
            {
                throw new InternalAlgorithmException("Error while check authorization information.");
            }
            string userId = (string)context.Items[AuthenticationMiddleware.UserIdInformationName]!;
            Model.BusinessTypes.User user = context.RequestServices.GetRequiredService<IPersistence>().GetUserById(userId);
            ISet<string> rolesOfUser = user.GetAllRoles().Select(role => role.Name).ToHashSet();
            bool result = this._AuthorizationService.IsAuthorized(rolesOfUser, authorizeAttribute.Groups);
            this._Log.Log($"User {user.Id} (authenticated with the access-token with id {context.Items[ConSurvAuthenticationMiddleware.UserAccessTokenIdInformationName]}) is" + (result ? string.Empty : " not") + " authorized. Groups of user: {" + string.Join(", ", rolesOfUser) + "}; Authorized groups: {" + string.Join(", ", authorizeAttribute.Groups) + "}", Microsoft.Extensions.Logging.LogLevel.Trace);
            return result;
        }
    }
}
