using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.Data
{
    // Фабрика подключений: новый SqlConnection на каждую операцию.
    // Пул ADO.NET сам переиспользует физические соединения — это дёшево.
    public static class Db
    {
        private static readonly string Cs = Resolve();

        private static string Resolve()
        {
            var cs = ConfigurationManager.ConnectionStrings["LibraryDb"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                throw new ConfigurationErrorsException(
                    "В App.config не найдена строка подключения LibraryDb.");
            return cs.ConnectionString;
        }

        public static SqlConnection CreateConnection()
        {
            var conn = new SqlConnection(Cs);
            conn.Open();
            return conn;
        }
    }
}