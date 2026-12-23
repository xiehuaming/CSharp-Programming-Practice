using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace 图像处理综合实验
{
    public partial class Form1 : Form
    {
        private Bitmap originalBitmap;
        private Bitmap currentBitmap;
        private string currentFileName;

        public Form1()
        {
            InitializeComponent();
            // initialize defaults
            numericUpDownScale.DecimalPlaces = 2;
            numericUpDownScale.Increment = 0.1M;
            numericUpDownScale.Value = 1.0M;

            numericUpDownAngle.DecimalPlaces = 1;
            numericUpDownAngle.Minimum = -360;
            numericUpDownAngle.Maximum = 360;

            numericUpDownWidth.Minimum = 1;
            numericUpDownHeight.Minimum = 1;

            UpdateInfoLabels();
        }

        private void UpdateInfoLabels()
        {
            if (originalBitmap != null)
            {
                labelFileName.Text = currentFileName ?? "(内存图像)";
                labelSize.Text = originalBitmap.Width + " × " + originalBitmap.Height;
            }
            else
            {
                labelFileName.Text = "(未加载)";
                labelSize.Text = "-";
            }
        }

        private void ButtonLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var fs = File.OpenRead(ofd.FileName))
                        {
                            var img = Image.FromStream(fs);
                            originalBitmap = new Bitmap(img);
                            currentBitmap = (Bitmap)originalBitmap.Clone();
                            currentFileName = Path.GetFileName(ofd.FileName);
                            pictureBoxDisplay.Image = currentBitmap;
                            numericUpDownWidth.Value = originalBitmap.Width;
                            numericUpDownHeight.Value = originalBitmap.Height;
                            UpdateInfoLabels();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("加载图像失败：" + ex.Message, 
                            "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("没有图像可保存。", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg;*.jpeg|Bitmap Image|*.bmp";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImageFormat fmt = ImageFormat.Png;
                        string ext = Path.GetExtension(sfd.FileName).ToLower();
                        if (ext == ".jpg" || ext == ".jpeg") fmt = ImageFormat.Jpeg;
                        else if (ext == ".bmp") fmt = ImageFormat.Bmp;
                        currentBitmap.Save(sfd.FileName, fmt);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("保存失败：" + ex.Message, "错误",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonScaleApply_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null) return;
            double scale = (double)numericUpDownScale.Value;
            int newW = (int)Math.Round(originalBitmap.Width * scale);
            int newH = (int)Math.Round(originalBitmap.Height * scale);

            ApplyResize(newW, newH);
        }

        private void ApplyResize(int newW, int newH)
        {
            if (originalBitmap == null) return;
            if (newW <= 0 || newH <= 0) return;
            try
            {
                Bitmap source = currentBitmap ?? originalBitmap;
                Bitmap resized = new Bitmap(newW, newH);
                using (Graphics graphics = Graphics.FromImage(resized))
                {
                    graphics.Clear(Color.White);
                    graphics.DrawImage(source, new Rectangle(0, 0, newW, newH));
                }

                currentBitmap = resized;
                pictureBoxDisplay.Image = currentBitmap;
                numericUpDownWidth.Value = currentBitmap.Width;
                numericUpDownHeight.Value = currentBitmap.Height;
            }
            catch (Exception ex)
            {
                MessageBox.Show("缩放失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonResizeApply_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null) return;
            int w = (int)numericUpDownWidth.Value;
            int h = (int)numericUpDownHeight.Value;
            ApplyResize(w, h);
        }

        private void ButtonRotate_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null) return;
            double angle = (double)numericUpDownAngle.Value;
            bool expand = checkBoxExpandCanvas.Checked;
            try
            {
                Bitmap rotated = RotateBitmap(currentBitmap ?? originalBitmap, angle, expand);
                currentBitmap = rotated;
                pictureBoxDisplay.Image = currentBitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("旋转失败：" + ex.Message,
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonRotate180_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null) return;
            // rotate 180
            Bitmap src = currentBitmap ?? originalBitmap;
            src.RotateFlip(RotateFlipType.Rotate180FlipNone);
            currentBitmap = (Bitmap)src.Clone();
            pictureBoxDisplay.Image = currentBitmap;
        }

        private Bitmap RotateBitmap(Bitmap srcBmp, double angleDegrees, bool expandCanvas)
        {
            double angle = angleDegrees * Math.PI / 180.0;
            int w = srcBmp.Width;
            int h = srcBmp.Height;
            double cos = Math.Abs(Math.Cos(angle));
            double sin = Math.Abs(Math.Sin(angle));
            int newW = expandCanvas ? (int)Math.Round(w * cos + h * sin) : w;
            int newH = expandCanvas ? (int)Math.Round(w * sin + h * cos) : h;

            Bitmap dst = new Bitmap(newW, newH);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.Clear(Color.White);
                g.TranslateTransform(newW / 2.0F, newH / 2.0F);
                g.RotateTransform((float)angleDegrees);
                g.TranslateTransform(-w / 2.0F, -h / 2.0F);
                g.DrawImage(srcBmp, new Rectangle(0, 0, w, h));
            }
            return dst;
        }

        private void ButtonTranslate_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null && originalBitmap == null)
                return;
            
            int dx = (int)numericUpDownTranslateX.Value;
            int dy = (int)numericUpDownTranslateY.Value;

            Bitmap src = currentBitmap ?? originalBitmap;
            int newW = src.Width;
            int newH = src.Height;
            int offsetX = dx;
            int offsetY = dy;

            Bitmap dst = new Bitmap(newW, newH);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.Clear(Color.White);
                g.DrawImage(src, offsetX, offsetY, src.Width, src.Height);
            }

            currentBitmap = dst;
            pictureBoxDisplay.Image = currentBitmap;
        }
    }
}
