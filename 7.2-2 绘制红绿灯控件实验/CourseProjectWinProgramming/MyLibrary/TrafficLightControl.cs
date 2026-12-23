using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace MyLibrary
{
    public partial class TrafficLightControl : UserControl
    {
        public TrafficLightControl()
        {
            InitializeComponent();

            this.BackColor = Color.Transparent;

        }

        /// <summary>
        /// 红绿灯的当前状态
        /// </summary>
        public enum LightStatus
        {
            RedLight,
            GreenLight,
            YellowLight,
            LightClosed
        }

        /// <summary>
        /// 红灯持续的时间
        /// </summary>
        private int durationRedLight = 30;
        [DefaultValue(30)]
        [Description("红灯持续的时间"), Category("数据")]
        public int DurationRedLight
        {
            get { return durationRedLight; }
            set
            {
                if (value > 0)
                {
                    durationRedLight = value;
                }
                else
                {
                    durationRedLight = 30;
                }
            }
        }

        /// <summary>
        /// 绿灯持续的时间
        /// </summary>
        private int durationGreenLight = 30;
        [DefaultValue(30)]
        [Description("绿灯持续的时间"), Category("数据")]
        public int DurationGreenLight
        {
            get { return durationGreenLight; }
            set
            {
                if (value > 0)
                {
                    durationGreenLight = value;
                }
                else
                {
                    durationGreenLight = 30;
                }
            }
        }

        /// <summary>
        /// 黄绿持续的时间
        /// </summary>
        private int durationYellowLight = 3;
        [DefaultValue(3)]
        [Description("黄绿持续的时间"), Category("数据")]
        public int DurationYellowLight
        {
            get { return durationYellowLight; }
            set
            {
                if (value > 0)
                {
                    durationYellowLight = value;
                }
                else
                {
                    durationYellowLight = 3;
                }
            }
        }

        /// <summary>
        /// 当前灯的状态
        /// </summary>
        private LightStatus currentLightStatus = LightStatus.LightClosed;
        [DefaultValue(LightStatus.LightClosed)]
        public LightStatus CurrentLightStatus
        {
            get { return currentLightStatus; }
            set 
            {
                currentLightStatus = value; 
                currentLightDuration = 0;
                this.Refresh();
            }
        }

        /// <summary>
        /// 当前颜色的灯已经持续的时间
        /// </summary>
        private int currentLightDuration = 0;
        public int CurrentLightDuration
        {
            get { return currentLightDuration; }
        }


        private int frameArcWidth = 15;
        [DefaultValue(15)]
        [Description("灯底座的宽度，仅用于圆角矩形按钮"), Category("外观")]
        public int FrameArcWidth
        {
            get { return frameArcWidth; }
            set { frameArcWidth = value; this.Refresh(); }
        }

        private Color lightFrameColor = Color.DarkGray;
        [Description("灯框颜色"), Category("外观")]
        [Browsable(true)]
        public Color LightFrameColor
        {
            get { return lightFrameColor; }
            set { lightFrameColor = value; this.Refresh(); }
        }

        private Color lightClosedColor = Color.Black;
        [Description("关灯后的颜色"), Category("外观")]
        [Browsable(true)]
        public Color LightClosedColor
        {
            get { return lightClosedColor; }
            set { lightClosedColor = value; this.Refresh(); }
        }

        private bool isTimerOpened = false;
        [Description("是否打开灯"), Category("数据")]
        [Browsable(true)]
        public bool IsTimerOpened
        {
            get { return isTimerOpened; }
            set 
            {
                isTimerOpened = value;
                if (isTimerOpened)
                {
                    if (CurrentLightStatus == LightStatus.LightClosed)
                    {
                        // 如果原来灯是关闭状态，则显示红灯
                        CurrentLightStatus = LightStatus.RedLight;
                    }

                    this.timer1.Start();
                }
                else
                {
                    this.timer1.Stop();
                }
            }
        }


        private void TrafficLightControl_Paint(object sender, PaintEventArgs e)
        {
            DrawVerticalFrame(e.Graphics);
            if ( CurrentLightStatus == LightStatus.RedLight)
            {
                DrawVerticalLightRed(e.Graphics);
            }
            else if ( CurrentLightStatus == LightStatus.YellowLight)
            {
                DrawVerticalLightYellow(e.Graphics);
            }
            else if (CurrentLightStatus == LightStatus.GreenLight)
            {
                DrawVerticalLightGreen(e.Graphics);
            }
            else
            {
                DrawVerticalLightClosed(e.Graphics);
            }
        }


        private void DrawVerticalFrame(Graphics gc)
        {
            
            GraphicsPath path = new GraphicsPath();

            Rectangle rect = this.ClientRectangle;
            //frameArcWidth = (int)(rect.Width / 3.0);
            Rectangle rect1 = new Rectangle(rect.X, rect.Y + frameArcWidth, rect.Width, rect.Height - frameArcWidth * 2);

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, rect.Width, frameArcWidth * 2, 0, -180);
            path.AddRectangle(rect1);
            path.AddArc(rect.X, rect.Height - frameArcWidth * 2, rect.Width, frameArcWidth * 2, 0, 180);
            path.CloseFigure();

            Region region = new Region(path);
            SolidBrush sb = new SolidBrush(LightFrameColor);
            gc.FillRegion(sb, region);

            this.Region = region;
        }


        private void DrawVerticalLightGreen(Graphics gc)
        {

            Rectangle rect = this.ClientRectangle;

            Rectangle rect1 = new Rectangle(rect.X, rect.Y + frameArcWidth, rect.Width, rect.Height - frameArcWidth * 2);

            int R = (int)(rect1.Height / 6.0);

            Point centerPoint1 = new Point(rect1.X + rect1.Width/2 , rect1.Y + R );
            DrawClosedLight(gc, centerPoint1, R);

            Point centerPoint2 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 3*R);
            DrawClosedLight(gc, centerPoint2, R);

            Point centerPoint3 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 5*R);
            DrawColorLight(gc, centerPoint3, R, Color.Green);

        }

        private void DrawVerticalLightYellow(Graphics gc)
        {
            Rectangle rect = this.ClientRectangle;

            Rectangle rect1 = new Rectangle(rect.X, rect.Y + frameArcWidth, rect.Width, rect.Height - frameArcWidth * 2);

            int R = (int)(rect1.Height / 6.0);

            Point centerPoint1 = new Point(rect1.X + rect1.Width / 2, rect1.Y + R);
            DrawClosedLight(gc, centerPoint1, R);

            Point centerPoint2 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 3 * R);
            DrawColorLight(gc, centerPoint2, R, Color.Yellow);

            Point centerPoint3 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 5 * R);
            DrawClosedLight(gc, centerPoint3, R);

        }

        private void DrawVerticalLightRed(Graphics gc)
        {
            Rectangle rect = this.ClientRectangle;

            Rectangle rect1 = new Rectangle(rect.X, rect.Y + frameArcWidth, rect.Width, rect.Height - frameArcWidth * 2);

            int R = (int)(rect1.Height / 6.0);

            Point centerPoint1 = new Point(rect1.X + rect1.Width / 2, rect1.Y + R);
            DrawColorLight(gc, centerPoint1, R, Color.Red);

            Point centerPoint2 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 3 * R);
            DrawClosedLight(gc, centerPoint2, R);

            Point centerPoint3 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 5 * R);
            DrawClosedLight(gc, centerPoint3, R);

        }

        private void DrawVerticalLightClosed(Graphics gc)
        {
            Rectangle rect = this.ClientRectangle;

            Rectangle rect1 = new Rectangle(rect.X, rect.Y + frameArcWidth, rect.Width, rect.Height - frameArcWidth * 2);

            int R = (int)(rect1.Height / 6.0);

            Point centerPoint1 = new Point(rect1.X + rect1.Width / 2, rect1.Y + R);
            DrawClosedLight(gc, centerPoint1, R);

            Point centerPoint2 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 3 * R);
            DrawClosedLight(gc, centerPoint2, R);

            Point centerPoint3 = new Point(rect1.X + rect1.Width / 2, rect1.Y + 5 * R);
            DrawClosedLight(gc, centerPoint3, R);

        }


        private void DrawClosedLight(Graphics gc, Point centerPoint, int r)
        {
            SolidBrush brush = new SolidBrush(LightClosedColor);
            gc.FillEllipse(brush, centerPoint.X - r, centerPoint.Y - r, 2 * r, 2 * r);
        }


        private void DrawColorLight(Graphics gc, Point centerPoint, int r, Color color)
        {

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(centerPoint.X - r, centerPoint.Y - r, 2 * r, 2 * r);

            PathGradientBrush brush = new PathGradientBrush(path);
            //指定路径中心点
            brush.CenterPoint = centerPoint;
            //指定路径中心点的颜色
            brush.CenterColor = Color.White;
            //Color类型的数组指定与路径上每个顶点对应的颜色
            brush.SurroundColors = new Color[] { color };

            gc.FillEllipse(brush, centerPoint.X - r, centerPoint.Y - r, 2 * r, 2 * r);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if ( CurrentLightStatus == LightStatus.RedLight )
            {
                if (CurrentLightDuration > DurationRedLight)
                {
                    // 变灯
                    CurrentLightStatus = LightStatus.GreenLight;
                }
            }
            else if (CurrentLightStatus == LightStatus.YellowLight)
            {
                if (CurrentLightDuration > DurationYellowLight)
                {
                    // 变灯
                    CurrentLightStatus = LightStatus.RedLight;
                }
            }
            else if (CurrentLightStatus == LightStatus.GreenLight)
            {
                if (CurrentLightDuration > DurationGreenLight)
                {
                    // 变灯
                    CurrentLightStatus = LightStatus.YellowLight;
                }
            }

            currentLightDuration++;
            if (currentLightDuration <= 1)
            {
                this.Refresh();
            }
        }


        //private void DrawText(Graphics gc, string sText)
        //{
        //    SizeF textSize = gc.MeasureString(sText, this.Font);
        //    float x = (this.Width - textSize.Width) / 2;
        //    float y = (this.Height - textSize.Height) / 2;
        //    gc.DrawString(sText, this.Font, new SolidBrush(this.textColor), x, y);
        //}


    }
}
