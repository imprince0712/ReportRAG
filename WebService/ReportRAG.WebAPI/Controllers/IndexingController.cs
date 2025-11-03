using Microsoft.AspNetCore.Mvc;

namespace ReportRAG.WebAPI.Controllers
{
    public class IndexingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
