using AutoMapper;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;
namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ServiceBase
    {
        protected readonly IMapper Mapper;
        private readonly ILogService _logger;
        protected ServiceBase(IMapper mapper, ILogService logger)
        {
            Mapper = mapper;
            _logger = logger;
        
        }
        protected void LogInfo(string message)
        { _logger.LogInfo(message); }

        protected void LogError(Exception x = null, string message = null, string method=null)
        {
           _logger.LogError(x, message, method);
        }

    }
}
