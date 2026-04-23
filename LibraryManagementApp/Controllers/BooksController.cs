using LibraryManagementApp.Dtos.Book;
using LibraryManagementApp.Dtos.Borrowing;
using LibraryManagementApp.Services.Book;
using LibraryManagementApp.Services.Borrowing;
using LibraryManagementApp.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementApp.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IBorrowingService _borrowingService;
        private readonly IUserService _userService;

        public BooksController(
            IBookService bookService,
            IBorrowingService borrowingService,
            IUserService userService)
        {
            _bookService = bookService;
            _borrowingService = borrowingService;
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllAsync();
            return View(books);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateBookDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _bookService.CreateAsync(dto);

            if (result == null)
            {
                ModelState.AddModelError(string.Empty, "Could not create book.");
                return View(dto);
            }

            TempData["Success"] = "Book created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Lend(int id)
        {
            var book = await _bookService.GetAsync(id);

            if (book == null)
                return NotFound();

            var users = await _userService.GetAllUsersAsync();

            ViewBag.BookTitle = book.Title;
            ViewBag.Users = users
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Name} ({x.Email})"
                })
                .ToList();

            return View(new LendBookRequestDto
            {
                BookId = id
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Lend(LendBookRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                var users = await _userService.GetAllUsersAsync();
                ViewBag.Users = users
                    .Where(x => x.Role == "Customer")
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = $"{x.Name} ({x.Email})"
                    })
                    .ToList();

                return View(dto);
            }

            var success = await _borrowingService.LendBookAsync(dto);

            if (!success)
            {
                var users = await _userService.GetAllUsersAsync();
                ViewBag.Users = users
                    .Where(x => x.Role == "Customer")
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = $"{x.Name} ({x.Email})"
                    })
                    .ToList();

                ModelState.AddModelError(string.Empty, "Could not lend the book.");
                return View(dto);
            }

            TempData["Success"] = "Book lent successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}