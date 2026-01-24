using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers;

public class CustomerController : Controller
{
    public IActionResult CustomerView()
    {
        return View();
    }
}