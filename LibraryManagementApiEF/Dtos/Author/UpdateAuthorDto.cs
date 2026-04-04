namespace LibraryManagementApiEF.Dtos.Author;

public record UpdateAuthorDto(
    int Id,
    string Name,
    string Nationality
);