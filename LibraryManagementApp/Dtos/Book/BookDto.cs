using LibraryManagementApp.Dtos.Author;

public record BookDto
(
    int Id,
    string Title,
    int AuthorId,
    string AuthorName,
    string ISBN,
    string Genre,
    double Price,
    int NumberOfCopies,
    string? Edition,
    List<AuthorDto> Authors
);