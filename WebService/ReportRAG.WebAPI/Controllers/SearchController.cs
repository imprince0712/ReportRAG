using Microsoft.AspNetCore.Mvc;

namespace ReportRAG.WebAPI.Controllers
{
    public class SearchController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
