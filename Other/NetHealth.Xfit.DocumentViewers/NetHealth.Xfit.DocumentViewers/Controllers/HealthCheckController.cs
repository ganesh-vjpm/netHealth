using Microsoft.AspNetCore.Mvc;
using NetHealth.Caching.Proxies.Contracts;
using NetHealth.Services.Common.HealthCheck;
using NetHealth.Services.Common.HealthCheck.Interfaces;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase, IHealthCheck
    {
        private readonly ILogService log;
        private readonly IHealthCheckRepository _healthcheck;
        public HealthCheckController(ILogService logger, IHealthCheckRepository healthRepo)
        { 
            log = logger;
            _healthcheck = healthRepo;
        }

        /// <summary>
        /// Gets Health Check Result
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetHealthCheckResult")]
        public async Task<IHealthCheckResult> GetHealthCheckResult()
        {
          var subComponents = new List<IHealthCheck>() {  _healthcheck };
                       
            var results = await Helper.GetSubcomponentHealthCheckResult(subComponents);
            var passed = true;

            return new HealthCheckResult("NetHealth.Xfit.DocumentViewers HealthCheck", passed, passed ? "Passed" : "Failed", results);
        }

        /// <summary>
        /// Ping Test
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Ping")]
        public async Task<IActionResult> Ping()
        {
              return Ok($"A successful Ping response from the server {Environment.MachineName}, server time now {DateTime.Now:yyyy/MM/dd H:mm:ss zzz}");
        }


    }
}
