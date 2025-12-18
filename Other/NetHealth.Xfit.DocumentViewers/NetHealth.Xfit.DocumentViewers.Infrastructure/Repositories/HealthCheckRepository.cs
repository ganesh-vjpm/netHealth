using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using NetHealth.Services.Common.HealthCheck.Interfaces;
using System;
using System.Threading.Tasks;
using HealthCheckResult = NetHealth.Services.Common.HealthCheck.HealthCheckResult;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Repositories
{
    public class HealthCheckRepository: IHealthCheckRepository
    {
        private readonly DocumentDataContext _context;

        public HealthCheckRepository(DocumentDataContext context)
        {
            _context = context;
        }

        public async Task<IHealthCheckResult> GetHealthCheckResult()
        {
            var result = new HealthCheckResult("DBConnection", false, "no result");
            try
            {
                result.CheckPassed = await _context.Database.CanConnectAsync();
            }
            catch (Exception ex)
            {
                result.CheckPassed = false;
                result.StatusMessage = $"{ex.Message} {ex.InnerException?.Message}";
            }
            return result;

        }
    }
}
