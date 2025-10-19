using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SignalMultiOpener
{
    public partial class MainForm : UIForm
    {
        private readonly SignalManager signalManager = new SignalManager();
        private readonly UITabControl tabControl = new UITabControl();
        private readonly UIPanel panelTop = new UIPanel();
        private AppConfig config;

        public MainForm()
        {
            InitializeComponent();
            config = AppConfig.Load();

            this.Text = config.CompanyName + " - Signal多开管理器";
            this.Size = new Size(config.MainWindowWidth, config.MainWindowHeight);

            // 顶部Logo与企业名
            UIImage logo = new UIImage();
            if (System.IO.File.Exists(config.LogoPath))
                logo.Image = Image.FromFile(config.LogoPath);
            logo.Size = new Size(36, 36); logo.Left = 20; logo.Top = 8;
            UILabel companyLbl = new UILabel { Text = config.CompanyName, Font = new Font("微软雅黑", 16, FontStyle.Bold), Left = 70, Top = 12, Width = 260 };
            panelTop.Controls.Add(logo);
            panelTop.Controls.Add(companyLbl);

            // SunnyUI风格
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 54;
            this.Add(panelTop);

            // 标签栏
            tabControl.Dock = DockStyle.Fill;
            tabControl.ItemSize = new Size(120, 32);
            this.Add(tabControl);

            AddControlButtons();

            InitSignalPath();

            LoadAllSignals();
        }

        private void AddControlButtons()
        {
            UIButton btnBatchCreate = new UIButton { Text = "批量新建", Left = 300, Width = 90, Top = 10 };
            UIButton btnBatchDelete = new UIButton { Text = "批量删除", Left = 400, Width = 90, Top = 10 };
            UIButton btnBatchStart = new UIButton { Text = "全部启动", Left = 500, Width = 90, Top = 10 };
            UIButton btnBatchClose = new UIButton { Text = "全部关闭", Left = 600, Width = 90, Top = 10 };

            btnBatchCreate.Click += (s, e) => BatchCreate();
            btnBatchDelete.Click += (s, e) => BatchDelete();
            btnBatchStart.Click += (s, e) => BatchStart();
            btnBatchClose.Click += (s, e) => BatchClose();

            panelTop.Controls.Add(btnBatchCreate);
            panelTop.Controls.Add(btnBatchDelete);
            panelTop.Controls.Add(btnBatchStart);
            panelTop.Controls.Add(btnBatchClose);
        }

        private void InitSignalPath()
        {
            string detectedPath = config.SignalExePath;
            if (string.IsNullOrEmpty(detectedPath))
                detectedPath = SignalPathHelper.DetectSignalPath();
            if (string.IsNullOrEmpty(detectedPath))
            {
                UIMessageBox.Show("未自动检测到 Signal.exe，请手动选择。");
                detectedPath = SignalPathHelper.AskUserForSignalPath();
                if (string.IsNullOrEmpty(detectedPath))
                {
                    UIMessageBox.Show("未选择 Signal.exe，程序即将退出。");
                    Environment.Exit(0);
                }
                config.SignalExePath = detectedPath;
                config.Save();
            }
            SignalInstance.SignalExePath = detectedPath;
        }

        private void BatchCreate()
        {
            var dlg = new BatchCreateForm();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < dlg.Count; i++)
                {
                    string customName = dlg.BaseName + (dlg.Count > 1 ? (i + 1).ToString("D2") : "");
                    signalManager.AddInstance(customName);
                    config.InstanceNames.Add(customName);
                }
                config.Save();
                ReloadTabs();
            }
        }

        private void BatchDelete()
        {
            var dlg = new BatchDeleteForm(signalManager.GetAllNames());
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (var name in dlg.SelectedNames)
                {
                    signalManager.DeleteInstance(name);
                    config.InstanceNames.Remove(name);
                }
                config.Save();
                ReloadTabs();
            }
        }

        private void BatchStart()
        {
            for (int idx = 0; idx < signalManager.Instances.Count; idx++)
            {
                var inst = signalManager.Instances[idx];
                var tab = tabControl.TabPages[idx];
                inst.Start(tab.Controls[0] as Panel);
            }
        }

        private void BatchClose()
        {
            foreach (var inst in signalManager.Instances)
            {
                inst.Close();
            }
        }

        private void LoadAllSignals()
        {
            signalManager.LoadAll(config.InstanceNames);
            ReloadTabs();
        }

        private void ReloadTabs()
        {
            tabControl.TabPages.Clear();
            foreach (var inst in signalManager.Instances)
            {
                var page = new TabPage(inst.CustomName);
                var panel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.White };
                page.Controls.Add(panel);
                tabControl.TabPages.Add(page);
            }
            tabControl.SelectedIndexChanged += (s, e) =>
            {
                for (int i = 0; i < signalManager.Instances.Count; i++)
                {
                    if (i == tabControl.SelectedIndex)
                        signalManager.Instances[i].Resume(tabControl.TabPages[i].Controls[0] as Panel);
                    else
                        signalManager.Instances[i].Pause();
                }
            };
        }
    }
}