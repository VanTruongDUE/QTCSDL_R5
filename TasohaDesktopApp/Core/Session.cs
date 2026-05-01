namespace TasohaDesktopApp.Core
{
    public static class Session
    {
        public static string Username { get; set; } = string.Empty;

        public static string Password { get; set; } = string.Empty;

        public static UserRole Role { get; set; } = UserRole.Unknown;

        public static string ConnectionString { get; set; } = string.Empty;

        public static void Clear()
        {
            Username = string.Empty;
            Password = string.Empty;
            Role = UserRole.Unknown;
            ConnectionString = string.Empty;
        }
    }
}
