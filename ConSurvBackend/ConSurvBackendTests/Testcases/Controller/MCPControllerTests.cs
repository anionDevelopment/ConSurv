using ConSurvBackend.Core.Controller;
using ConSurvBackend.Core.Model.BusinessTypes;
using ConSurvBackend.Tests.TestUtilities;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Misc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;

namespace ConSurvBackend.Tests.Testcases.Controller
{
    [TestClass]
    public class MCPControllerTests
    {
        private static IntegrationTestFramework StartServer()
        {
            //the testcases need users, and the business-logic which creates them is only available together with the background-processes.
            return new IntegrationTestFramework(new IntegrationTestConfiguration() { RunBackgroundProcesses = true }, true);
        }

        private static HttpResponseMessage Send(IntegrationTestFramework testFramework, HttpClient client, string message)
        {
            using StringContent content = new StringContent(message, new UTF8Encoding(false), "application/json");
            return client.PostAsync($"{testFramework.GetServerURL()}{MCPController.ControllerRoute}", content).WaitAndGetResult();
        }

        private static JsonObject SendRequest(IntegrationTestFramework testFramework, HttpClient client, string method, JsonObject parameters)
        {
            JsonObject request = new JsonObject() { ["jsonrpc"] = "2.0", ["id"] = 1, ["method"] = method, ["params"] = parameters };
            using HttpResponseMessage response = Send(testFramework, client, request.ToJsonString());
            string body = response.Content.ReadAsStringAsync().WaitAndGetResult();
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, body);
            JsonObject result = (JsonObject)JsonNode.Parse(body)!;
            Assert.AreEqual("2.0", (string)result["jsonrpc"]!);
            Assert.AreEqual(1, (int)result["id"]!);
            return result;
        }

        private static JsonObject CallTool(IntegrationTestFramework testFramework, HttpClient client, string name, JsonObject arguments)
        {
            JsonObject response = SendRequest(testFramework, client, "tools/call", new JsonObject() { ["name"] = name, ["arguments"] = arguments });
            Assert.IsNotNull(response["result"], response.ToJsonString());
            return (JsonObject)response["result"]!;
        }

        private static string GetText(JsonObject toolResult)
        {
            return (string)toolResult["content"]![0]!["text"]!;
        }

        /// <summary>Creates a user who has the role of all users. A user who registers with a password does not get that role, so the user is created like one who logs in through an external login-provider.</summary>
        private static User CreateUser(IntegrationTestFramework testFramework)
        {
            return testFramework._BusinessLogicService!.RegisterExternalUser(Guid.NewGuid().ToString(), "test-provider", Guid.NewGuid().ToString(), null);
        }

        private static HttpClient GetClientWithUserAccessToken(IntegrationTestFramework testFramework, User user, bool isAllowedToModify, bool isAllowedToRetrieveSensitiveData)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Accesstoken", testFramework._BusinessLogicService!.GenerateUserAccessToken(user.Id, "test", null, new AccessTokenPermissions(isAllowedToModify, isAllowedToRetrieveSensitiveData)).Value);
            return client;
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void ServerSpeaksTheProtocol()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                using HttpClient anonymousClient = testFramework.GetClient();
                using HttpClient client = GetClientWithUserAccessToken(testFramework, CreateUser(testFramework), true, true);

                // act & assert: a request without access-token is refused before any message is handled
                using (HttpResponseMessage response = Send(testFramework, anonymousClient, """{"jsonrpc":"2.0","id":1,"method":"tools/list"}"""))
                {
                    Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
                }

                // act & assert: initialize
                JsonObject initializeResult = (JsonObject)SendRequest(testFramework, client, "initialize", new JsonObject() { ["protocolVersion"] = "2025-06-18", ["capabilities"] = new JsonObject(), ["clientInfo"] = new JsonObject() { ["name"] = "test", ["version"] = "1" } })["result"]!;
                Assert.AreEqual("2025-06-18", (string)initializeResult["protocolVersion"]!);
                Assert.AreEqual("ConSurvBackend", (string)initializeResult["serverInfo"]!["name"]!);
                Assert.IsNotNull(initializeResult["capabilities"]!["tools"]);
                JsonObject initializeResultForUnknownVersion = (JsonObject)SendRequest(testFramework, client, "initialize", new JsonObject() { ["protocolVersion"] = "1999-01-01" })["result"]!;
                Assert.AreEqual("2025-11-25", (string)initializeResultForUnknownVersion["protocolVersion"]!);

                // act & assert: a notification expects no response
                using (HttpResponseMessage response = Send(testFramework, client, """{"jsonrpc":"2.0","method":"notifications/initialized"}"""))
                {
                    Assert.AreEqual(HttpStatusCode.Accepted, response.StatusCode);
                    Assert.AreEqual(string.Empty, response.Content.ReadAsStringAsync().WaitAndGetResult());
                }

                // act & assert: ping
                Assert.AreEqual(0, ((JsonObject)SendRequest(testFramework, client, "ping", new JsonObject())["result"]!).Count);

                // act & assert: errors of the protocol
                Assert.AreEqual(-32601, (int)SendRequest(testFramework, client, "resources/list", new JsonObject())["error"]!["code"]!);
                Assert.AreEqual(-32602, (int)SendRequest(testFramework, client, "tools/call", new JsonObject() { ["name"] = "DoesNotExist" })["error"]!["code"]!);
                using (HttpResponseMessage response = Send(testFramework, client, "{not json"))
                {
                    Assert.AreEqual(-32700, (int)JsonNode.Parse(response.Content.ReadAsStringAsync().WaitAndGetResult())!["error"]!["code"]!);
                }
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void EveryActionWhichIsUsableWithAUserAccessTokenIsOfferedAsTool()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                using HttpClient client = GetClientWithUserAccessToken(testFramework, CreateUser(testFramework), true, true);

