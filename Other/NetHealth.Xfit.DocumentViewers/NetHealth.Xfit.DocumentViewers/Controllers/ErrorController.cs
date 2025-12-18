using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NetHealth.Xfit.DocumentViewers.Domain;

namespace NetHealth.Xfit.DocumentViewers.Controllers
{
    public class ErrorController : BaseController
    {
        public ErrorController(ILogService log, IMapper map) : base(log, map)
        { }

        public IActionResult Index()
        {
            return View();
        }
    }
}
