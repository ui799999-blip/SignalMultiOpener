using System;
using System.Windows.Forms;
using Sunny.UI;

namespace SignalMultiOpener
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            UIStyles.InitGlobal();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}