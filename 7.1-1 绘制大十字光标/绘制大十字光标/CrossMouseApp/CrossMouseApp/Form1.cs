using System.Drawing;
using System.Windows.Forms;

namespace CrossMouseApp
{
    public partial class Form1 : Form
    {
        private int mX = -1;
        private int mY = -1;
        
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if ( mX >= 0 && mY >= 0 )
            {
                this.DrawCross(e.Graphics, mX, mY);
            }
            
        }
        // 在鼠标移动事件中获取鼠标位置，并刷新窗体以触发重绘
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            mX = e.X;
            mY = e.Y;

            this.Refresh();
        }

        private void DrawCross(Graphics myGraph, int x, int y)
        {
            // 设置绘图单位为像素
            myGraph.PageUnit = GraphicsUnit.Pixel;
            // 设置蓝色画笔，宽度为1
            Pen myPen = new Pen(Color.Blue, 1);
            // 绘制水平线
            myGraph.DrawLine(myPen, new Point(0, y), new Point(this.ClientSize.Width, y));
            // 绘制垂直线
            myGraph.DrawLine(myPen, new Point(x, 0), new Point(x, this.ClientSize.Height));

        }
    }
}
