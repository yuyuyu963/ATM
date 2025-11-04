// Forms/CloseAccountForm.cs
using ATMSimulation.Services;
using System;
using System.Windows.Forms;

namespace ATMSimulation.Forms
{
    public partial class CloseAccountForm : Form
    {
        private DataService dataService = new DataService();

        public CloseAccountForm()
        {
            InitializeComponent();
        }

        // 确认销户
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string cardNumber = txtCardNumber.Text.Trim();
            if (string.IsNullOrEmpty(cardNumber))
            {
                MessageBox.Show("请输入卡号", "提示");
                return;
            }

            var account = dataService.GetAccount(cardNumber);
            if (account == null)
            {
                MessageBox.Show("卡号不存在", "错误");
                return;
            }

            // 确认对话框
            DialogResult result = MessageBox.Show("是否确定销户？", "警告",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                dataService.DeleteAccount(cardNumber); // 调用DataService删除账户
                MessageBox.Show("销户成功", "成功");
                this.Close();
            }
        }

        // 取消按钮
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 限制卡号只能输入数字
        private void txtCardNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}