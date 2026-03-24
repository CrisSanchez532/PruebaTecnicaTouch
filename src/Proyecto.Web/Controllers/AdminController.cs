using Microsoft.AspNetCore.Mvc;
using Proyecto.Web.Infrastructure;

namespace Proyecto.Web.Controllers;

public class AdminController : Controller
{
    public IActionResult Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKeys.JwtToken)))
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Admin") });
        }

        var role = HttpContext.Session.GetString(SessionKeys.Role);
        if (!string.Equals(role, AppRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "Products");
        }

        return View();
    }
}