                // act
                JsonArray tools = (JsonArray)SendRequest(testFramework, client, "tools/list", new JsonObject())["result"]!["tools"]!;

                // assert
                string[] names = tools.Select(tool => (string)tool!["name"]!).ToArray();
                CollectionAssert.AllItemsAreUnique(names);
                string[] expectedNames = new Type[] { typeof(CameraController), typeof(InsightsController), typeof(ProfilePictureController), typeof(StreamingController) }
                    .SelectMany(controller => controller.GetMethods().Where(method => method.GetCustomAttributes(typeof(AuthenticateAttribute), false).Any()).Select(method => $"{controller.Name[..^"Controller".Length]}_{method.Name}"))
                    .ToArray();
                Assert.IsTrue(expectedNames.Length > 0);
                foreach (string expectedName in expectedNames)
                {
                    CollectionAssert.Contains(names, expectedName, $"{expectedName} is missing in: {string.Join(", ", names)}");
                }
                //the actions which must stay with the person themselves and the MCP-endpoint itself are no tools.
                Assert.IsFalse(names.Any(name => name.StartsWith("User_") || name.StartsWith("OIDC_") || name.StartsWith("MCP_")), string.Join(", ", names));

                JsonObject listVideos = (JsonObject)tools.Single(tool => (string)tool!["name"]! == "Camera_ListVideos")!;
                Assert.IsTrue((bool)listVideos["annotations"]!["readOnlyHint"]!);
                StringAssert.Contains((string)listVideos["description"]!, "GET /API/v");
                StringAssert.Contains((string)listVideos["description"]!, "This tool returns sensitive data.");

                JsonObject runONVIFCommand = (JsonObject)tools.Single(tool => (string)tool!["name"]! == "Camera_RunONVIFCommand")!;
                Assert.IsFalse((bool)runONVIFCommand["annotations"]!["readOnlyHint"]!);
                Assert.IsNotNull(runONVIFCommand["inputSchema"]!["properties"]!["onvifCommandDTO"]);
                //a parameter of the path is always required, because the address of the action can not be built without it.
                CollectionAssert.Contains(((JsonArray)runONVIFCommand["inputSchema"]!["required"]!).Select(name => (string)name!).ToArray(), "cameraId");
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void ToolCallIsHandedToTheAction()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                using HttpClient client = GetClientWithUserAccessToken(testFramework, CreateUser(testFramework), true, true);

                // act
                JsonObject camerasResult = CallTool(testFramework, client, "Camera_Cameras", new JsonObject());
                JsonObject resultWithoutRequiredArgument = CallTool(testFramework, client, "Camera_Camera", new JsonObject());
                JsonObject resultWithUnknownArgument = CallTool(testFramework, client, "Camera_Cameras", new JsonObject() { ["unknown"] = 1 });
                JsonObject resultOfActionWhichRequiresAnotherRole = CallTool(testFramework, client, "Camera_CreateCamera", new JsonObject());

                // assert
                Assert.IsFalse((bool)camerasResult["isError"]!, camerasResult.ToJsonString());
                //the tool returns what the REST-endpoint returns.
                string restResult = client.GetAsync($"{testFramework.GetServerURL()}{CameraController.ControllerRoute}/{nameof(CameraController.Cameras)}").WaitAndGetResult().Content.ReadAsStringAsync().WaitAndGetResult();
                Assert.AreEqual(restResult, GetText(camerasResult));
                Assert.IsTrue((bool)resultWithoutRequiredArgument["isError"]!);
                Assert.IsTrue((bool)resultWithUnknownArgument["isError"]!);
                //the role which the action requires is checked for the action, although the user is permitted to use the MCP-endpoint.
                Assert.IsTrue((bool)resultOfActionWhichRequiresAnotherRole["isError"]!);
                StringAssert.Contains(GetText(resultOfActionWhichRequiresAnotherRole), "403");
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void PermissionsOfTheUserAccessTokenAreCheckedForTheCalledAction()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                User user = CreateUser(testFramework);
                using HttpClient clientWithoutPermissions = GetClientWithUserAccessToken(testFramework, user, false, false);
                using HttpClient clientWhichMayRetrieveSensitiveData = GetClientWithUserAccessToken(testFramework, user, false, true);
                JsonObject onvifCommandArguments = new JsonObject() { ["cameraId"] = "DoesNotExist", ["onvifCommandDTO"] = new JsonObject() { ["commandType"] = "Zoom", ["direction"] = "ZoomIn" } };

                // act
                JsonObject camerasResult = CallTool(testFramework, clientWithoutPermissions, "Camera_Cameras", new JsonObject());
                JsonObject listVideosResultWithoutPermission = CallTool(testFramework, clientWithoutPermissions, "Camera_ListVideos", new JsonObject());
                JsonObject listVideosResultWithPermission = CallTool(testFramework, clientWhichMayRetrieveSensitiveData, "Camera_ListVideos", new JsonObject());
                JsonObject modifyingResultWithoutPermission = CallTool(testFramework, clientWhichMayRetrieveSensitiveData, "Camera_RunONVIFCommand", onvifCommandArguments);

                // assert
                Assert.IsFalse((bool)camerasResult["isError"]!, camerasResult.ToJsonString());
                Assert.IsTrue((bool)listVideosResultWithoutPermission["isError"]!);
                StringAssert.Contains(GetText(listVideosResultWithoutPermission), "403");
                Assert.IsFalse((bool)listVideosResultWithPermission["isError"]!, listVideosResultWithPermission.ToJsonString());
                Assert.IsTrue((bool)modifyingResultWithoutPermission["isError"]!);
                StringAssert.Contains(GetText(modifyingResultWithoutPermission), "403");
            }
        }
    }
}
