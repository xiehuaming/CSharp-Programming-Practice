using System;
using System.IO;
using System.Windows.Forms;

namespace 简易多文档文本编辑器
{
    public partial class MainForm : Form
    {
        private int untitledCount = 1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewDocument();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDocument();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveDocument();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var child = this.ActiveMdiChild;
            child?.Close();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var r = GetActiveRichTextBox();
            r?.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var r = GetActiveRichTextBox();
            r?.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var r = GetActiveRichTextBox();
            r?.Paste();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var r = GetActiveRichTextBox();
            if (r == null) return;

            using (var dlg = new FontDialog())
            {
                // If there is a selection use SelectionFont as initial
                try { dlg.Font = r.SelectionFont ?? r.Font; } catch { dlg.Font = r.Font; }
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    r.SelectionFont = dlg.Font;
                }
            }
        }

        private void MainForm_MdiChildActivate(object sender, EventArgs e)
        {
            UpdateStatusLabel();
        }

        private void UpdateStatusLabel()
        {
            var child = this.ActiveMdiChild as Form;
            if (child == null)
            {
                toolStripStatusLabel1.Text = "当前文档：无";
            }
            else
            {
                toolStripStatusLabel1.Text = "当前文档：" + child.Text;
            }
        }

        private RichTextBox GetActiveRichTextBox()
        {
            if (this.ActiveMdiChild is childDocumentForm df)
                return df.rtb;
            return null;
        }

        private void CreateNewDocument()
        {
            string title = $"未命名{untitledCount}.txt";
            untitledCount++;
            var doc = new childDocumentForm(title);
            doc.MdiParent = this;
            doc.Show();
            doc.rtb.Focus();
        }

        private void OpenDocument()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "文本文件 (*.txt)|*.txt|富文本文件 (*.rtf)|*.rtf|所有文件 (*.*)|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var doc = new childDocumentForm(Path.GetFileName(dlg.FileName));
                    try
                    {
                        doc.LoadFromFile(dlg.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("打开文件失败：" + ex.Message);
                    }
                    doc.MdiParent = this;
                    doc.Show();
                    doc.rtb.Focus();
                }
            }
        }

        private void SaveDocument()
        {
            if (this.ActiveMdiChild is childDocumentForm df)
            {
                if (string.IsNullOrEmpty(df.FilePath))
                {
                    using (var dlg = new SaveFileDialog())
                    {
                        dlg.Filter = "文本文件 (*.txt)|*.txt|富文本文件 (*.rtf)|*.rtf";
                        dlg.FileName = df.Text;
                        if (dlg.ShowDialog() == DialogResult.OK)
                        {
                            try
                            {
                                df.SaveToFile(dlg.FileName);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("保存文件失败：" + ex.Message);
                            }
                        }
                    }
                }
                else
                {
                    try
                    {
                        df.SaveToFile(df.FilePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("保存文件失败：" + ex.Message);
                    }
                }
            }
        }

        // 窗口排列
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

    }
}
