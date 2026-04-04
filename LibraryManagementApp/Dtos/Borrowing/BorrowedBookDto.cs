namespace LibraryManagementApp.Dtos.Borrowing
{
    public class BorrowedBookDto
    {
        public int BorrowingId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public DateTime BorrowedOnUtc { get; set; }
        public bool IsReturned { get; set; }
    }
}