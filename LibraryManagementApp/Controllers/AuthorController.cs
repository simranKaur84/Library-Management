using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Models;
using LibraryManagementApp.Services.Author;

namespace LibraryManagementApp.Controllers;

public class AuthorController : Controller 
{

    private readonly IAuthorService _authorService;
    public AuthorController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    public IActionResult AuthorView()
    {
        _authorService.doSomething();
        return View();
    }
}