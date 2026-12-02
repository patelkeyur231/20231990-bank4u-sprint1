namespace BankSprint1.Forms
{
    partial class AddAccountForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAccountTypeCaption = new Label();
            cmbAccountType = new ComboBox();
            lblOpeningBalanceCaption = new Label();
            txtOpeningBalance = new TextBox();
            lblInterestRateCaption = new Label();
            txtInterestRate = new TextBox();
            lblOverdraftLimitCaption = new Label();
            txtOverdraftLimit = new TextBox();
            lblFailedFeeCaption = new Label();
            txtFailedFee = new TextBox();
            lblError = new Label();
            btnCancel = new Button();
            btnAdd = new Button();
            SuspendLayout();
            //
            // lblAccountTypeCaption
            //
            lblAccountTypeCaption.AutoSize = true;
            lblAccountTypeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountTypeCaption.ForeColor = Color.DarkSlateGray;
            lblAccountTypeCaption.Location = new Point(24, 80);
            lblAccountTypeCaption.Name = "lblAccountTypeCaption";
            lblAccountTypeCaption.Size = new Size(120, 20);
            lblAccountTypeCaption.TabIndex = 0;
            lblAccountTypeCaption.Text = "ACCOUNT TYPE";
            //
            // cmbAccountType
            //
            cmbAccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccountType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbAccountType.FormattingEnabled = true;
            cmbAccountType.Location = new Point(24, 102);
            cmbAccountType.Name = "cmbAccountType";
            cmbAccountType.Size = new Size(412, 31);
            cmbAccountType.TabIndex = 1;
            cmbAccountType.SelectedIndexChanged += cmbAccountType_SelectedIndexChanged;
            //
            // lblOpeningBalanceCaption
            //
            lblOpeningBalanceCaption.AutoSize = true;
            lblOpeningBalanceCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOpeningBalanceCaption.ForeColor = Color.DarkSlateGray;
            lblOpeningBalanceCaption.Location = new Point(24, 146);
            lblOpeningBalanceCaption.Name = "lblOpeningBalanceCaption";
            lblOpeningBalanceCaption.Size = new Size(160, 20);
            lblOpeningBalanceCaption.TabIndex = 2;
            lblOpeningBalanceCaption.Text = "OPENING BALANCE ($)";
            //
            // txtOpeningBalance
            //
            txtOpeningBalance.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOpeningBalance.Location = new Point(24, 168);
            txtOpeningBalance.Name = "txtOpeningBalance";
            txtOpeningBalance.Size = new Size(200, 31);
            txtOpeningBalance.TabIndex = 3;
            //
            // lblInterestRateCaption
            //
            lblInterestRateCaption.AutoSize = true;
            lblInterestRateCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInterestRateCaption.ForeColor = Color.DarkSlateGray;
            lblInterestRateCaption.Location = new Point(24, 212);
            lblInterestRateCaption.Name = "lblInterestRateCaption";
            lblInterestRateCaption.Size = new Size(220, 20);
            lblInterestRateCaption.TabIndex = 4;
            lblInterestRateCaption.Text = "INTEREST RATE (e.g. 0.035)";
            //
            // txtInterestRate
            //
            txtInterestRate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInterestRate.Location = new Point(24, 234);
            txtInterestRate.Name = "txtInterestRate";
            txtInterestRate.Size = new Size(200, 31);
            txtInterestRate.TabIndex = 5;
            //
            // lblOverdraftLimitCaption
            //
            lblOverdraftLimitCaption.AutoSize = true;
            lblOverdraftLimitCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdraftLimitCaption.ForeColor = Color.DarkSlateGray;
            lblOverdraftLimitCaption.Location = new Point(24, 278);
            lblOverdraftLimitCaption.Name = "lblOverdraftLimitCaption";
            lblOverdraftLimitCaption.Size = new Size(170, 20);
            lblOverdraftLimitCaption.TabIndex = 6;
            lblOverdraftLimitCaption.Text = "OVERDRAFT LIMIT ($)";
            //
            // txtOverdraftLimit
            //
            txtOverdraftLimit.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOverdraftLimit.Location = new Point(24, 300);
            txtOverdraftLimit.Name = "txtOverdraftLimit";
            txtOverdraftLimit.Size = new Size(200, 31);
            txtOverdraftLimit.TabIndex = 7;
            //
            // lblFailedFeeCaption
            //
            lblFailedFeeCaption.AutoSize = true;
            lblFailedFeeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFailedFeeCaption.ForeColor = Color.DarkSlateGray;
            lblFailedFeeCaption.Location = new Point(24, 344);
            lblFailedFeeCaption.Name = "lblFailedFeeCaption";
            lblFailedFeeCaption.Size = new Size(220, 20);
            lblFailedFeeCaption.TabIndex = 8;
            lblFailedFeeCaption.Text = "FAILED TRANSACTION FEE ($)";
            //
            // txtFailedFee
            //
            txtFailedFee.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFailedFee.Location = new Point(24, 366);
            txtFailedFee.Name = "txtFailedFee";
            txtFailedFee.Size = new Size(200, 31);
            txtFailedFee.TabIndex = 9;
            //
            // lblError
            //
            lblError.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(24, 408);
            lblError.Name = "lblError";
            lblError.Size = new Size(412, 40);
            lblError.TabIndex = 10;
            //
            // btnCancel
            //
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.Navy;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Navy;
            btnCancel.Location = new Point(246, 456);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.Navy;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(346, 456);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // AddAccountForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 512);
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(txtFailedFee);
            Controls.Add(lblFailedFeeCaption);
            Controls.Add(txtOverdraftLimit);
            Controls.Add(lblOverdraftLimitCaption);
            Controls.Add(txtInterestRate);
            Controls.Add(lblInterestRateCaption);
            Controls.Add(txtOpeningBalance);
            Controls.Add(lblOpeningBalanceCaption);
            Controls.Add(cmbAccountType);
            Controls.Add(lblAccountTypeCaption);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddAccountForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bank4U - Add New Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAccountTypeCaption;
        private ComboBox cmbAccountType;
        private Label lblOpeningBalanceCaption;
        private TextBox txtOpeningBalance;
        private Label lblInterestRateCaption;
        private TextBox txtInterestRate;
        private Label lblOverdraftLimitCaption;
        private TextBox txtOverdraftLimit;
        private Label lblFailedFeeCaption;
        private TextBox txtFailedFee;
        private Label lblError;
        private Button btnCancel;
        private Button btnAdd;
    }
}
