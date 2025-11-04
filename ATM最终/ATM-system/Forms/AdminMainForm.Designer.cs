// Forms/AdminMainForm.Designer.cs
using System;
using System.Windows.Forms;

namespace ATMSimulation.Forms
{
    partial class AdminMainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnOpenAccount;
        private Button btnCloseAccount;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnOpenAccount = new Button();
            this.btnCloseAccount = new Button();
            this.btnBack = new Button();
            this.SuspendLayout();

            // 按钮：开户
            this.btnOpenAccount.Text = "申请帐户";
            this.btnOpenAccount.Size = new System.Drawing.Size(150, 50);
            this.btnOpenAccount.Location = new System.Drawing.Point(100, 50);
            this.btnOpenAccount.Click += new EventHandler(btnOpenAccount_Click);

            // 按钮：销户
            this.btnCloseAccount.Text = "注销账户";
            this.btnCloseAccount.Size = new System.Drawing.Size(150, 50);
            this.btnCloseAccount.Location = new System.Drawing.Point(100, 120);
            this.btnCloseAccount.Click += new EventHandler(btnCloseAccount_Click);

            // 按钮：返回
            this.btnBack.Text = "返回";
            this.btnBack.Size = new System.Drawing.Size(150, 50);
            this.btnBack.Location = new System.Drawing.Point(100, 190);
            this.btnBack.Click += new EventHandler(btnBack_Click);

            // 窗体设置
            this.ClientSize = new System.Drawing.Size(350, 300);
            this.Controls.Add(btnOpenAccount);
            this.Controls.Add(btnCloseAccount);
            this.Controls.Add(btnBack);
            this.Text = "管理员操作";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.ResumeLayout(false);
        }
    }
}