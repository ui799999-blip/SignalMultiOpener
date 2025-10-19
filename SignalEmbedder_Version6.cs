using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SignalContainer
{
    public class SignalEmbedder : IDisposable
    {
        [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private Process signalProcess;
        private IntPtr signalHwnd = IntPtr.Zero;
        private Panel parentPanel;

        public void Embed(Panel panel)
        {
            parentPanel = panel;
            StartSignal();
            FindAndEmbedSignalWindow();
        }

        private void StartSignal()
        {
            var psi = new ProcessStartInfo
            {
                FileName = "Signal.exe", // 修改为你的 Signal 安装路径
                UseShellExecute = true
            };
            signalProcess = Process.Start(psi);
        }

        private void FindAndEmbedSignalWindow()
        {
            // 等待主窗体出现
            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(500);
                signalProcess.Refresh();
                if (signalProcess.MainWindowHandle != IntPtr.Zero)
                {
                    signalHwnd = signalProcess.MainWindowHandle;
                    break;
                }
            }
            if (signalHwnd == IntPtr.Zero) throw new Exception("未能找到 Signal 窗口");

            SetParent(signalHwnd, parentPanel.Handle);

            // 去掉标题栏和边框
            int style = GetWindowLong(signalHwnd, -16); // GWL_STYLE
            style &= ~0x00C00000; // WS_CAPTION
            style &= ~0x00040000; // WS_THICKFRAME
            SetWindowLong(signalHwnd, -16, style);

            // 展示并调整大小
            ShowWindow(signalHwnd, 5); // SW_SHOW
            ResizeSignalWindow();

            // 自动跟随父控件大小变化
            parentPanel.Resize += (s, e) => ResizeSignalWindow();
        }

        private void ResizeSignalWindow()
        {
            if (signalHwnd != IntPtr.Zero && parentPanel != null)
            {
                MoveWindow(signalHwnd, 0, 0, parentPanel.Width, parentPanel.Height, true);
            }
        }

        public void Dispose()
        {
            try { if (signalProcess != null && !signalProcess.HasExited) signalProcess.Kill(); } catch { }
        }
    }
}