using Microsoft.AspNetCore.Mvc;

namespace Proyecto.Web.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
