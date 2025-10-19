using Sunny.UI;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SignalMultiOpener
{
    public partial class BatchDeleteForm : UIForm
    {
        public List<string> SelectedNames { get; } = new List<string>();

        public BatchDeleteForm(List<string> names)
        {
            InitializeComponent();
            this.Text = "批量删除多开";
            this.Width = 350;
            this.Height = 400;

            UICheckBoxList clb = new UICheckBoxList { Left = 20, Top = 20, Width = 280, Height = 280 };
            foreach (var name in names) clb.AddItem(name, false);
            UIButton btnOk = new UIButton { Text = "删除", Left = 100, Top = 320, Width = 70 };
            btnOk.Click += (s, e) =>
            {
                foreach (var item in clb.SelectedItems) SelectedNames.Add(item.Text);
                this.DialogResult = DialogResult.OK;
            };
            this.Controls.Add(clb);
            this.Controls.Add(btnOk);
        }
    }
}