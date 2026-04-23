public static class ApiUrls
{
    public static class Auth
    {
        public const string Base = "http://localhost:5044/api/auth";
        public static string Login()         => $"{Base}/login";
        public static string Register()      => $"{Base}/register";
        public static string ExternalLogin() => $"{Base}/external-login"; 
    }

    public static class Authors
    {
        public const string Base = "http://localhost:5044/api/authors";
        public static string ById(int id)  => $"{Base}/{id}";
        public static string Create()      => $"{Base}/create";
        public static string Update()      => $"{Base}/update";
        public static string Delete(int id) => $"{Base}/delete/{id}";
    }

    public static class Books
    {
        public const string Base = "http://localhost:5044/api/books";
        public static string ById(int id)   => $"{Base}/{id}";
        public static string Create()       => $"{Base}/create";
        public static string Update(int id) => $"{Base}/update/{id}";
        public static string Delete(int id) => $"{Base}/delete/{id}";
    }

    public static class Customers
    {
        public const string Base = "http://localhost:5044/api/customers";
        public static string ById(int id)   => $"{Base}/{id}";
        public static string Create()       => $"{Base}/create";
        public static string Update(int id) => $"{Base}/update/{id}";
        public static string Delete(int id) => $"{Base}/delete/{id}";
    }

    public static class LibraryBranches
    {
        public const string Base = "http://localhost:5044/api/librarybranches";
        public static string ById(int id)   => $"{Base}/{id}";
        public static string Create()       => $"{Base}/create";
        public static string Update(int id) => $"{Base}/update/{id}";
        public static string Delete(int id) => $"{Base}/delete/{id}";
    }

    public static class Borrowings
    {
        public const string Base = "http://localhost:5044/api/borrowings";
        public static string MyBooks() => $"{Base}/mybooks";
    }
}