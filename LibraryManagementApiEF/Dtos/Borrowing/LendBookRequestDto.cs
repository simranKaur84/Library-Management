namespace LibraryManagementApiEF.Dtos.Borrowing
{
    public class LendBookRequestDto
    {
        public int AppUserId { get; set; }
        public int BookId { get; set; }
    }
}