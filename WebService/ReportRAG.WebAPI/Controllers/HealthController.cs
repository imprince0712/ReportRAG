using Microsoft.AspNetCore.Mvc;

namespace ReportRAG.WebAPI.Controllers
{
    public class HealthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
