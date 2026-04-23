using System.Diagnostics;
using LibraryManagementApp.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApp.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("/Home/Error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        var model = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };

        // 404 — page not found in library system
        if (HttpContext.Response.StatusCode == 404)
        {
            model.StatusCode = 404;
            model.Title      = "Page Not Found";
            model.Message    = "The page you are looking for does not exist in our library system.";
            return View(model);
        }

        // 403 — access denied
        if (HttpContext.Response.StatusCode == 403)
        {
            model.StatusCode = 403;
            model.Title      = "Access Denied";
            model.Message    = "You do not have permission to access this library resource.";
            return View(model);
        }

        // 500 — generic server error
        model.StatusCode = 500;
        model.Title      = "Something Went Wrong";
        model.Message    = "An unexpected error occurred in the Library Management System. Please try again.";
        return View(model);
    }
}