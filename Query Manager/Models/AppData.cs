using System.Collections.Generic;

namespace Query_Manager.Models
{
    public class AppSettings
    {
        public string DefaultOutputFolder { get; set; } = "";
        public string DefaultEncoding { get; set; } = "UTF-8";
        public string Theme { get; set; } = "Dark";
    }

    public class AppData
    {
        public AppSettings Settings { get; set; } = new AppSettings();
        public List<DatabaseConnection> Connections { get; set; } = new List<DatabaseConnection>();
        public List<QueryGroup> Groups { get; set; } = new List<QueryGroup>();
    }
}
