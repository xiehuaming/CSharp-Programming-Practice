using System;
using System.Windows.Forms;

namespace 学生信息展示窗体程序
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // 获取姓名
            string name = txtName.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("未输入姓名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 获取性别
            string gender = "";
            if (rbMale.Checked)
            {
                gender = "男";
            }
            else if (rbFemale.Checked)
            {
                gender = "女";
            }
            else
            {
                gender = "未知";
            }

            // 获取年级
            string grade = "";
            if (string.IsNullOrEmpty(cmbGrade.Text))
            {
                grade = "未确定";
            }
            else
            {
                grade = cmbGrade.Text;
            }

            // 检查确认框
            if (!chkConfirm.Checked)
            {
                MessageBox.Show("勾选同意以上信息入库", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 显示结果
            lblResult.Text = $"姓名：{name}，性别：{gender}，年级：{grade}";
        }
    }
}
