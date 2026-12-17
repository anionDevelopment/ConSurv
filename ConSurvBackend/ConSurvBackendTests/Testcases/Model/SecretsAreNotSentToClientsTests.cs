using ConSurvBackend.Core.Model.DTOs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace ConSurvBackend.Tests.Testcases.Model
{
    /// <summary>
    /// Guards the rule of the specification "security-architecture": the stream-URL, the ONVIF-address, the ONVIF-password,
    /// the certificate and the command-line arguments of the media-processes (they contain the stream-URLs) of a camera are
    /// never sent to a client.
    /// </summary>
    [TestClass]
    public class SecretsAreNotSentToClientsTests
    {
        private static readonly string[] _NamesOfSecretProperties = new string[] { "StreamURL", "ONVIFUrl", "ONVIFPassword", "Certificate", "Argument" };

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void NoDTOWhichIsSentToAClientHasAPropertyForASecret()
        {
            // arrange
            // The DTOs whose name starts with "Update" or "Generate" are only received by the server, so they may carry secrets.
            Type[] sentDTOs = typeof(CameraDTO).Assembly.GetTypes()
                .Where(type => type.Namespace == typeof(CameraDTO).Namespace && type.Name.EndsWith("DTO", StringComparison.Ordinal))
                .Where(type => !type.Name.StartsWith("Update", StringComparison.Ordinal) && !type.Name.StartsWith("Generate", StringComparison.Ordinal))
                .ToArray();

            // act
            string[] violations = sentDTOs
                .SelectMany(type => type.GetProperties().Select(property => $"{type.Name}.{property.Name}"))
                .Where(name => _NamesOfSecretProperties.Contains(name.Substring(name.IndexOf('.') + 1)))
                .ToArray();

            // assert
            Assert.IsTrue(sentDTOs.Length > 0);
            Assert.AreEqual(0, violations.Length, "These DTOs can carry a secret to a client: " + string.Join(", ", violations));
        }
    }
}
