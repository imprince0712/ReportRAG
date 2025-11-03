using Microsoft.AspNetCore.Mvc;

namespace ReportRAG.WebAPI.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
