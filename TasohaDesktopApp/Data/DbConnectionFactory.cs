using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;

namespace TasohaDesktopApp.Data
{
    public class DbConnectionFactory
    {
        public string BuildConnectionString(string username, string password)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = AppConfig.ServerName,
                InitialCatalog = AppConfig.DatabaseName,
                UserID = username,
                Password = password,
                Encrypt = AppConfig.Encrypt,
                TrustServerCertificate = AppConfig.TrustServerCertificate,
                ConnectTimeout = AppConfig.ConnectionTimeout,
            };

            return builder.ConnectionString;
        }
    }
}
