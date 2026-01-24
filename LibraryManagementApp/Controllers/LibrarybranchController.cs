using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Models;

namespace LibraryManagementApp.Controllers;

public class LibraryBranchController : Controller 
{
    public IActionResult LibraryBranchView()
    {
        return View();
    }
}