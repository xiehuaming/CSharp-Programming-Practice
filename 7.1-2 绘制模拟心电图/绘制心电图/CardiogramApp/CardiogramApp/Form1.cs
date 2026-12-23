using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CardiogramApp
{
    public partial class Form1 : Form
    {
        private List<double> doubleArray = null;

        // 创建有100个随机数的数组，范围在-0.5到0.5之间
        private List<double> CreateRandomArray()
        {
            Random r = new Random();

            List<double> array = new List<double>(100);

            for (int i = 0; i < 100; i++)
            {
                array.Add( r.NextDouble() - 0.5);
            }

            return array;
        }

        // 创建有100个点的数组, x坐标为-500到500之间，y坐标为-0.5到0.5之间
        private List<Point> CreateRandomPointArray(int width, int height)
        {
            if (doubleArray == null || doubleArray.Count < 3)
                return null;

            List<Point> pts = new List<Point>(doubleArray.Count);

            for (int i = 0; i < doubleArray.Count; i++)
            {
                // x坐标为 -0.5*width 到 0.5*width，y坐标为 -0.5*height 到 0.5*height 之间
                Point pt = new Point( (i- doubleArray.Count/2)*width/doubleArray.Count,
                    (int)(doubleArray[i] * height));
                pts.Add(pt);
            }

            return pts;
        }
        
        public Form1()
        {
            InitializeComponent();
            doubleArray = CreateRandomArray();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = Coordinate.GetCoordinate(e.Graphics, GraphicsUnit.Pixel, panel1.ClientRectangle);
            Pen redPen = new Pen(Color.Red, 2);
            // 根据panel控制窗口大小绘制曲线
            g.DrawLines(redPen, CreateRandomPointArray(panel1.Width, panel1.Height).ToArray());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            doubleArray.RemoveAt(0);
            Random r = new Random();
            doubleArray.Add(r.NextDouble() - 0.5);
            panel1.Refresh();
        }

    }
}
