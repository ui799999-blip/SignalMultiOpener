using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SignalMultiOpener
{
    public class SignalInstance
    {
        public static string SignalExePath = null;
        public string CustomName { get; }
        public string DataDir { get; }
        private Process signalProcess;
        private IntPtr hwnd = IntPtr.Zero;
        private Panel parentPanel;

        public SignalInstance(string customName, string dataDir)
        {
            CustomName = customName;
            DataDir = dataDir;
        }

        public void Start(Panel panel)
        {
            if (signalProcess != null && !signalProcess.HasExited) return;
            var psi = new ProcessStartInfo
            {
                FileName = SignalExePath,
                Arguments = $"--user-data-dir=\"{Path.GetFullPath(DataDir)}\"",
                UseShellExecute = true
            };
            signalProcess = Process.Start(psi);
            parentPanel = panel;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                Thread.Sleep(2500);
                for (int i = 0; i < 20; i++)
                {
                    signalProcess.Refresh();
                    if (signalProcess.MainWindowHandle != IntPtr.Zero)
                    {
                        hwnd = signalProcess.MainWindowHandle;
                        break;
                    }
                    Thread.Sleep(500);
                }
                if (hwnd == IntPtr.Zero) return;
                parentPanel.Invoke(new Action(() =>
                {
                    SetParent(hwnd, parentPanel.Handle);
                    int style = GetWindowLong(hwnd, -16);
                    style &= ~0x00C00000 & ~0x00040000;
                    SetWindowLong(hwnd, -16, style);
                    MoveWindow(hwnd, 0, 0, parentPanel.Width, parentPanel.Height, true);
                    parentPanel.Resize += (s, e) =>
                        MoveWindow(hwnd, 0, 0, parentPanel.Width, parentPanel.Height, true);
                }));
            });
        }

        public void Close()
        {
            try { if (signalProcess != null && !signalProcess.HasExited) signalProcess.Kill(); } catch { }
            signalProcess = null;
            hwnd = IntPtr.Zero;
        }

        public void Pause()
        {
            if (hwnd != IntPtr.Zero) ShowWindow(hwnd, 0); // SW_HIDE
        }
        public void Resume(Panel panel)
        {
            if (hwnd != IntPtr.Zero && panel != null)
            {
                SetParent(hwnd, panel.Handle);
                ShowWindow(hwnd, 5); // SW_SHOW
                MoveWindow(hwnd, 0, 0, panel.Width, panel.Height, true);
            }
        }

        [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    }
}