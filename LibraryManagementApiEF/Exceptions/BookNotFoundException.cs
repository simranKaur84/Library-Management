namespace LibraryManagementApiEF.Exceptions;

public class BookNotFoundException : Exception
{
    public int BookId { get; }

    public BookNotFoundException(int bookId)
        : base($"Book with ID {bookId} was not found in the library system.")
    {
        BookId = bookId;
    }

    public BookNotFoundException(string title)
        : base($"The book '{title}' was not found in the library system.")
    {
    }
}