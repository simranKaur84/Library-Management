namespace LibraryManagementApp.Dtos.Customer;

public record CustomerDto(
    int Id,
    string FirstName,
    string LastName,
    string ContactNumber,
    string Email,
    bool IsActive
);