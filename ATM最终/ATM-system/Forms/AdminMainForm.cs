// Forms/AdminMainForm.cs
using System;
using System.Windows.Forms;

namespace ATMSimulation.Forms
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
        }

        // 开户按钮
        private void btnOpenAccount_Click(object sender, EventArgs e)
        {
            OpenAccountForm openForm = new OpenAccountForm();
            openForm.ShowDialog();
        }

        // 销户按钮
        private void btnCloseAccount_Click(object sender, EventArgs e)
        {
            CloseAccountForm closeForm = new CloseAccountForm();
            closeForm.ShowDialog();
        }

        // 返回角色选择
        private void btnBack_Click(object sender, EventArgs e)
        {
            RoleSelectForm roleForm = new RoleSelectForm();
            roleForm.Show();
            this.Hide();
        }
    }
}