using System.Security.Claims;
using LibraryManagementApp.Services.Borrowing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApp.Controllers
{
    [Authorize(Roles = "Customer,Admin")]
    [Route("borrowing")]
    public class BorrowingController : Controller
    {
        private readonly IBorrowingService _borrowingService;

        public BorrowingController(IBorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userIdClaim))
                return Unauthorized();

            if (!int.TryParse(userIdClaim, out var appUserId))
                return Unauthorized();

            var books = await _borrowingService.GetBorrowedBooksForUserAsync(appUserId);
            return View("MyBooks", books);
        }

        [HttpGet("mybooks")]
        public async Task<IActionResult> MyBooks()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userIdClaim))
                return Unauthorized();

            if (!int.TryParse(userIdClaim, out var appUserId))
                return Unauthorized();

            var books = await _borrowingService.GetBorrowedBooksForUserAsync(appUserId);
            return View(books);
        }
    }
}