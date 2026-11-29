using ConSurvBackend.Core.Controller;
using ConSurvBackend.Tests.TestUtilities;
using GRYLibrary.Core.Misc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http;

namespace ConSurvBackend.Tests.Testcases.Controller
{
    [TestClass]
    public class OIDCControllerTests
    {
        /// <summary>
        /// Ensures that the <see cref="OIDCController"/> can be created by the dependency-injection-container of the real server (all its constructor-dependencies are registered) and returns the configured providers.
        /// </summary>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void GetOIDCProvidersIsWorking()
        {
            lock (ConSurvBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using (IntegrationTestFramework testFramework = new IntegrationTestFramework(new IntegrationTestConfiguration(), true))
                {
                    string getOIDCProvidersUrl = $"{testFramework.GetServerURL()}{OIDCController.ControllerRoute}/{nameof(OIDCController.GetOIDCProviders)}";
                    using (HttpClient client = testFramework.GetClient())
                    {
                        // act
                        HttpResponseMessage response = client.GetAsync(getOIDCProvidersUrl).WaitAndGetResult();

                        // assert
                        string contentString = response.Content.ReadAsStringAsync().WaitAndGetResult();
                        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"Got response-code \"{response.StatusCode}\". Response-body: \"{contentString}\"");
                    }
                }
            }
        }
    }
}
