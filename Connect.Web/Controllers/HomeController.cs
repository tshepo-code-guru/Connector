using System.Diagnostics;
using Connect.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");
        return RedirectToAction("Index", "Browse");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
