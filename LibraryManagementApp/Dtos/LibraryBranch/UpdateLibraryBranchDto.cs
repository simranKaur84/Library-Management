namespace LibraryManagementApp.Dtos.LibraryBranch;
public record UpdateLibraryBranchDto(
    string ContactNumber,
    string WorkingHours,
    bool IsBranchActive
);