namespace LibraryManagementApp.Dtos.Book;

public record UpdateBookDto(
    int Id,
    string Title, 
    string Genre,
    string ISBN, 
    double Price,
    int NumberOfCopies,
    string? Edition
);