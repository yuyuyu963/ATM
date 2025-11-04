// Forms/RoleSelectForm.Designer.cs
using System;
using System.Windows.Forms;

namespace ATMSimulation.Forms
{
    partial class RoleSelectForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnUserLogin;
        private Button btnAdminLogin;
        private Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnUserLogin = new Button();
            this.btnAdminLogin = new Button();
            this.btnExit = new Button();
            this.SuspendLayout();

            // 按钮：用户登录
            this.btnUserLogin.Text = "用户登录";
            this.btnUserLogin.Size = new System.Drawing.Size(150, 50);
            this.btnUserLogin.Location = new System.Drawing.Point(100, 50);
            this.btnUserLogin.Click += new EventHandler(btnUserLogin_Click);

            // 按钮：管理员登录
            this.btnAdminLogin.Text = "管理员登录";
            this.btnAdminLogin.Size = new System.Drawing.Size(150, 50);
            this.btnAdminLogin.Location = new System.Drawing.Point(100, 120);
            this.btnAdminLogin.Click += new EventHandler(btnAdminLogin_Click);

            // 按钮：退出
            this.btnExit.Text = "退出系统";
            this.btnExit.Size = new System.Drawing.Size(150, 50);
            this.btnExit.Location = new System.Drawing.Point(100, 190);
            this.btnExit.Click += new EventHandler(btnExit_Click);

            // 窗体设置
            this.ClientSize = new System.Drawing.Size(350, 300);
            this.Controls.Add(btnUserLogin);
            this.Controls.Add(btnAdminLogin);
            this.Controls.Add(btnExit);
            this.Text = "选择登录角色";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.ResumeLayout(false);
        }
    }
}