using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace 简易多文档文本编辑器
{
    public class childDocumentForm : Form
    {
        public RichTextBox rtb;
        public string FilePath { get; private set; }

        public childDocumentForm(string title)
        {
            this.rtb = new RichTextBox();
            this.rtb.Dock = DockStyle.Fill;
            this.Controls.Add(this.rtb);
            this.Text = title;
            this.FilePath = null;
        }

        public void LoadFromFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".rtf")
            {
                rtb.LoadFile(path, RichTextBoxStreamType.RichText);
            }
            else
            {
                rtb.Text = File.ReadAllText(path, Encoding.UTF8);
            }
            this.FilePath = path;
            this.Text = Path.GetFileName(path);
        }

        public void SaveToFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".rtf")
            {
                rtb.SaveFile(path, RichTextBoxStreamType.RichText);
            }
            else
            {
                File.WriteAllText(path, rtb.Text, Encoding.UTF8);
            }
            this.FilePath = path;
            this.Text = Path.GetFileName(path);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // childDocumentForm
            // 
            this.ClientSize = new System.Drawing.Size(673, 559);
            this.Name = "childDocumentForm";
            this.ResumeLayout(false);

        }
    }
}
