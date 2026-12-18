using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Middleware;
using ConSurvBackend.Core.Misc;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using GRYLibrary.Core.APIServer.MidT.Auth;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Logging.GeneralPurposeLogger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using IAuthenticationService = GRYLibrary.Core.APIServer.Services.Interfaces.IAuthenticationService;

namespace ConSurvBackend.Core.Controller
{
    /// <remarks>
    /// The actions of this controller concern the account of the user, so they can not be used with an access-token which a user generated
    /// (see <see cref="NotAccessibleWithUserAccessTokenAttribute"/>), but only with the access-token of a login.
    /// </remarks>
    [ApiController]
    [Route(UserController.ControllerRoute)]
    [NotAccessibleWithUserAccessToken]
    public class UserController : ControllerBase
    {
        public const string ControllerRoute = $"{ServerConfiguration.APIRoutePrefix}/v{GeneralConstants.CodeUnitMajorVersion}/{nameof(UserController)}";
        private readonly IGeneralLogger _Logger;
        private readonly IPersistence _Persistence;
        private readonly IAuthenticationService _AuthenticationService;
        private readonly ITimeService _TimeService;
        private readonly IBusinessLogicService _BusinessLogicService;
        public UserController(IServerLog logger, IPersistence persistence, IAuthenticationService authenticationService, ITimeService timeService, IBusinessLogicService businessLogicService)
        {
            this._Logger = logger.Logger;
            this._Persistence = persistence;
            this._AuthenticationService = authenticationService;
            this._TimeService = timeService;
            this._BusinessLogicService = businessLogicService;
        }

        /// <summary>
        /// Returns the color-scheme which the currently authenticated user chose.
        /// </summary>
        /// <returns>200 OK with an <see cref="OptionalStringValueDTO"/> containing "system", "light" or "dark", or no value if the user did not choose a color-scheme; which color-scheme applies then is decided by the client.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OptionalStringValueDTO))]
        [Route(nameof(GetTheme))]
        public IActionResult GetTheme()
        {
            return this.Ok(new OptionalStringValueDTO() { Value = this._BusinessLogicService.GetThemeOfUser(this.GetUser().Id) });
        }

        /// <summary>
        /// Sets the color-scheme of the currently authenticated user, so that the choice is available again on another device and after a new login.
        /// </summary>
        /// <param name="theme">The color-scheme to store: "system", "light" or "dark". Without a value the color-scheme of the user is removed, so that the user has not chosen one anymore.</param>
        /// <returns>200 OK if the color-scheme was stored or removed.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetTheme))]
        public IActionResult SetTheme([FromBody] OptionalStringValueDTO theme)
        {
            this._BusinessLogicService.SetThemeOfUser(this.GetUser().Id, theme.Value);
            return this.Ok();
        }

        /// <summary>
        /// Returns the preferences which the currently authenticated user chose for themselves.
        /// </summary>
        /// <returns>200 OK with a <see cref="UserPreferencesDTO"/>. A preference which the user did not choose is <see langword="null"/>; which value applies then is decided by the client.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserPreferencesDTO))]
        [Route(nameof(GetUserPreferences))]
        public IActionResult GetUserPreferences()
        {
            string userId = this.GetUser().Id;
            return this.Ok(new UserPreferencesDTO(this._BusinessLogicService.GetTimeFormatOfUser(userId)?.ToString(), this._BusinessLogicService.GetCultureOfUser(userId)));
        }

        /// <summary>
        /// Sets the preferences of the currently authenticated user.
        /// </summary>
        /// <param name="preferences">The preferences to store. The time-format is "Iso8601", "American" or "European". The culture is a culture-identifier like "en" or "de-AT". A preference which is <see langword="null"/> is removed, so that the user has not chosen a value for it anymore.</param>
        /// <returns>200 OK if the preferences were stored.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetUserPreferences))]
        public IActionResult SetUserPreferences([FromBody] UserPreferencesDTO preferences)
        {
            string userId = this.GetUser().Id;
            this._BusinessLogicService.SetPreferencesOfUser(userId, preferences.TimeFormat, preferences.Culture);
            return this.Ok();
        }

        /// <summary>
        /// Authenticates a user with the supplied credentials and returns a new access token on success.
        /// </summary>
        /// <param name="user">The username, provided via the <c>x-user</c> HTTP header.</param>
        /// <param name="password">The plain-text password, provided via the <c>x-password</c> HTTP header.</param>
        /// <returns>
        /// 200 OK with an <see cref="AccessToken"/> on successful authentication;
        /// 400 Bad Request if the username or password header is missing;
        /// 500 Internal Server Error on an unexpected authentication failure.
        /// </returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AccessToken))]
        [Route(nameof(Login))]
        [PreventRequestBodyLog]
        [PreventResponseBodyLog]
        public IActionResult Login([FromHeader(Name = "x-user")] string? user, [FromHeader(Name = "x-password")] string? password)
        {
            try
            {
                if (user == null)
                {
                    return this.BadRequest("user not given");
                }
                if (password == null)
                {
                    return this.BadRequest("password not given");
                }
                return this.Ok(this._AuthenticationService.Login(user, password, (IPAddress?)this.HttpContext.Items["ClientIPAddress"]));
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                return this.StatusCode(500);
            }
        }

