using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;

namespace 绘制直方图
{
    public partial class Form1 : Form
    {
        private List<KeyValuePair<string, int>> data = new List<KeyValuePair<string, int>>();

        private Color[] barColors = new Color[] {
            Color.FromArgb(0,122,204),
            Color.FromArgb(237,125,49),
            Color.FromArgb(165,165,165),
            Color.FromArgb(68,114,196),
            Color.FromArgb(91,155,213),
            Color.FromArgb(112,173,71),
            Color.FromArgb(255,192,0),
            Color.FromArgb(192,80,77),
            Color.FromArgb(155,89,182),
            Color.FromArgb(26,188,156)
        };

        public Form1()
        {
            InitializeComponent();
            // enable double buffering on panel to reduce flicker
            try
            {
                PropertyInfo prop = typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (prop != null) prop.SetValue(drawingPanel, true, null);
            }
            catch { }
            // redraw when panel size changes
            this.drawingPanel.SizeChanged += drawingPanel_SizeChanged;
        }

        private void btnAdd_Click(object sender, System.EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("请输入班级名称。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtValue.Text.Trim(), out int val))
            {
                MessageBox.Show("请输入合法的班级人数。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (val < 1 || val > 100)
            {
                MessageBox.Show("班级人数范围需在 1 到 100 之间。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (data.Count >= 10)
            {
                MessageBox.Show("最多只能添加 10 个班级。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            data.Add(new KeyValuePair<string, int>(name, val));
            var lvi = new ListViewItem(new string[] { name, val.ToString() });
            lvData.Items.Add(lvi);
            txtName.Clear();
            txtValue.Clear();
        }

        private void btnClear_Click(object sender, System.EventArgs e)
        {
            data.Clear();
            lvData.Items.Clear();
            drawingPanel.Invalidate();
        }

        private void btnDraw_Click(object sender, System.EventArgs e)
        {
            if (data.Count < 5 || data.Count > 10)
            {
                MessageBox.Show("班级数需在 5 到 10 个之间。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            drawingPanel.Invalidate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lvData.Items.Count == 0)
            {
                MessageBox.Show("没有数据可保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                sfd.DefaultExt = "txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var sw = new System.IO.StreamWriter(sfd.FileName, false, Encoding.UTF8))
                        {
                            foreach (ListViewItem item in lvData.Items)
                            {
                                string name = item.SubItems[0].Text;
                                string val = item.SubItems[1].Text;
                                sw.WriteLine(name + "\t" + val);
                            }
                        }
                        MessageBox.Show("已保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("保存文件时出错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var lines = System.IO.File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        List<KeyValuePair<string, int>> newData = new List<KeyValuePair<string, int>>();
                        List<ListViewItem> items = new List<ListViewItem>();
                        int invalid = 0;
                        foreach (var line in lines)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            var parts = line.Split(new char[] { '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length < 2)
                            {
                                invalid++;
                                continue;
                            }
                            string name = parts[0].Trim();
                            if (!int.TryParse(parts[1].Trim(), out int val))
                            {
                                invalid++;
                                continue;
                            }
                            // Validate ranges consistent with add logic
                            if (val < 1 || val > 100)
                            {
                                invalid++;
                                continue;
                            }
                            newData.Add(new KeyValuePair<string, int>(name, val));
                            items.Add(new ListViewItem(new string[] { name, val.ToString() }));
                            if (newData.Count >= 10) break; // limit to 10
                        }

                        data.Clear();
                        lvData.Items.Clear();
                        foreach (var kv in newData) data.Add(kv);
                        lvData.Items.AddRange(items.ToArray());
                        drawingPanel.Invalidate();

                        string msg = "加载完成。";
                        if (invalid > 0) msg += $" 有 {invalid} 行被忽略(格式或数值不合法)。";
                        MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("读取文件时出错：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void drawingPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle rect = drawingPanel.ClientRectangle;
            g.Clear(Color.White);

            if (data == null || data.Count == 0)
            {
                DrawPrompt(g, rect);
                return;
            }

            DrawHistogram(g, rect);
        }

        private void drawingPanel_SizeChanged(object sender, EventArgs e)
        {
            drawingPanel.Invalidate();
        }

        private void DrawPrompt(Graphics g, Rectangle rect)
        {
            using (var f = new Font("Microsoft YaHei", 12))
            using (var br = new SolidBrush(Color.Gray))
            {
                var msg = "请添加 5 到 10 个班级后点击“绘制直方图”。";
                var size = g.MeasureString(msg, f);
                g.DrawString(msg, f, br, (rect.Width - size.Width) / 2, (rect.Height - size.Height) / 2);
            }
        }

        private void DrawHistogram(Graphics g, Rectangle rect)
        {
            int marginLeft = 60;
            int marginRight = 20;
            int marginTop = 20;
            int marginBottom = 80; // extra space for labels

            Rectangle plotArea = new Rectangle(rect.Left + marginLeft, rect.Top + marginTop, Math.Max(10, 
                rect.Width - marginLeft - marginRight), Math.Max(10, rect.Height - marginTop - marginBottom));

            // Draw axes
            using (var pen = new Pen(Color.Black, 1))
            {
                // Y axis
                g.DrawLine(pen, plotArea.Left, plotArea.Top, plotArea.Left, plotArea.Bottom);
                // X axis
                g.DrawLine(pen, plotArea.Left, plotArea.Bottom, plotArea.Right, plotArea.Bottom);
            }

            // Determine scale
            int maxVal = data.Max(k => k.Value);
            int maxScale = (int)(Math.Ceiling(maxVal / 10.0) * 10);
            if (maxScale < 100) maxScale = 100; // ensure nice top
            int minScale = 0;

            // Draw Y ticks and labels every 10
            using (var font = new Font("Microsoft YaHei", 9))
            using (var brush = new SolidBrush(Color.Black))
            {
                for (int v = minScale; v <= maxScale; v += 10)
                {
                    float y = plotArea.Bottom - (float)(v - minScale) / (maxScale - minScale) * plotArea.Height;
                    g.DrawLine(Pens.Gray, plotArea.Left - 5, y, plotArea.Left, y);
                    var s = v.ToString();
                    var sz = g.MeasureString(s, font);
                    g.DrawString(s, font, brush, plotArea.Left - 10 - sz.Width, y - sz.Height / 2);
                }
            }

            // Draw bars
            int n = data.Count;
            int gap = 12;
            float totalGap = gap * (n + 1);
            float barWidth = (plotArea.Width - totalGap) / Math.Max(1, n);
            if (barWidth < 2) barWidth = 2;

            for (int i = 0; i < n; i++)
            {
                var pair = data[i];
                float x = plotArea.Left + gap + i * (barWidth + gap);
                float heightRatio = (float)(pair.Value - minScale) / (maxScale - minScale);
                float barHeight = heightRatio * plotArea.Height;
                RectangleF barRect = new RectangleF(x, plotArea.Bottom - barHeight, barWidth, barHeight);

                Color color = barColors[i % barColors.Length];
                using (var br = new SolidBrush(color))
                {
                    g.FillRectangle(br, barRect);
                }
                using (var pen = new Pen(Color.Black))
                {
                    g.DrawRectangle(pen, barRect.X, barRect.Y, barRect.Width, barRect.Height);
                }

                // draw value above bar
                using (var font = new Font("Microsoft YaHei", 9, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    string valStr = pair.Value.ToString();
                    var sz = g.MeasureString(valStr, font);
                    float tx = barRect.X + (barRect.Width - sz.Width) / 2;
                    float ty = barRect.Y - sz.Height - 4;
                    if (ty < plotArea.Top) ty = barRect.Y + 2; // if too tight, place inside
                    g.DrawString(valStr, font, brush, tx, ty);
                }

                // draw category name below bar
                using (var font = new Font("Microsoft YaHei", 9))
                using (var brush = new SolidBrush(Color.Black))
                {
                    string name = pair.Key;
                    var sz = g.MeasureString(name, font);
                    float tx = barRect.X + (barRect.Width - sz.Width) / 2;
                    float ty = plotArea.Bottom + 6;
                    g.DrawString(name, font, brush, tx, ty);
                }
            }
        }
    }
}
