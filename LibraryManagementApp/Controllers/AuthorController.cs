using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers;

public class AuthorController : Controller 
{
    public IActionResult AuthorView()
    {
        return View();
    }
}