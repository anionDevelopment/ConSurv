using ConSurvBackend.Core.Configuration;
using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using User = ConSurvBackend.Core.Model.BusinessTypes.User;
using GRYLibrary.Core.APIServer.ExecutionModes;
using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Services.Res;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.Logging.GRYLogger;
using GRYLibrary.Core.Misc;

namespace ConSurvBackend.Tests.TestUtilities
{
    /// <summary>Builds the business-logic-services of the backend on top of a given persistence, so that the same business-logic can be tested against every persistence.</summary>
    internal static class ServicesForTests
    {
        internal static void CreateServices(IPersistence persistence, ITimeService timeService, bool registrationIsEnabled, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> authenticationService)
        {
            CreateServices(persistence, timeService, registrationIsEnabled, out businessLogicService, out initializationService, out authenticationService, out IRuntimeData _, out string _);
        }

        /// <param name="runtimeData">The runtime-data which the business-logic uses, so that a test can set the state which the camera-management-service would determine.</param>
        /// <param name="dataFolder">The data-folder which the business-logic uses, so that a test can provide files which the application would have written.</param>
        internal static void CreateServices(IPersistence persistence, ITimeService timeService, bool registrationIsEnabled, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService, out IAuthenticationService<User> authenticationService, out IRuntimeData runtimeData, out string dataFolder)
        {
            IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> persistedAPIServerConfiguration = new PersistedAPIServerConfiguration<CodeUnitSpecificConfiguration>
            {
                ApplicationSpecificConfiguration = new CodeUnitSpecificConfiguration
                {
                    RegistrationIsEnabled = registrationIsEnabled
                }
            };
            ApplicationConstants<CodeUnitSpecificConstants> constants = new ApplicationConstants<CodeUnitSpecificConstants>(GeneralConstants.CodeUnitName, GeneralConstants.CodeUnitVersion, Version3.Parse(GeneralConstants.CodeUnitVersion), TestRun.Instance, ConSurvBackend.Core.Misc.Utilities.GetEnvironmentTargetType(), new CodeUnitSpecificConstants());
            constants.BaseFolder = APIServer<CodeUnitSpecificConstants, PersistedAPIServerConfiguration<CodeUnitSpecificConfiguration>, CommandlineParameter>.GetDefaultBaseFolder(constants, true);
            dataFolder = constants.GetDataFolder();
            IServerLog logger = new ServerLog(new GRYLogConfiguration(true), constants.GetLogFolder());
            IAuditLog auditLog = new AuditLog(new GRYLogConfiguration(true), constants.GetLogFolder());
            authenticationService = new PersistentAuthenticationService(timeService, persistence, logger);
            IGeneralResourceLoader generalResourceLoader = new ConSurvBackend.Core.Services.GeneralResourceLoader();
            IRandomnessProvider randomnessProvider = new RandomnessProvider(new System.Random());
            runtimeData = new RuntimeData(generalResourceLoader, timeService);
            businessLogicService = new BusinessLogicService(persistence, logger, timeService, authenticationService, randomnessProvider, auditLog, persistedAPIServerConfiguration, runtimeData, constants);
            IExampleDataCreator exampleDataCreator = new ExampleDataCreator(persistence, authenticationService, timeService, logger, constants, businessLogicService, persistedAPIServerConfiguration);
            initializationService = new InitializationService(authenticationService, logger, businessLogicService, constants, exampleDataCreator, persistence);
        }
    }
}
