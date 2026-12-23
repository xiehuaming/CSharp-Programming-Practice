using System;
using System.Text;
using System.Windows.Forms;

namespace 简易记事本
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private bool isModified = false;

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        private void NewFile(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;
            txtEditor.Clear();
            currentFilePath = null;
            isModified = false;
            UpdateStatus();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    txtEditor.Text = System.IO.File.ReadAllText(openFileDialog1.FileName, Encoding.UTF8);
                    currentFilePath = openFileDialog1.FileName;
                    isModified = false;
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("打开文件失败: " + ex.Message);
                }
            }
        }

        private void SaveFile(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileAs(sender, e);
                return;
            }
            DoSave(currentFilePath);
        }

        private void SaveFileAs(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                DoSave(saveFileDialog1.FileName);
            }
        }

        private void DoSave(string path)
        {
            try
            {
                System.IO.File.WriteAllText(path, txtEditor.Text, Encoding.UTF8);
                currentFilePath = path;
                isModified = false;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存文件失败: " + ex.Message);
            }
        }

        private void ExitApplication(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;
            Application.Exit();
        }

        private bool PromptSaveIfNeeded()
        {
            if (!isModified) return true;
            var dr = MessageBox.Show("文档已修改，是否保存？", "提示", 
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.Cancel) return false;
            if (dr == DialogResult.Yes)
            {
                if (string.IsNullOrEmpty(currentFilePath))
                {
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        DoSave(saveFileDialog1.FileName);
                        return true;
                    }
                    return false;
                }
                else
                {
                    DoSave(currentFilePath);
                    return true;
                }
            }
            return true;
        }

        private void UndoEdit(object sender, EventArgs e)
        {
            if (txtEditor.CanUndo)
            {
                txtEditor.Undo();
                txtEditor.ClearUndo();
                isModified = true;
                UpdateStatus();
            }
        }

        private void CutText(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEditor.SelectedText))
            {
                txtEditor.Cut();
            }
        }

        private void CopyText(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEditor.SelectedText))
            {
                txtEditor.Copy();
            }
        }

        private void PasteText(object sender, EventArgs e)
        {
            txtEditor.Paste();
        }

        private void DeleteText(object sender, EventArgs e)
        {
            int s = txtEditor.SelectionStart;
            if (txtEditor.SelectionLength > 0)
            {
                txtEditor.Text = txtEditor.Text.Remove(s, txtEditor.SelectionLength);
                txtEditor.SelectionStart = s;
            }
        }

        private void SelectAllText(object sender, EventArgs e)
        {
            txtEditor.SelectAll();
        }

        private void InsertDateTime(object sender, EventArgs e)
        {
            int pos = txtEditor.SelectionStart;
            string dt = DateTime.Now.ToString();
            txtEditor.Text = txtEditor.Text.Insert(pos, dt);
            txtEditor.SelectionStart = pos + dt.Length;
        }

        private void ToggleWordWrap(object sender, EventArgs e)
        {
            txtEditor.WordWrap = wordWrapToolStripMenuItem.Checked;
            txtEditor.ScrollBars = txtEditor.WordWrap ? System.Windows.Forms.ScrollBars.Vertical : System.Windows.Forms.ScrollBars.Both;
        }

        private void ToggleToolbarText(object sender, EventArgs e)
        {
            bool showText = toolbarTextToolStripMenuItem.Checked;
            var style = showText ? System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText : System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolNew.DisplayStyle = style;
            this.toolOpen.DisplayStyle = style;
            this.toolSave.DisplayStyle = style;
            this.toolCut.DisplayStyle = style;
            this.toolCopy.DisplayStyle = style;
            this.toolPaste.DisplayStyle = style;
            this.toolUndo.DisplayStyle = style;
            this.toolAbout.DisplayStyle = style;
        }

        private void ToggleToolbarVisibility(object sender, EventArgs e)
        {
            this.toolStrip1.Visible = showToolbarToolStripMenuItem.Checked;
        }

        private void ToggleStatusBarVisibility(object sender, EventArgs e)
        {
            this.statusStrip1.Visible = showStatusBarToolStripMenuItem.Checked;
        }

        private void ChooseFont(object sender, EventArgs e)
        {
            fontDialog1.Font = txtEditor.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtEditor.Font = fontDialog1.Font;
            }
        }

        private void ShowAbout(object sender, EventArgs e)
        {
            string info = "简易记事本\n版本: 1.0\n作者: C#程序设计上机实验";
            MessageBox.Show(info, "关于", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            isModified = true;
            UpdateStatus();
        }

        private void txtEditor_CaretChanged(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            toolStripStatusLabelState.Text = isModified ? "正在编辑..." : "就绪";
            int chars = txtEditor.Text.Length;
            toolStripStatusLabelChars.Text = "字符数: " + chars;
            toolStripStatusLabelModified.Text = isModified ? "已修改" : "未修改";
            // calculate line and column
            int index = txtEditor.SelectionStart;
            int line = txtEditor.GetLineFromCharIndex(index) + 1;
            int col = index - txtEditor.GetFirstCharIndexOfCurrentLine() + 1;
            toolStripStatusLabelPos.Text = string.Format("Ln {0}, Col {1}", line, col);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!PromptSaveIfNeeded())
            {
                e.Cancel = true;
            }
        }
    }
}
