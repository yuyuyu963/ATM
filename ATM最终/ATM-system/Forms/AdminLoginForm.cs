// Forms/AdminLoginForm.cs
using System;
using System.Windows.Forms;

namespace ATMSimulation.Forms
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        // 管理员登录按钮
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text.Trim();
            // 实际项目中建议加密存储管理员密码，这里简化为固定密码
            if (password == "admin123")
            {
                AdminMainForm adminMainForm = new AdminMainForm();
                adminMainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("管理员密码错误", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 返回角色选择
        private void btnBack_Click(object sender, EventArgs e)
        {
            RoleSelectForm roleForm = new RoleSelectForm();
            roleForm.Show();
            this.Hide();
        }

        // 限制密码只能输入数字
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}