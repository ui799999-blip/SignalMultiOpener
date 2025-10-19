using System.IO;

namespace SignalMultiOpener
{
    public static class ConfigHelper
    {
        private static string configFile = "config.txt";
        public static void SaveSignalPath(string path)
        {
            File.WriteAllText(configFile, path ?? "");
        }
        public static string LoadSignalPath()
        {
            if (File.Exists(configFile))
                return File.ReadAllText(configFile).Trim();
            return null;
        }
    }
}