namespace InsuranceApp
{
    public static class Config
    {
        // ИЗМЕНИТЕ ПОД ВАШУ БД!!!
        public static string ConnectionString = "Host=localhost;Port=5432;Database=UP2;Username=postgres;Password=324571";

        public static User CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.RoleName == "admin"; }
        }

        public static bool IsAgent
        {
            get { return CurrentUser != null && CurrentUser.RoleName == "agent"; }
        }
    }
}