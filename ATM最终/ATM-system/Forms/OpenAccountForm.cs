using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BankManagementSystem
{
    public partial class OpenAccountForm : Form
    {
        // 构造函数
        public OpenAccountForm()
        {
            InitializeComponent();
            // 初始化账户类型下拉框
            cmbAccountType.Items.AddRange(new object[] { "活期储蓄账户", "定期储蓄账户", "信用卡账户" });
            cmbAccountType.SelectedIndex = 0; // 默认选择第一个

            // 初始化初始金额最小值
            numInitialAmount.Minimum = 0;
            numInitialAmount.DecimalPlaces = 2;
            numInitialAmount.Increment = 100;
        }

        // 确认按钮点击事件
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 输入验证
            if (!ValidateInput())
                return;

            // 收集输入信息（实际应用中可保存到数据库）
            string name = txtName.Text.Trim();
            string idCard = txtIdCard.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string accountType = cmbAccountType.Text;
            decimal initialAmount = numInitialAmount.Value;

            // 显示成功信息
            MessageBox.Show(
                $"开户成功！\n\n姓名：{name}\n身份证号：{idCard}\n账户类型：{accountType}\n初始金额：{initialAmount:C}",
                "成功",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // 关闭表单（实际应用中可根据需求选择是否关闭）
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // 取消按钮点击事件
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 输入验证方法
        private bool ValidateInput()
        {
            // 验证姓名
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入姓名", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            // 验证身份证号（简单验证18位）
            if (!Regex.IsMatch(txtIdCard.Text.Trim(), @"^\d{18}$"))
            {
                MessageBox.Show("请输入有效的18位身份证号", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIdCard.Focus();
                return false;
            }

            // 验证手机号（简单验证11位数字）
            if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^\d{11}$"))
            {
                MessageBox.Show("请输入有效的11位手机号", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
                return false;
            }

            // 验证初始金额
            if (numInitialAmount.Value <= 0)
            {
                MessageBox.Show("初始金额必须大于0", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numInitialAmount.Focus();
                return false;
            }

            return true;
        }

        // 身份证号文本框按键限制（只允许数字）
        private void txtIdCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true; // 禁止输入非数字字符
        }

        // 手机号文本框按键限制（只允许数字）
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true; // 禁止输入非数字字符
        }
    }
}