using Microsoft.AspNetCore.Mvc;

namespace ReportRAG.WebAPI.Controllers
{
    public class StatisticsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
