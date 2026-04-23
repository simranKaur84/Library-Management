namespace LibraryManagementApiEF.Exceptions;

public class UnauthorizedLibraryAccessException : Exception
{
    public UnauthorizedLibraryAccessException()
        : base("You do not have permission to access this library resource.")
    {
    }

    public UnauthorizedLibraryAccessException(string resource)
        : base($"You do not have permission to access '{resource}' in the library system.")
    {
    }
}