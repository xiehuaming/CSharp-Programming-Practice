using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 简易目录文件同步工具
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择源目录";
                dlg.ShowNewFolderButton = false;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = dlg.SelectedPath;
                }
            }
        }

        private void btnBrowseTarget_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择目标目录";
                dlg.ShowNewFolderButton = true;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txtTarget.Text = dlg.SelectedPath;
                }
            }
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            var source = txtSource.Text.Trim();
            var target = txtTarget.Text.Trim();

            if (string.IsNullOrEmpty(source) || !Directory.Exists(source))
            {
                MessageBox.Show("请选择有效的源目录", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(target))
            {
                MessageBox.Show("请选择目标目录", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var srcFull = Path.GetFullPath(source).TrimEnd(Path.DirectorySeparatorChar);
                var tgtFull = Path.GetFullPath(target).TrimEnd(Path.DirectorySeparatorChar);
                if (string.Equals(srcFull, tgtFull, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("源目录和目标目录不能相同", "提示", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("路径无效: " + ex.Message, "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 禁用按钮
            btnSync.Enabled = false;
            btnBrowseSource.Enabled = false;
            btnBrowseTarget.Enabled = false;
            lblStatus.Text = "正在同步...";

            try
            {
                // 把耗时工作从 UI 线程移到线程池，保持界面响应，不会造成界面“假死”
                await Task.Run(() => { SyncDirectory(source, target); } );
                MessageBox.Show("文件目录同步完成", "完成", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = "同步完成";
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("权限不足：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "同步失败";
            }
            catch (IOException ex)
            {
                MessageBox.Show("IO 错误：" + ex.Message, "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "同步失败";
            }
            catch (Exception ex)
            {
                MessageBox.Show("同步失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "同步失败";
            }
            finally
            {
                btnSync.Enabled = true;
                btnBrowseSource.Enabled = true;
                btnBrowseTarget.Enabled = true;
            }
        }

        private void SyncDirectory(string sourceDir, string targetDir)
        {
            // 创建目标目录
            try
            {
                Directory.CreateDirectory(targetDir);
            }
            catch
            {
                throw; // 抛出异常以便在调用处处理
            }

            // 复制或覆盖源目录中的文件到目标目录
            string[] sourceFiles;
            try
            {
                sourceFiles = Directory.GetFiles(sourceDir);
            }
            catch
            {
                throw;
            }

            // 复制文件
            foreach (var srcFile in sourceFiles)
            {
                var fileName = Path.GetFileName(srcFile);
                var destFile = Path.Combine(targetDir, fileName);
                try
                {
                    File.Copy(srcFile, destFile, true);
                }
                catch
                {
                    throw;
                }
            }

            // 递归处理源目录中的子目录 - 确保目标子目录存在
            string[] sourceDirs = Directory.GetDirectories(sourceDir);
            foreach (var srcSub in sourceDirs)
            {
                var subName = Path.GetFileName(srcSub);
                var destSub = Path.Combine(targetDir, subName);
                // 创建目标子目录
                Directory.CreateDirectory(destSub);
                // 递归处理子目录
                SyncDirectory(srcSub, destSub);
            }

            // 删除目标目录中不存在于源目录的文件
            string[] targetFiles = Directory.GetFiles(targetDir);
            foreach (var tgtFile in targetFiles)
            {
                var name = Path.GetFileName(tgtFile);
                var correspondingSource = Path.Combine(sourceDir, name);
                if (!File.Exists(correspondingSource))
                {
                    try
                    {
                        File.SetAttributes(tgtFile, FileAttributes.Normal);
                        File.Delete(tgtFile);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }

            // 删除目标目录中不存在于源目录的子目录
            string[] targetDirs = Directory.GetDirectories(targetDir);
            foreach (var tgtSub in targetDirs)
            {
                var name = Path.GetFileName(tgtSub);
                var correspondingSource = Path.Combine(sourceDir, name);
                if (!Directory.Exists(correspondingSource))
                {
                    try
                    {
                        Directory.Delete(tgtSub, true);
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
        }
    }
}
