namespace TrafficLightControlDemo1
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.trafficLightControl1 = new MyLibrary.TrafficLightControl();
            this.trafficLightControl2 = new MyLibrary.TrafficLightControl();
            this.SuspendLayout();
            // 
            // trafficLightControl1
            // 
            this.trafficLightControl1.BackColor = System.Drawing.Color.Transparent;
            this.trafficLightControl1.CurrentLightStatus = MyLibrary.TrafficLightControl.LightStatus.YellowLight;
            this.trafficLightControl1.DurationGreenLight = 10;
            this.trafficLightControl1.DurationRedLight = 10;
            this.trafficLightControl1.IsTimerOpened = true;
            this.trafficLightControl1.LightClosedColor = System.Drawing.Color.Black;
            this.trafficLightControl1.LightFrameColor = System.Drawing.Color.DarkGray;
            this.trafficLightControl1.Location = new System.Drawing.Point(33, 24);
            this.trafficLightControl1.Name = "trafficLightControl1";
            this.trafficLightControl1.Size = new System.Drawing.Size(94, 285);
            this.trafficLightControl1.TabIndex = 0;
            // 
            // trafficLightControl2
            // 
            this.trafficLightControl2.BackColor = System.Drawing.Color.Transparent;
            this.trafficLightControl2.CurrentLightStatus = MyLibrary.TrafficLightControl.LightStatus.RedLight;
            this.trafficLightControl2.IsTimerOpened = true;
            this.trafficLightControl2.LightClosedColor = System.Drawing.Color.Black;
            this.trafficLightControl2.LightFrameColor = System.Drawing.Color.DarkGray;
            this.trafficLightControl2.Location = new System.Drawing.Point(218, 24);
            this.trafficLightControl2.Name = "trafficLightControl2";
            this.trafficLightControl2.Size = new System.Drawing.Size(88, 285);
            this.trafficLightControl2.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(461, 375);
            this.Controls.Add(this.trafficLightControl2);
            this.Controls.Add(this.trafficLightControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private MyLibrary.TrafficLightControl trafficLightControl1;
        private MyLibrary.TrafficLightControl trafficLightControl2;

    }
}

