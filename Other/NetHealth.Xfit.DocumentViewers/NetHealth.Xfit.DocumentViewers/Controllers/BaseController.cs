using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;


namespace NetHealth.Xfit.DocumentViewers.Controllers
{
    public class BaseController:Controller
    {
        private readonly ILogService log;
        protected readonly IMapper Mapper;
        public BaseController(ILogService logger, IMapper map)
        { 
            log = logger;
            Mapper = map;
        }

        public void LogInfo(string message)
        {
            log.LogInfo( message );
        }

        public void LogError(Exception x=null,string message=null, string method = null)
        {
            log.LogError(x,message, method);
        }   
    }
}
