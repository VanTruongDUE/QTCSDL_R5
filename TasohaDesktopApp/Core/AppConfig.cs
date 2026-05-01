namespace TasohaDesktopApp.Core
{
    public static class AppConfig
    {
        public static string ServerName = @"VANTRUONG";
        public static string DatabaseName = "QL_TASOHA";
        public static bool Encrypt = true;
        public static bool TrustServerCertificate = true;
        public static int ConnectionTimeout = 30;

        public static bool AutoLoginEnabled = true;
        public static string AutoLoginUsername = "Admin_Tasoha";
        public static string AutoLoginPassword = "Admin@Tasoha2026!";
    }
}
