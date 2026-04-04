namespace LibraryManagementApiEF.Dtos.Book;

public record UpdateBookDto(
    int Id,
    string ISBN, 
    double Price,
    int NumberOfCopies,
    string? Edition
);