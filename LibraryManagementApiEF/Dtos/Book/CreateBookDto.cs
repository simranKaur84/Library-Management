namespace LibraryManagementApiEF.Dtos.Book;

public record CreateBookDto(
    string Title,
    int AuthorId,
    string ISBN,
    string Genre,
    double Price,
    int NumberOfCopies,
    string? Edition
);