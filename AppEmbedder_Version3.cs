using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.IO;
using System.Windows.Forms;

public class AppEmbedder
{
    [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

    Process process;
    IntPtr hwnd = IntPtr.Zero;
    Panel container;

    public void StartAndEmbed(string exePath, string dataDir, Panel panel)
    {
        container = panel;
        if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);

        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = $"--user-data-dir=\"{dataDir}\"",
            UseShellExecute = true
        };
        process = Process.Start(psi);

        // 等待主窗口
        for (int i = 0; i < 30; i++)
        {
            process.Refresh();
            if (process.MainWindowHandle != IntPtr.Zero)
            {
                hwnd = process.MainWindowHandle;
                break;
            }
            System.Threading.Thread.Sleep(500);
        }
        if (hwnd == IntPtr.Zero) throw new Exception("未能找到窗口");

        SetParent(hwnd, container.Handle);
        int style = GetWindowLong(hwnd, -16);
        style &= ~0x00C00000 & ~0x00040000;
        SetWindowLong(hwnd, -16, style);
        MoveWindow(hwnd, 0, 0, container.Width, container.Height, true);
        container.Resize += (s, e) => MoveWindow(hwnd, 0, 0, container.Width, container.Height, true);
    }

    public void Close()
    {
        try { if (process != null && !process.HasExited) process.Kill(); } catch { }
    }
}