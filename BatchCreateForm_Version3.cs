using Sunny.UI;
using System.Windows.Forms;

namespace SignalMultiOpener
{
    public partial class BatchCreateForm : UIForm
    {
        public int Count => (int)numCount.Value;
        public string BaseName => txtBaseName.Text.Trim();

        public BatchCreateForm()
        {
            InitializeComponent();
            this.Text = "批量创建多开";
            this.Width = 320;
            this.Height = 170;

            UILabel lblBase = new UILabel { Text = "名称前缀", Left = 20, Top = 24, Width = 70 };
            txtBaseName.Left = 100; txtBaseName.Top = 20; txtBaseName.Width = 170;
            UILabel lblCount = new UILabel { Text = "数量", Left = 20, Top = 64, Width = 70 };
            numCount.Left = 100; numCount.Top = 60; numCount.Width = 70; numCount.Minimum = 1; numCount.Maximum = 1000;
            UIButton btnOk = new UIButton { Text = "确定", Left = 100, Top = 100, Width = 70 };

            btnOk.Click += (s, e) => { if (BaseName.Length > 0) this.DialogResult = DialogResult.OK; else UIMessageBox.Show("必须输入名称前缀"); };

            this.Controls.Add(lblBase);
            this.Controls.Add(txtBaseName);
            this.Controls.Add(lblCount);
            this.Controls.Add(numCount);
            this.Controls.Add(btnOk);
        }

        private UITextBox txtBaseName = new UITextBox();
        private UINumericUpDown numCount = new UINumericUpDown();
    }
}