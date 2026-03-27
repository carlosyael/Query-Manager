using System;

namespace Query_Manager.Models
{
    public class QueryItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string SqlFilePath { get; set; } = "";
        public string OutputFilePath { get; set; } = ""; // Empty = use group default
        public bool IsEnabled { get; set; } = true;

        public string GetEffectiveOutputPath(string groupDefaultFolder)
        {
            if (!string.IsNullOrWhiteSpace(OutputFilePath))
                return OutputFilePath;

            if (!string.IsNullOrWhiteSpace(groupDefaultFolder))
                return System.IO.Path.Combine(groupDefaultFolder, $"{Name}.xlsx");

            return System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"{Name}.xlsx");
        }

        public override string ToString() => Name;
    }
}
