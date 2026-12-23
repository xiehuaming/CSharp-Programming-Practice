using System.Drawing;
using System.Drawing.Drawing2D;

namespace CardiogramApp
{
    /// <summary>
    /// Coordinate类可提供静态方法（GetCoordinate）
    /// 将传入的绘图对象坐标中心转换到矩形的中心（Rectangle），
    /// 然后绘制蓝色的坐标系坐标轴。
    /// </summary>
    class Coordinate
    {
        // 避免实例化该类
        private Coordinate()
        {

        }
        // 获取数学x坐标 
        public static float GetX(float x)
        {
            return x;
        }
        // 获取数学y坐标
        public static float GetY(float y)
        {
            return -y;
        }
        // 获取数学坐标轴 
        public static Graphics GetCoordinate(Graphics g, GraphicsUnit unit, Rectangle rect)
        {
            //度量单位
            g.PageUnit = unit;

            //x轴正方向坐标轴长度
            int halfWidth = rect.Width /2;
            //y轴正方向坐标轴长度
            int halfHeight = rect.Height/2;
            
            AdjustableArrowCap arrow = new AdjustableArrowCap(8, 8, false);
            //宽度为0.5毫米的蓝色画笔
            Pen myPen = new Pen(Color.Blue, 1);
            myPen.CustomEndCap = arrow;

            //确定坐标原点
            g.TranslateTransform(rect.X + halfWidth,  rect.Y + halfHeight );

            //画横坐标轴
            g.DrawLine(myPen, Coordinate.GetX(-halfWidth), 0, Coordinate.GetX(halfWidth - 8), 0);
            
            //画纵坐标轴
            g.DrawLine(myPen, 0, Coordinate.GetY(-halfHeight), 0, Coordinate.GetY(halfHeight));

            //画刻度
            Pen myPen1 = new Pen(Color.Blue, 1);
            
            for (int i = -halfWidth/20; i <= halfWidth/20; i++)
            {
                g.DrawLine(myPen1, i * 20, -(1 + myPen.Width), i * 20, 1);
            }

            for (int i = -halfHeight / 20; i <= halfHeight / 20; i++)
            {
                g.DrawLine(myPen1, -1, i * 20, 1 + myPen.Width, i * 20);
            }

            return g;
        }

    }
}
