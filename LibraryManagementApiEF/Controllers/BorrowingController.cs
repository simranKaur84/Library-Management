using LibraryManagementApiEF.Dtos.Borrowing;
using LibraryManagementApiEF.Models;
using LibraryManagementApiEF.Services.Borrowings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/borrowing")]
    [Authorize]
    public class BorrowingController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IBorrowingService _borrowingService;

        public BorrowingController(AppDbContext context, IBorrowingService borrowingService)
        {
            _context = context;
            _borrowingService = borrowingService;
        }

        [HttpPost("lend")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LendBook([FromBody] LendBookRequestDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Request body is required." });

            if (dto.AppUserId <= 0 || dto.BookId <= 0)
                return BadRequest(new { message = "Valid AppUserId and BookId are required." });

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == dto.AppUserId);

            if (user == null)
                return NotFound(new { message = "AppUser not found." });

            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.BookId);

            if (book == null)
                return NotFound(new { message = "Book not found." });

            if (book.NumberOfCopies <= 0)
                return BadRequest(new { message = "No copies available." });

            var borrowing = new Borrowing
            {
                AppUserId = dto.AppUserId,
                BookId = dto.BookId,
                BorrowedOnUtc = DateTime.UtcNow,
                ReturnedOnUtc = null,
                IsReturned = false
            };

            book.NumberOfCopies -= 1;

            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Book lent successfully." });
        }

        [HttpGet("user/{appUserId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<List<BorrowedBookDto>>> GetBorrowedBooksForUser(int appUserId)
        {
            if (appUserId <= 0)
                return BadRequest(new { message = "Invalid user id." });

            var books = await _borrowingService.GetBorrowedBooksForUserAsync(appUserId);
            return Ok(books);
        }
    }
}