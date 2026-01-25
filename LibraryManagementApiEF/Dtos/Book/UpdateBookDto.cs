public record UpdateBookDto(
    string Title, 
    string ISBN, 
    double Price,
    int NumberOfCopies,
    string? Edition
);