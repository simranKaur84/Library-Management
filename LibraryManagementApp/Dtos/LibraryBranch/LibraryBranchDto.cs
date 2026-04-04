namespace LibraryManagementApp.Dtos.LibraryBranch;
public record LibraryBranchDto(
    int Id,
    string Name,
    string Address,
    string City,
    string ContactNumber,
    string WorkingHours,
    bool IsBranchActive
);