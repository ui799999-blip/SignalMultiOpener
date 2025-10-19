using System;
using System.IO;
using System.Windows.Forms;

namespace SignalMultiOpener
{
    public static class SignalPathHelper
    {
        public static string DetectSignalPath()
        {
            var candidates = new[]
            {
                @"C:\Program Files\Signal\Signal.exe",
                @"C:\Program Files (x86)\Signal\Signal.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\signal-desktop\Signal.exe")
            };
            foreach (var path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }
            return null;
        }

        public static string AskUserForSignalPath()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "请选择 Signal.exe";
                dlg.Filter = "Signal.exe|Signal.exe";
                dlg.CheckFileExists = true;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    return dlg.FileName;
                }
            }
            return null;
        }
    }
}