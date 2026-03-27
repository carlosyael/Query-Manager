using System;
using System.Collections.Generic;

namespace Query_Manager.Models
{
    public class QueryGroup
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string ConnectionId { get; set; } = ""; // Reference to DatabaseConnection.Id
        public string DefaultOutputFolder { get; set; } = "";
        public List<QueryItem> Queries { get; set; } = new List<QueryItem>();

        public override string ToString() => Name;
    }
}
