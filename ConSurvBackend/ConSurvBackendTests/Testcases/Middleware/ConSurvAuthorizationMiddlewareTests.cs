using ConSurvBackend.Core.Controller;
using ConSurvBackend.Core.Middleware;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Reflection;

namespace ConSurvBackend.Tests.Testcases.Middleware
{
    [TestClass]
    public class ConSurvAuthorizationMiddlewareTests
    {
        private static HttpContext GetContextForAction(Type controllerType, string actionName, AccessTokenPermissions? permissionsOfUserAccessToken)
        {
            DefaultHttpContext context = new DefaultHttpContext();
            ControllerActionDescriptor action = new ControllerActionDescriptor() { ControllerTypeInfo = controllerType.GetTypeInfo(), MethodInfo = controllerType.GetMethod(actionName)! };
            context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(action), "test-endpoint"));
            if (permissionsOfUserAccessToken != null)
            {
                context.Items[ConSurvAuthenticationMiddleware.UserAccessTokenPermissionsInformationName] = permissionsOfUserAccessToken;
            }
            return context;
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(typeof(CameraController), nameof(CameraController.Cameras), false, false, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.GetMotionDetections), false, false, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.GetMotionDetectionIsEnabled), false, false, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.SetMotionDetectionIsEnabled), false, true, false)]
        [DataRow(typeof(CameraController), nameof(CameraController.GetPreview), false, false, false)]
        [DataRow(typeof(CameraController), nameof(CameraController.GetPreview), true, false, false)]
        [DataRow(typeof(CameraController), nameof(CameraController.GetPreview), false, true, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.DownloadVideo), false, true, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.CreateCamera), false, true, false)]
        [DataRow(typeof(CameraController), nameof(CameraController.CreateCamera), true, false, true)]
        [DataRow(typeof(CameraController), nameof(CameraController.RunONVIFCommand), false, true, false)]
        [DataRow(typeof(CameraController), nameof(CameraController.RemoveVideo), true, false, true)]
        [DataRow(typeof(StreamingController), nameof(StreamingController.Stream), true, false, false)]
        [DataRow(typeof(StreamingController), nameof(StreamingController.Stream), false, true, true)]
        [DataRow(typeof(InsightsController), nameof(InsightsController.GetRunningProcesses), true, false, false)]
        [DataRow(typeof(ProfilePictureController), nameof(ProfilePictureController.GetProfilePicture), false, false, true)]
        public void UserAccessTokenIsOnlyPermittedWithinItsPermissions(Type controllerType, string actionName, bool isAllowedToModify, bool isAllowedToRetrieveSensitiveData, bool expectedResult)
        {
            // arrange
            HttpContext context = GetContextForAction(controllerType, actionName, new AccessTokenPermissions(isAllowedToModify, isAllowedToRetrieveSensitiveData));

            // act
            bool actualResult = ConSurvAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(context);

            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }

        /// <remarks>
        /// The permissions only restrict the access-tokens which users generate. The access-token of a login is not affected.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void RequestWithoutUserAccessTokenIsNotRestricted()
        {
            Assert.IsTrue(ConSurvAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(GetContextForAction(typeof(CameraController), nameof(CameraController.CreateCamera), null)));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UserAccessTokenIsNotPermittedForAnUnknownAction()
        {
            // arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Items[ConSurvAuthenticationMiddleware.UserAccessTokenPermissionsInformationName] = new AccessTokenPermissions(true, true);

            // act & assert
            Assert.IsFalse(ConSurvAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(context));
        }

        /// <remarks>
        /// An action which is not marked as read-only requires the permission to modify. This testcase ensures that the marking follows the http-method,
        /// so that a new action can neither be forgotten (a reading action which requires the permission to modify) nor be marked wrongly.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ExactlyTheActionsWhichAreCalledWithGetAreMarkedAsReadOnly()
        {
            foreach (Type controllerType in new[] { typeof(CameraController), typeof(StreamingController), typeof(InsightsController), typeof(ProfilePictureController) })
            {
                foreach (MethodInfo action in controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(method => method.GetCustomAttribute<RouteAttribute>() != null))
                {
                    bool isCalledWithGet = !action.GetCustomAttributes<HttpMethodAttribute>().Any(attribute => attribute is not HttpGetAttribute);
                    Assert.AreEqual(isCalledWithGet, !AccessTokenPermissionCheck.ModifiesData(action), $"{controllerType.Name}.{action.Name}");
                }
            }
        }
    }
}
