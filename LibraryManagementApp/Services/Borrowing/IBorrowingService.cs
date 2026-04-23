using LibraryManagementApp.Dtos.Borrowing;

namespace LibraryManagementApp.Services.Borrowing
{
    public interface IBorrowingService
    {
        Task<bool> LendBookAsync(LendBookRequestDto dto);
        Task<List<BorrowedBookDto>> GetBorrowedBooksForUserAsync(int appUserId);
        Task<List<BorrowedBookDto>> GetMyBorrowedBooksAsync(int userId);
    }
}