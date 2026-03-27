using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Query_Manager.Models;

namespace Query_Manager.Services
{
    public static class ConfigService
    {
        private static readonly string ConfigFileName = "app_data.json";
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private static string GetConfigPath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
        }

        public static AppData Load()
        {
            string path = GetConfigPath();
            if (!File.Exists(path))
            {
                var defaultData = new AppData();
                Save(defaultData);
                return defaultData;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<AppData>(json, JsonOptions) ?? new AppData();
            }
            catch
            {
                return new AppData();
            }
        }

        public static void Save(AppData data)
        {
            string path = GetConfigPath();
            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(path, json);
        }
    }
}
