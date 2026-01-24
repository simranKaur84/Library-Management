using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers;

public class BookController : Controller 
{
    public IActionResult BookView()
    {
        return View();
    }
}