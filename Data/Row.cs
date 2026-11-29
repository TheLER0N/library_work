using System;
using System.Data.SqlClient;

namespace LibraryApp.Data
{
    internal static class Row
    {
        public static string Str(SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static int Int(SqlDataReader r, string col) => r.GetInt32(r.GetOrdinal(col));

        public static int? IntOrNull(SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (int?)null : r.GetInt32(i);
        }

        public static DateTime Date(SqlDataReader r, string col) => r.GetDateTime(r.GetOrdinal(col));

        public static DateTime? DateOrNull(SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (DateTime?)null : r.GetDateTime(i);
        }

        // Пустые строки пишем в БД как NULL.
        public static object Val(string s) => string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s;
        public static object Val(object v) => v ?? DBNull.Value;
    }
}