namespace MidExam
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.pnlGender = new System.Windows.Forms.Panel();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.lblHire = new System.Windows.Forms.Label();
            this.dtpHire = new System.Windows.Forms.DateTimePicker();
            this.lblInterests = new System.Windows.Forms.Label();
            this.clbInterests = new System.Windows.Forms.CheckedListBox();
            this.txtNewInterest = new System.Windows.Forms.TextBox();
            this.btnAddInterest = new System.Windows.Forms.Button();
            this.lblNationality = new System.Windows.Forms.Label();
            this.cmbNationality = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.pnlGender.SuspendLayout();
            this.SuspendLayout();
            
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(43, 19);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "姓名:";

            this.txtName.Location = new System.Drawing.Point(130, 27);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 27);
            this.txtName.TabIndex = 1;

            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(30, 70);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(43, 19);
            this.lblGender.TabIndex = 2;
            this.lblGender.Text = "性別:";

            this.pnlGender.Controls.Add(this.rbFemale);
            this.pnlGender.Controls.Add(this.rbMale);
            this.pnlGender.Location = new System.Drawing.Point(130, 65);
            this.pnlGender.Name = "pnlGender";
            this.pnlGender.Size = new System.Drawing.Size(150, 30);
            this.pnlGender.TabIndex = 3;

            this.rbMale.AutoSize = true;
            this.rbMale.Location = new System.Drawing.Point(3, 3);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(42, 23);
            this.rbMale.TabIndex = 0;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "男";
            this.rbMale.UseVisualStyleBackColor = true;

            this.rbFemale.AutoSize = true;
            this.rbFemale.Location = new System.Drawing.Point(60, 3);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(42, 23);
            this.rbFemale.TabIndex = 1;
            this.rbFemale.TabStop = true;
            this.rbFemale.Text = "女";
            this.rbFemale.UseVisualStyleBackColor = true;

            this.lblBirth.AutoSize = true;
            this.lblBirth.Location = new System.Drawing.Point(30, 110);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(88, 19);
            this.lblBirth.TabIndex = 4;
            this.lblBirth.Text = "出生年月日:";

            this.dtpBirth.Location = new System.Drawing.Point(130, 105);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(300, 27);
            this.dtpBirth.TabIndex = 5;

            this.lblHire.AutoSize = true;
            this.lblHire.Location = new System.Drawing.Point(30, 150);
            this.lblHire.Name = "lblHire";
            this.lblHire.Size = new System.Drawing.Size(73, 19);
            this.lblHire.TabIndex = 6;
            this.lblHire.Text = "入職日期:";

            this.dtpHire.Location = new System.Drawing.Point(130, 145);
            this.dtpHire.Name = "dtpHire";
            this.dtpHire.Size = new System.Drawing.Size(300, 27);
            this.dtpHire.TabIndex = 7;

            this.lblInterests.AutoSize = true;
            this.lblInterests.Location = new System.Drawing.Point(30, 190);
            this.lblInterests.Name = "lblInterests";
            this.lblInterests.Size = new System.Drawing.Size(43, 19);
            this.lblInterests.TabIndex = 8;
            this.lblInterests.Text = "興趣:";

            this.clbInterests.FormattingEnabled = true;
            this.clbInterests.Items.AddRange(new object[] {
            "打球",
            "上網",
            "打遊戲"});
            this.clbInterests.Location = new System.Drawing.Point(130, 190);
            this.clbInterests.Name = "clbInterests";
            this.clbInterests.Size = new System.Drawing.Size(300, 110);
            this.clbInterests.TabIndex = 9;

            this.txtNewInterest.Location = new System.Drawing.Point(130, 310);
            this.txtNewInterest.Name = "txtNewInterest";
            this.txtNewInterest.Size = new System.Drawing.Size(210, 27);
            this.txtNewInterest.TabIndex = 10;

            this.btnAddInterest.Location = new System.Drawing.Point(350, 310);
            this.btnAddInterest.Name = "btnAddInterest";
            this.btnAddInterest.Size = new System.Drawing.Size(80, 27);
            this.btnAddInterest.TabIndex = 11;
            this.btnAddInterest.Text = "新增興趣";
            this.btnAddInterest.UseVisualStyleBackColor = true;
            this.btnAddInterest.Click += new System.EventHandler(this.btnAddInterest_Click);

            this.lblNationality.AutoSize = true;
            this.lblNationality.Location = new System.Drawing.Point(30, 350);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(43, 19);
            this.lblNationality.TabIndex = 12;
            this.lblNationality.Text = "國籍:";

            this.cmbNationality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNationality.FormattingEnabled = true;
            this.cmbNationality.Items.AddRange(new object[] {
            "本國籍",
            "外國籍"});
            this.cmbNationality.Location = new System.Drawing.Point(130, 347);
            this.cmbNationality.Name = "cmbNationality";
            this.cmbNationality.Size = new System.Drawing.Size(300, 27);
            this.cmbNationality.TabIndex = 13;

            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(30, 390);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(73, 19);
            this.lblAddress.TabIndex = 14;
            this.lblAddress.Text = "通訊地址:";

            this.txtAddress.Location = new System.Drawing.Point(130, 387);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 27);
            this.txtAddress.TabIndex = 15;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(30, 430);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(73, 19);
            this.lblPhone.TabIndex = 16;
            this.lblPhone.Text = "電話號碼:";

            this.txtPhone.Location = new System.Drawing.Point(130, 427);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(300, 27);
            this.txtPhone.TabIndex = 17;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 470);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(73, 19);
            this.lblEmail.TabIndex = 18;
            this.lblEmail.Text = "電子郵件:";

            this.txtEmail.Location = new System.Drawing.Point(130, 467);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 27);
            this.txtEmail.TabIndex = 19;

            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(30, 510);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(43, 19);
            this.lblRemarks.TabIndex = 20;
            this.lblRemarks.Text = "備註:";

            this.txtRemarks.Location = new System.Drawing.Point(130, 507);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(300, 60);
            this.txtRemarks.TabIndex = 21;

            this.btnSubmit.Location = new System.Drawing.Point(230, 580);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(100, 35);
            this.btnSubmit.TabIndex = 22;
            this.btnSubmit.Text = "送出";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            this.txtOutput.Location = new System.Drawing.Point(30, 630);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(400, 150);
            this.txtOutput.TabIndex = 23;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 810);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.cmbNationality);
            this.Controls.Add(this.lblNationality);
            this.Controls.Add(this.btnAddInterest);
            this.Controls.Add(this.txtNewInterest);
            this.Controls.Add(this.clbInterests);
            this.Controls.Add(this.lblInterests);
            this.Controls.Add(this.dtpHire);
            this.Controls.Add(this.lblHire);
            this.Controls.Add(this.dtpBirth);
            this.Controls.Add(this.lblBirth);
            this.Controls.Add(this.pnlGender);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "Form1";
            this.Text = "入職員工資料表";
            this.pnlGender.ResumeLayout(false);
            this.pnlGender.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Panel pnlGender;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Label lblHire;
        private System.Windows.Forms.DateTimePicker dtpHire;
        private System.Windows.Forms.Label lblInterests;
        private System.Windows.Forms.CheckedListBox clbInterests;
        private System.Windows.Forms.TextBox txtNewInterest;
        private System.Windows.Forms.Button btnAddInterest;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.ComboBox cmbNationality;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtOutput;
    }
}
