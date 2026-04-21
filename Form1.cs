using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MidExam
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddInterest_Click(object sender, EventArgs e)
        {
            string newInterest = txtNewInterest.Text.Trim();
            if (!string.IsNullOrEmpty(newInterest))
            {
                if (!clbInterests.Items.Contains(newInterest))
                {
                    clbInterests.Items.Add(newInterest, true);
                    txtNewInterest.Clear();
                }
                else
                {
                    MessageBox.Show("該興趣已經存在囉！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("姓名輸入不完整！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("請選擇性別！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clbInterests.CheckedItems.Count == 0)
            {
                MessageBox.Show("請至少選擇一項興趣！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbNationality.SelectedIndex == -1)
            {
                MessageBox.Show("請選擇國籍！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("通訊地址輸入不完整！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("電話號碼輸入不完整！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("電子郵件輸入不完整！", "資料錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string gender = rbMale.Checked ? "男" : "女";
            string birthDate = dtpBirth.Value.ToString("yyyy/MM/dd");
            string hireDate = dtpHire.Value.ToString("yyyy/MM/dd");

            List<string> selectedInterests = new List<string>();
            foreach (var item in clbInterests.CheckedItems)
            {
                selectedInterests.Add(item.ToString());
            }
            string interests = selectedInterests.Count > 0 ? string.Join(", ", selectedInterests) : "無";

            string nationality = cmbNationality.SelectedItem.ToString();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string remarks = string.IsNullOrWhiteSpace(txtRemarks.Text) ? "無" : txtRemarks.Text.Trim();

            string outputText = $"姓名: {name}\r\n" +
                                $"性別: {gender}\r\n" +
                                $"出生年月日: {birthDate}\r\n" +
                                $"入職日期: {hireDate}\r\n" +
                                $"興趣: {interests}\r\n" +
                                $"國籍: {nationality}\r\n" +
                                $"通訊地址: {address}\r\n" +
                                $"電話號碼: {phone}\r\n" +
                                $"電子郵件: {email}\r\n" +
                                $"備註:\r\n{remarks}\r\n";

            txtOutput.Text = outputText;
        }
    }
}
