using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace 图像处理综合实验
{
    partial class Form1
    {
        private IContainer components = null;
        private SplitContainer panelMain;
        private Panel panelDisplay;
        private Panel panelControls;
        private PictureBox pictureBoxDisplay;
        private Button buttonSave;
        private Button buttonLoad;
        private Label labelFileName;
        private GroupBox groupBoxScale;
        private Button buttonScaleApply;
        private NumericUpDown numericUpDownScale;
        private GroupBox groupBoxResize;
        private Button buttonResizeApply;
        private NumericUpDown numericUpDownHeight;
        private NumericUpDown numericUpDownWidth;
        private GroupBox groupBoxRotate;
        private Button buttonRotate180;
        private Button buttonRotate;
        private NumericUpDown numericUpDownAngle;
        private CheckBox checkBoxExpandCanvas;
        private GroupBox groupBoxTranslate;
        private Button buttonTranslate;
        private NumericUpDown numericUpDownTranslateY;
        private NumericUpDown numericUpDownTranslateX;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelDisplay = new System.Windows.Forms.Panel();
            this.pictureBoxDisplay = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.groupBoxTranslate = new System.Windows.Forms.GroupBox();
            this.numericUpDownTranslateX = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownTranslateY = new System.Windows.Forms.NumericUpDown();
            this.buttonTranslate = new System.Windows.Forms.Button();
            this.groupBoxRotate = new System.Windows.Forms.GroupBox();
            this.numericUpDownAngle = new System.Windows.Forms.NumericUpDown();
            this.checkBoxExpandCanvas = new System.Windows.Forms.CheckBox();
            this.buttonRotate = new System.Windows.Forms.Button();
            this.buttonRotate180 = new System.Windows.Forms.Button();
            this.groupBoxResize = new System.Windows.Forms.GroupBox();
            this.numericUpDownWidth = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownHeight = new System.Windows.Forms.NumericUpDown();
            this.buttonResizeApply = new System.Windows.Forms.Button();
            this.groupBoxScale = new System.Windows.Forms.GroupBox();
            this.numericUpDownScale = new System.Windows.Forms.NumericUpDown();
            this.buttonScaleApply = new System.Windows.Forms.Button();
            this.labelSize = new System.Windows.Forms.Label();
            this.labelFileName = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.panelDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDisplay)).BeginInit();
            this.panelControls.SuspendLayout();
            this.groupBoxTranslate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTranslateX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTranslateY)).BeginInit();
            this.groupBoxRotate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAngle)).BeginInit();
            this.groupBoxResize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHeight)).BeginInit();
            this.groupBoxScale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownScale)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDisplay
            // 
            this.panelDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDisplay.AutoScroll = true;
            this.panelDisplay.Controls.Add(this.pictureBoxDisplay);
            this.panelDisplay.Location = new System.Drawing.Point(0, 0);
            this.panelDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.panelDisplay.Name = "panelDisplay";
            this.panelDisplay.Padding = new System.Windows.Forms.Padding(6);
            this.panelDisplay.Size = new System.Drawing.Size(520, 523);
            this.panelDisplay.TabIndex = 0;
            // 
            // pictureBoxDisplay
            // 
            this.pictureBoxDisplay.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBoxDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxDisplay.Location = new System.Drawing.Point(6, 6);
            this.pictureBoxDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBoxDisplay.Name = "pictureBoxDisplay";
            this.pictureBoxDisplay.Size = new System.Drawing.Size(508, 511);
            this.pictureBoxDisplay.TabIndex = 0;
            this.pictureBoxDisplay.TabStop = false;
            // 
            // panelControls
            // 
            this.panelControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControls.Controls.Add(this.groupBoxTranslate);
            this.panelControls.Controls.Add(this.groupBoxRotate);
            this.panelControls.Controls.Add(this.groupBoxResize);
            this.panelControls.Controls.Add(this.groupBoxScale);
            this.panelControls.Controls.Add(this.labelSize);
            this.panelControls.Controls.Add(this.labelFileName);
            this.panelControls.Controls.Add(this.buttonSave);
            this.panelControls.Controls.Add(this.buttonLoad);
            this.panelControls.Location = new System.Drawing.Point(524, 0);
            this.panelControls.Margin = new System.Windows.Forms.Padding(2);
            this.panelControls.Name = "panelControls";
            this.panelControls.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelControls.Size = new System.Drawing.Size(186, 523);
            this.panelControls.TabIndex = 1;
            // 
            // groupBoxTranslate
            // 
            this.groupBoxTranslate.Controls.Add(this.numericUpDownTranslateX);
            this.groupBoxTranslate.Controls.Add(this.numericUpDownTranslateY);
            this.groupBoxTranslate.Controls.Add(this.buttonTranslate);
            this.groupBoxTranslate.Location = new System.Drawing.Point(10, 345);
            this.groupBoxTranslate.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxTranslate.Name = "groupBoxTranslate";
            this.groupBoxTranslate.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxTranslate.Size = new System.Drawing.Size(160, 70);
            this.groupBoxTranslate.TabIndex = 0;
            this.groupBoxTranslate.TabStop = false;
            this.groupBoxTranslate.Text = "平移";
            // 
            // numericUpDownTranslateX
            // 
            this.numericUpDownTranslateX.Location = new System.Drawing.Point(10, 16);
            this.numericUpDownTranslateX.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownTranslateX.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownTranslateX.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.numericUpDownTranslateX.Name = "numericUpDownTranslateX";
            this.numericUpDownTranslateX.Size = new System.Drawing.Size(70, 21);
            this.numericUpDownTranslateX.TabIndex = 0;
            // 
            // numericUpDownTranslateY
            // 
            this.numericUpDownTranslateY.Location = new System.Drawing.Point(10, 40);
            this.numericUpDownTranslateY.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownTranslateY.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownTranslateY.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.numericUpDownTranslateY.Name = "numericUpDownTranslateY";
            this.numericUpDownTranslateY.Size = new System.Drawing.Size(70, 21);
            this.numericUpDownTranslateY.TabIndex = 1;
            // 
            // buttonTranslate
            // 
            this.buttonTranslate.Location = new System.Drawing.Point(95, 27);
            this.buttonTranslate.Margin = new System.Windows.Forms.Padding(2);
            this.buttonTranslate.Name = "buttonTranslate";
            this.buttonTranslate.Size = new System.Drawing.Size(50, 22);
            this.buttonTranslate.TabIndex = 2;
            this.buttonTranslate.Text = "应用";
            this.buttonTranslate.UseVisualStyleBackColor = true;
            this.buttonTranslate.Click += new System.EventHandler(this.ButtonTranslate_Click);
            // 
            // groupBoxRotate
            // 
            this.groupBoxRotate.Controls.Add(this.numericUpDownAngle);
            this.groupBoxRotate.Controls.Add(this.checkBoxExpandCanvas);
            this.groupBoxRotate.Controls.Add(this.buttonRotate);
            this.groupBoxRotate.Controls.Add(this.buttonRotate180);
            this.groupBoxRotate.Location = new System.Drawing.Point(10, 260);
            this.groupBoxRotate.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxRotate.Name = "groupBoxRotate";
            this.groupBoxRotate.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxRotate.Size = new System.Drawing.Size(160, 70);
            this.groupBoxRotate.TabIndex = 1;
            this.groupBoxRotate.TabStop = false;
            this.groupBoxRotate.Text = "旋转";
            // 
            // numericUpDownAngle
            // 
            this.numericUpDownAngle.DecimalPlaces = 1;
            this.numericUpDownAngle.Location = new System.Drawing.Point(10, 17);
            this.numericUpDownAngle.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownAngle.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.numericUpDownAngle.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.numericUpDownAngle.Name = "numericUpDownAngle";
            this.numericUpDownAngle.Size = new System.Drawing.Size(70, 21);
            this.numericUpDownAngle.TabIndex = 0;
            // 
            // checkBoxExpandCanvas
            // 
            this.checkBoxExpandCanvas.AutoSize = true;
            this.checkBoxExpandCanvas.Checked = true;
            this.checkBoxExpandCanvas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxExpandCanvas.Location = new System.Drawing.Point(10, 45);
            this.checkBoxExpandCanvas.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxExpandCanvas.Name = "checkBoxExpandCanvas";
            this.checkBoxExpandCanvas.Size = new System.Drawing.Size(84, 16);
            this.checkBoxExpandCanvas.TabIndex = 1;
            this.checkBoxExpandCanvas.Text = "画布自适应";
            // 
            // buttonRotate
            // 
            this.buttonRotate.Location = new System.Drawing.Point(95, 15);
            this.buttonRotate.Margin = new System.Windows.Forms.Padding(2);
            this.buttonRotate.Name = "buttonRotate";
            this.buttonRotate.Size = new System.Drawing.Size(50, 22);
            this.buttonRotate.TabIndex = 2;
            this.buttonRotate.Text = "应用";
            this.buttonRotate.UseVisualStyleBackColor = true;
            this.buttonRotate.Click += new System.EventHandler(this.ButtonRotate_Click);
            // 
            // buttonRotate180
            // 
            this.buttonRotate180.Location = new System.Drawing.Point(95, 40);
            this.buttonRotate180.Margin = new System.Windows.Forms.Padding(2);
            this.buttonRotate180.Name = "buttonRotate180";
            this.buttonRotate180.Size = new System.Drawing.Size(52, 22);
            this.buttonRotate180.TabIndex = 3;
            this.buttonRotate180.Text = "转180°";
            this.buttonRotate180.UseVisualStyleBackColor = true;
            this.buttonRotate180.Click += new System.EventHandler(this.ButtonRotate180_Click);
            // 
            // groupBoxResize
            // 
            this.groupBoxResize.Controls.Add(this.numericUpDownWidth);
            this.groupBoxResize.Controls.Add(this.numericUpDownHeight);
            this.groupBoxResize.Controls.Add(this.buttonResizeApply);
            this.groupBoxResize.Location = new System.Drawing.Point(10, 175);
            this.groupBoxResize.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxResize.Name = "groupBoxResize";
            this.groupBoxResize.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxResize.Size = new System.Drawing.Size(160, 70);
            this.groupBoxResize.TabIndex = 2;
            this.groupBoxResize.TabStop = false;
            this.groupBoxResize.Text = "按尺寸拉伸";
            // 
            // numericUpDownWidth
            // 
            this.numericUpDownWidth.Location = new System.Drawing.Point(10, 18);
            this.numericUpDownWidth.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownWidth.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownWidth.Name = "numericUpDownWidth";
            this.numericUpDownWidth.Size = new System.Drawing.Size(60, 21);
            this.numericUpDownWidth.TabIndex = 0;
            // 
            // numericUpDownHeight
            // 
            this.numericUpDownHeight.Location = new System.Drawing.Point(10, 44);
            this.numericUpDownHeight.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownHeight.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownHeight.Name = "numericUpDownHeight";
            this.numericUpDownHeight.Size = new System.Drawing.Size(60, 21);
            this.numericUpDownHeight.TabIndex = 1;
            // 
            // buttonResizeApply
            // 
            this.buttonResizeApply.Location = new System.Drawing.Point(95, 26);
            this.buttonResizeApply.Margin = new System.Windows.Forms.Padding(2);
            this.buttonResizeApply.Name = "buttonResizeApply";
            this.buttonResizeApply.Size = new System.Drawing.Size(50, 22);
            this.buttonResizeApply.TabIndex = 3;
            this.buttonResizeApply.Text = "应用";
            this.buttonResizeApply.UseVisualStyleBackColor = true;
            this.buttonResizeApply.Click += new System.EventHandler(this.ButtonResizeApply_Click);
            // 
            // groupBoxScale
            // 
            this.groupBoxScale.Controls.Add(this.numericUpDownScale);
            this.groupBoxScale.Controls.Add(this.buttonScaleApply);
            this.groupBoxScale.Location = new System.Drawing.Point(10, 90);
            this.groupBoxScale.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxScale.Name = "groupBoxScale";
            this.groupBoxScale.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxScale.Size = new System.Drawing.Size(160, 70);
            this.groupBoxScale.TabIndex = 3;
            this.groupBoxScale.TabStop = false;
            this.groupBoxScale.Text = "按比例缩放";
            // 
            // numericUpDownScale
            // 
            this.numericUpDownScale.DecimalPlaces = 2;
            this.numericUpDownScale.Location = new System.Drawing.Point(10, 31);
            this.numericUpDownScale.Margin = new System.Windows.Forms.Padding(2);
            this.numericUpDownScale.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDownScale.Name = "numericUpDownScale";
            this.numericUpDownScale.Size = new System.Drawing.Size(70, 21);
            this.numericUpDownScale.TabIndex = 0;
            this.numericUpDownScale.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // buttonScaleApply
            // 
            this.buttonScaleApply.Location = new System.Drawing.Point(95, 29);
            this.buttonScaleApply.Margin = new System.Windows.Forms.Padding(2);
            this.buttonScaleApply.Name = "buttonScaleApply";
            this.buttonScaleApply.Size = new System.Drawing.Size(50, 22);
            this.buttonScaleApply.TabIndex = 2;
            this.buttonScaleApply.Text = "应用";
            this.buttonScaleApply.UseVisualStyleBackColor = true;
            this.buttonScaleApply.Click += new System.EventHandler(this.ButtonScaleApply_Click);
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Location = new System.Drawing.Point(10, 70);
            this.labelSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(11, 12);
            this.labelSize.TabIndex = 4;
            this.labelSize.Text = "-";
            // 
            // labelFileName
            // 
            this.labelFileName.AutoSize = true;
            this.labelFileName.Location = new System.Drawing.Point(10, 50);
            this.labelFileName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelFileName.Name = "labelFileName";
            this.labelFileName.Size = new System.Drawing.Size(53, 12);
            this.labelFileName.TabIndex = 5;
            this.labelFileName.Text = "(未加载)";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(95, 18);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 22);
            this.buttonSave.TabIndex = 6;
            this.buttonSave.Text = "保存图像";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.ButtonSave_Click);
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(10, 18);
            this.buttonLoad.Margin = new System.Windows.Forms.Padding(2);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(80, 22);
            this.buttonLoad.TabIndex = 7;
            this.buttonLoad.Text = "加载图像";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.ButtonLoad_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 523);
            this.Controls.Add(this.panelDisplay);
            this.Controls.Add(this.panelControls);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(558, 419);
            this.Name = "Form1";
            this.Text = "图像处理综合实验";
            this.panelDisplay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxDisplay)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.groupBoxTranslate.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTranslateX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTranslateY)).EndInit();
            this.groupBoxRotate.ResumeLayout(false);
            this.groupBoxRotate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAngle)).EndInit();
            this.groupBoxResize.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHeight)).EndInit();
            this.groupBoxScale.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownScale)).EndInit();
            this.ResumeLayout(false);
        }

        private Label labelSize;
    }
}
