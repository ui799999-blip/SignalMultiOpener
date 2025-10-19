using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SignalMultiOpener
{
    public class AppConfig
    {
        public string SignalExePath { get; set; }
        public List<string> InstanceNames { get; set; } = new List<string>();
        public int MainWindowWidth { get; set; } = 1200;
        public int MainWindowHeight { get; set; } = 800;
        public string CompanyName { get; set; } = "Your Company";
        public string LogoPath { get; set; } = @"Resources\logo.png";

        private static string configFile = "config.json";

        public void Save()
        {
            File.WriteAllText(configFile, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        public static AppConfig Load()
        {
            if (File.Exists(configFile))
                return JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(configFile));
            return new AppConfig();
        }
    }
}