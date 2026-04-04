namespace LibraryManagementApp.Dtos.LibraryBranch;

public record CreateLibraryBranchDto(
    string Name,
    string Address,
    string City,
    string ContactNumber,
    string WorkingHours
);