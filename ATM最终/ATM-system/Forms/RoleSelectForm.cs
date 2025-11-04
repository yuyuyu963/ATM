// Forms/RoleSelectForm.cs
using System;
using System.Windows.Forms;


namespace ATMSimulation.Forms
{
    public partial class RoleSelectForm : Form
    {
        public RoleSelectForm()
        {
            InitializeComponent();
        }

        // 用户登录按钮点击事件
        private void btnUserLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        // 管理员登录按钮点击事件
        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            AdminLoginForm adminLoginForm = new AdminLoginForm();
            adminLoginForm.Show();
            this.Hide();
        }

        // 退出系统按钮点击事件
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}