public static class ApiUrls
{
    public static class Authors
    {
        public const string Base = "/api/authors";

        public static string ById(int id) => $"{Base}/{id}";
    }
}
