using Microsoft.AspNetCore.Mvc.Filters;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers
{
    public class Exceptionfilter : IAsyncExceptionFilter
    {
        private readonly ILogService _logger;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loggingClient"></param>
        /// <param name="msgSvc"></param>
        public Exceptionfilter(ILogService logger)
        {
            _logger = logger;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task OnExceptionAsync(ExceptionContext context)
        {

            _logger.LogError(context.Exception);
          
        }
    }
}
