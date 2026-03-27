using System;
using System.Threading.Tasks;
using Query_Manager.Models;

namespace Query_Manager.Services
{
    public static class ConnectionTester
    {
        public static async Task<(bool success, string message)> TestConnectionAsync(DatabaseConnection connection)
        {
            try
            {
                return await Task.Run(() =>
                {
                    using var conn = CreateConnection(connection);
                    conn.Open();
                    conn.Close();
                    return (true, "✓ Conexión exitosa");
                });
            }
            catch (Exception ex)
            {
                return (false, $"✗ Error: {ex.Message}");
            }
        }

        private static System.Data.Common.DbConnection CreateConnection(DatabaseConnection dbConn)
        {
            if (dbConn.Provider == "Oracle")
            {
                return new Oracle.ManagedDataAccess.Client.OracleConnection(dbConn.BuildConnectionString());
            }
            else
            {
                return new Microsoft.Data.SqlClient.SqlConnection(dbConn.BuildConnectionString());
            }
        }
    }
}
