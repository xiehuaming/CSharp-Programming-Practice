using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace 简易图片浏览器
{
    public partial class Form1 : Form
    {
        private List<string> imageFiles = new List<string>();
        private string currentImagePath = "";
        private Image originalImage = null;
        private int currentZoom = 100;
        private const string PicturesFolder = @"Pictures\";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadImages();
        }

        private void LoadImages()
        {
            imageFiles.Clear();
            listBoxImages.Items.Clear();

            try
            {
                if (!Directory.Exists(PicturesFolder))
                {
                    MessageBox.Show($"文件夹不存在: {PicturesFolder}", "错误");
                    return;
                }

                // 获取支持格式的图片文件
                string[] extensions = { "*.jpg", "*.jpeg", "*.png", "*.bmp" };
                DirectoryInfo dirInfo = new DirectoryInfo(PicturesFolder);

                foreach (string ext in extensions)
                {
                    FileInfo[] files = dirInfo.GetFiles(ext, SearchOption.TopDirectoryOnly);
                    foreach (FileInfo file in files)
                    {
                        imageFiles.Add(file.FullName);
                    }
                }

                // 按文件名排序
                imageFiles.Sort();

                // 添加到ListBox
                foreach (string filePath in imageFiles)
                {
                    string fileName = Path.GetFileName(filePath);
                    listBoxImages.Items.Add(fileName);
                }

                if (listBoxImages.Items.Count > 0)
                {
                    listBoxImages.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载图片时出错: {ex.Message}", "错误");
            }
        }

        private void listBoxImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxImages.SelectedIndex >= 0)
            {
                currentImagePath = imageFiles[listBoxImages.SelectedIndex];
                LoadAndDisplayImage();
            }
        }

        private void LoadAndDisplayImage()
        {
            try
            {
                if (File.Exists(currentImagePath))
                {
                    // 释放之前的图片资源
                    if (originalImage != null)
                    {
                        originalImage.Dispose();
                    }

                    // 加载原始图片（从文件流读取以避免文件被锁定）
                    using (FileStream fs = new FileStream(currentImagePath, FileMode.Open, FileAccess.Read))
                    {
                        originalImage = Image.FromStream(fs);
                        // 创建副本以保持文件流打开状态下仍能显示图片
                        Bitmap bitmap = new Bitmap(originalImage);
                        originalImage.Dispose();
                        originalImage = bitmap;
                    }

                    // 重置缩放值
                    currentZoom = 25;
                    hScrollBarZoom.Value = 25;
                    UpdateImageDisplay();
                    UpdateLabels();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载图片失败: {ex.Message}", "错误");
            }
        }

        private void UpdateImageDisplay()
        {
            if (originalImage == null)
                return;

            try
            {
                // 根据缩放比例创建缩放后的图片
                int newWidth = (int)(originalImage.Width * currentZoom / 100.0);
                int newHeight = (int)(originalImage.Height * currentZoom / 100.0);

                Bitmap zoomedImage = new Bitmap(newWidth, newHeight);
                Graphics g = Graphics.FromImage(zoomedImage);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                g.Dispose();

                // 显示缩放后的图片
                if (pictureBoxDisplay.Image != null)
                {
                    pictureBoxDisplay.Image.Dispose();
                }

                pictureBoxDisplay.Image = zoomedImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"显示图片失败: {ex.Message}", "错误");
            }
        }

        private void UpdateLabels()
        {
            string fileName = Path.GetFileName(currentImagePath);
            labelFileName.Text = $"{fileName}  {currentZoom}%";
            labelZoom.Text = $"{currentZoom}%";
        }

        private void hScrollBarZoom_Scroll(object sender, ScrollEventArgs e)
        {
            currentZoom = hScrollBarZoom.Value;
            UpdateImageDisplay();
            UpdateLabels();
        }

        private void buttonPrev_Click(object sender, EventArgs e)
        {
            if (listBoxImages.SelectedIndex > 0)
            {
                listBoxImages.SelectedIndex = listBoxImages.SelectedIndex - 1;
                listBoxImages.TopIndex = listBoxImages.SelectedIndex;
            }
            else
            {
                MessageBox.Show("已到达第一张图片", "提示");
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (listBoxImages.SelectedIndex < listBoxImages.Items.Count - 1)
            {
                listBoxImages.SelectedIndex = listBoxImages.SelectedIndex + 1;
                listBoxImages.TopIndex = listBoxImages.SelectedIndex;
            }
            else
            {
                MessageBox.Show("已到达最后一张图片", "提示");
            }
        }
    }
}
