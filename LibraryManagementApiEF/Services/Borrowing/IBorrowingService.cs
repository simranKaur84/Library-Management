using LibraryManagementApiEF.Dtos.Borrowing;

namespace LibraryManagementApiEF.Services.Borrowings
{
    public interface IBorrowingService
    {
        Task<List<BorrowedBookDto>> GetBorrowedBooksForUserAsync(int appUserId);
    }
}
