using System;
using System.Drawing;
using System.Windows.Forms;

namespace 学生信息展示窗体程序
{
    partial class Form1
    {
        private Label lblName;
        private TextBox txtName;

        private GroupBox gbGender;
        private RadioButton rbMale;
        private RadioButton rbFemale;

        private Label lblGrade;
        private ComboBox cmbGrade;

        private CheckBox chkConfirm;

        private Button btnShow;

        private Label lblResult;

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.gbGender = new System.Windows.Forms.GroupBox();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.lblGrade = new System.Windows.Forms.Label();
            this.cmbGrade = new System.Windows.Forms.ComboBox();
            this.chkConfirm = new System.Windows.Forms.CheckBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.gbGender.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(30, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(140, 34);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "姓名：";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(176, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(295, 21);
            this.txtName.TabIndex = 1;
            // 
            // gbGender
            // 
            this.gbGender.Controls.Add(this.rbMale);
            this.gbGender.Controls.Add(this.rbFemale);
            this.gbGender.Location = new System.Drawing.Point(30, 97);
            this.gbGender.Name = "gbGender";
            this.gbGender.Size = new System.Drawing.Size(441, 88);
            this.gbGender.TabIndex = 2;
            this.gbGender.TabStop = false;
            this.gbGender.Text = "性别";
            // 
            // rbMale
            // 
            this.rbMale.Location = new System.Drawing.Point(91, 25);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(88, 53);
            this.rbMale.TabIndex = 0;
            this.rbMale.Text = "男";
            // 
            // rbFemale
            // 
            this.rbFemale.Location = new System.Drawing.Point(256, 30);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(86, 43);
            this.rbFemale.TabIndex = 1;
            this.rbFemale.Text = "女";
            // 
            // lblGrade
            // 
            this.lblGrade.Location = new System.Drawing.Point(26, 213);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(140, 34);
            this.lblGrade.TabIndex = 3;
            this.lblGrade.Text = "年级：";
            // 
            // cmbGrade
            // 
            this.cmbGrade.Items.AddRange(new object[] {
            "大一",
            "大二",
            "大三",
            "大四"});
            this.cmbGrade.Location = new System.Drawing.Point(172, 213);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(295, 20);
            this.cmbGrade.TabIndex = 4;
            // 
            // chkConfirm
            // 
            this.chkConfirm.Location = new System.Drawing.Point(34, 278);
            this.chkConfirm.Name = "chkConfirm";
            this.chkConfirm.Size = new System.Drawing.Size(437, 38);
            this.chkConfirm.TabIndex = 5;
            this.chkConfirm.Text = "同意以上信息入库";
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(172, 338);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(200, 30);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "录入";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // lblResult
            // 
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(30, 399);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(437, 26);
            this.lblResult.TabIndex = 7;
            this.lblResult.Text = "（信息显示标签）";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(532, 466);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.gbGender);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.chkConfirm);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblResult);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "学生信息";
            this.gbGender.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

