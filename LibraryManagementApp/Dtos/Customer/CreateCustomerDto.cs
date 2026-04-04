namespace LibraryManagementApp.Dtos.Customer;

public record CreateCustomerDto(
    string FirstName,
    string LastName,
    string ContactNumber,
    string Email
);