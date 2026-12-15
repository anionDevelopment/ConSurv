using ConSurvBackend.Core.Constants;
using ConSurvBackend.Core.Model.DTOs;
using ConSurvBackend.Core.Services;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ConSurvBackend.Core.Controller
{
    [ApiController]
    [Route(InsightsController.ControllerRoute)]
    public class InsightsController : ControllerBase
    {
        public const string ControllerRoute = $"{ServerConfiguration.APIRoutePrefix}/v{GeneralConstants.CodeUnitMajorVersion}/{nameof(InsightsController)}";
        private readonly IProcessManager _ProcessManager;
        private readonly IApplicationConstants _ApplicationConstants;

        public InsightsController(IProcessManager processManager, IApplicationConstants applicationConstants)
        {
            this._ProcessManager = processManager;
            this._ApplicationConstants = applicationConstants;
        }

        /// <summary>
        /// Returns information about all OS-level processes currently managed and monitored by the application.
        /// </summary>
        /// <returns>200 OK with a list of process DTOs describing each running process.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameModerators)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CameraDTO))]
        [Route($"{nameof(GetRunningProcesses)}")]
        [ReadOnlyOperation]
        [RetrievesSensitiveData]
        public IActionResult GetRunningProcesses()
        {
            return new JsonResult(this._ProcessManager.GetRunningProcesses().Select(p => p.ToDTO()));
        }
    }
}
