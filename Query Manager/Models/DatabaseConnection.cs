using System;

namespace Query_Manager.Models
{
    public class DatabaseConnection
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Provider { get; set; } = "Oracle"; // "Oracle" or "SqlServer"
        public string Host { get; set; } = "localhost";
        public string Port { get; set; } = "1521";
        public string ServiceName { get; set; } = ""; // Oracle service name
        public string DatabaseName { get; set; } = ""; // SQL Server database name
        public string Username { get; set; } = ""; // Base64 encoded
        public string Password { get; set; } = ""; // Base64 encoded

        public string GetDecodedUsername()
        {
            try { return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Username)); }
            catch { return Username; }
        }

        public string GetDecodedPassword()
        {
            try { return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Password)); }
            catch { return Password; }
        }

        public void SetEncodedUsername(string plainText)
        {
            Username = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
        }

        public void SetEncodedPassword(string plainText)
        {
            Password = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
        }

        public string BuildConnectionString()
        {
            if (Provider == "Oracle")
            {
                return $"User Id={GetDecodedUsername()};Password={GetDecodedPassword()};Data Source={Host}:{Port}/{ServiceName};";
            }
            else // SqlServer
            {
                return $"Server={Host},{Port};Database={DatabaseName};User Id={GetDecodedUsername()};Password={GetDecodedPassword()};TrustServerCertificate=True;";
            }
        }

        public override string ToString() => $"{Name} ({Provider})";
    }
}
