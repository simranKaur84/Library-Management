using LibraryManagementApiEF.Dtos.Borrowing;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApiEF.Services.Borrowings
{
    public class BorrowingService : IBorrowingService
    {
        private readonly AppDbContext _db;

        public BorrowingService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<BorrowedBookDto>> GetBorrowedBooksForUserAsync(int appUserId)
        {
            return await _db.Borrowings
                .AsNoTracking()
                .Include(x => x.Book)
                .Where(x => x.AppUserId == appUserId)
                .Select(x => new BorrowedBookDto
                {
                    BorrowingId = x.Id,
                    BookId = x.BookId,
                    Title = x.Book.Title,
                    ISBN = x.Book.ISBN,
                    Genre = x.Book.Genre,
                    BorrowedOnUtc = x.BorrowedOnUtc,
                    IsReturned = x.IsReturned
                })
                .ToListAsync();
        }
    }
}