        /// <summary>
        /// Creates a new user account with the given credentials and assigns the admin role to it.
        /// Requires the caller to hold the admin role.
        /// </summary>
        /// <param name="user">The desired username, provided via request header.</param>
        /// <param name="password">The plain-text password that will be hashed before storage, provided via request header.</param>
        /// <returns>200 OK when the user has been created and the admin role assigned successfully.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [Route(nameof(CreateUser))]
        public IActionResult CreateUser([FromHeader] string user, [FromHeader] string password)
        {
            Model.BusinessTypes.User typedUser = Model.BusinessTypes.User.Create(user, this._AuthenticationService.Hash(password), this._TimeService);
            this._AuthenticationService.AddUser(typedUser);
            this._AuthenticationService.EnsureUserHasRole(typedUser.Id, this._AuthenticationService.GetRoleByName(CodeUnitSpecificConstants.RolenameAdmins).Id);
            return this.Ok();
        }

        /// <summary>
        /// Invalidates the access token of the currently authenticated user, effectively logging them out.
        /// </summary>
        /// <returns>
        /// 200 OK when the token has been revoked;
        /// 401 Unauthorized if no valid access token is present in the current request context.
        /// </returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [Route(nameof(Logout))]
        public IActionResult Logout()
        {
            if ((!this.HttpContext.Items.ContainsKey(AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName)) ||
                (this.HttpContext.Items[AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName] == null))
            {
                return this.StatusCode(StatusCodes.Status401Unauthorized);
            }
            string currentlyUsedAccessToken = (string)this.HttpContext.Items[AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName]!;
            this._AuthenticationService.Logout(currentlyUsedAccessToken);
            return this.Ok();
        }

        /// <summary>
        /// Checks whether the supplied access token is still valid (not expired and not revoked).
        /// </summary>
        /// <param name="accessToken">The access token to validate, provided via request header.</param>
        /// <returns>200 OK with <c>true</c> if the token is valid, or <c>false</c> otherwise.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [Route(nameof(TokenIsValid))]
        public IActionResult TokenIsValid([FromHeader] string accessToken)
        {
            bool result = this._AuthenticationService.AccessTokenIsValid(accessToken);
            // The access-token must not be written to the log, because read-access to the log would otherwise yield usable sessions.
            this._Logger.Log($"Checked if an access-token is valid. Result: {result}");
            return this.Ok(result);
        }

        /// <summary>
        /// Returns the list of role names assigned to the currently authenticated user.
        /// </summary>
        /// <returns>200 OK with an array of role name strings.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string[]))]
        [Route(nameof(GetRoles))]
        public IActionResult GetRoles()
        {
            return this.Ok(this.GetUser().Roles);
        }

        /// <summary>
        /// Returns profile information (e.g., username, roles) for the currently authenticated user.
        /// </summary>
        /// <returns>200 OK with a <see cref="UserInformationDTO"/> for the current user.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserInformationDTO))]
        [Route(nameof(GetUserInformation))]
        public IActionResult GetUserInformation()
        {
            return this.Ok(Utilities.GetUserInformation(this._BusinessLogicService.GetUser(this.GetUser().Id)));
        }

        /// <summary>
        /// Generates a new access-token for the currently authenticated user. A client can send its value instead of the access-token of a login and can then do
        /// everything the user can do, except the actions of this controller.
        /// </summary>
        /// <param name="request">The optional name and the optional expiration-moment of the token.</param>
        /// <returns>200 OK with the token and its value. The value is not stored, so this is the only time it is available.</returns>
        [Authenticate]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GeneratedUserAccessTokenDTO))]
        [Route(nameof(GenerateAccessToken))]
        [PreventResponseBodyLog]
        public IActionResult GenerateAccessToken([FromBody] GenerateUserAccessTokenDTO request)
        {
            Model.BusinessTypes.GeneratedUserAccessToken generated = this._BusinessLogicService.GenerateUserAccessToken(this.GetUser().Id, request.Name, request.ExpiredMoment, new AccessTokenPermissions(request.IsAllowedToModify, request.IsAllowedToRetrieveSensitiveData));
            return this.Ok(new GeneratedUserAccessTokenDTO(UserAccessTokenDTO.From(generated.Token), generated.Value));
        }

        /// <summary>
        /// Returns the access-tokens which the currently authenticated user generated, including the expired ones. The values of the tokens are not returned.
        /// </summary>
        /// <returns>200 OK with the tokens, ordered by their id.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserAccessTokenDTO[]))]
        [Route(nameof(GetAccessTokens))]
        public IActionResult GetAccessTokens()
        {
            IList<Model.BusinessTypes.UserAccessToken> tokens = this._BusinessLogicService.GetUserAccessTokensOfUser(this.GetUser().Id);
            return this.Ok(tokens.Select(UserAccessTokenDTO.From).ToArray());
        }

        /// <summary>
        /// Deletes an access-token of the currently authenticated user. A client which uses it is rejected from then on.
        /// </summary>
        /// <param name="accessTokenId">The id of the token.</param>
        /// <returns>200 OK if the token was deleted; 404 Not Found if the user has no token with this id.</returns>
        [Authenticate]
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(void))]
        [Route(nameof(DeleteAccessToken) + "/{accessTokenId}")]
        public IActionResult DeleteAccessToken([FromRoute] string accessTokenId)
        {
            try
            {
                this._BusinessLogicService.DeleteUserAccessToken(this.GetUser().Id, accessTokenId);
                return this.Ok();
            }
            catch (KeyNotFoundException)
            {
                return this.NotFound();
            }
        }

        //TODO there must be functions for an admin to grant the read-right (=>role: user) or the update-right (=>role: moderator) to certain cameras only.

        private User GetUser()
        {
            return Tools.GetUser(this.User, this._AuthenticationService);
        }
    }
}
