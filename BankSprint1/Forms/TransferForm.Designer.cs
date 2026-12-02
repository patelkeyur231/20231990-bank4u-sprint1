namespace BankSprint1.Forms
{
    partial class TransferForm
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
            lblSourceCaption = new Label();
            cmbSourceAccount = new ComboBox();
            lblDestinationCaption = new Label();
            cmbDestinationAccount = new ComboBox();
            lblAmountCaption = new Label();
            txtAmount = new TextBox();
            lblError = new Label();
            btnCancel = new Button();
            btnTransfer = new Button();
            SuspendLayout();
            //
            // lblSourceCaption
            //
            lblSourceCaption.AutoSize = true;
            lblSourceCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSourceCaption.ForeColor = Color.DarkSlateGray;
            lblSourceCaption.Location = new Point(24, 80);
            lblSourceCaption.Name = "lblSourceCaption";
            lblSourceCaption.Size = new Size(160, 20);
            lblSourceCaption.TabIndex = 0;
            lblSourceCaption.Text = "SOURCE ACCOUNT";
            //
            // cmbSourceAccount
            //
            cmbSourceAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSourceAccount.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSourceAccount.FormattingEnabled = true;
            cmbSourceAccount.Location = new Point(24, 102);
            cmbSourceAccount.Name = "cmbSourceAccount";
            cmbSourceAccount.Size = new Size(412, 31);
            cmbSourceAccount.TabIndex = 1;
            //
            // lblDestinationCaption
            //
            lblDestinationCaption.AutoSize = true;
            lblDestinationCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDestinationCaption.ForeColor = Color.DarkSlateGray;
            lblDestinationCaption.Location = new Point(24, 146);
            lblDestinationCaption.Name = "lblDestinationCaption";
            lblDestinationCaption.Size = new Size(190, 20);
            lblDestinationCaption.TabIndex = 2;
            lblDestinationCaption.Text = "DESTINATION ACCOUNT";
            //
            // cmbDestinationAccount
            //
            cmbDestinationAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestinationAccount.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDestinationAccount.FormattingEnabled = true;
            cmbDestinationAccount.Location = new Point(24, 168);
            cmbDestinationAccount.Name = "cmbDestinationAccount";
            cmbDestinationAccount.Size = new Size(412, 31);
            cmbDestinationAccount.TabIndex = 3;
            //
            // lblAmountCaption
            //
            lblAmountCaption.AutoSize = true;
            lblAmountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmountCaption.ForeColor = Color.DarkSlateGray;
            lblAmountCaption.Location = new Point(24, 212);
            lblAmountCaption.Name = "lblAmountCaption";
            lblAmountCaption.Size = new Size(102, 20);
            lblAmountCaption.TabIndex = 4;
            lblAmountCaption.Text = "AMOUNT ($)";
            //
            // txtAmount
            //
            txtAmount.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(24, 234);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(200, 31);
            txtAmount.TabIndex = 5;
            //
            // lblError
            //
            lblError.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(24, 278);
            lblError.Name = "lblError";
            lblError.Size = new Size(412, 48);
            lblError.TabIndex = 6;
            //
            // btnCancel
            //
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.Navy;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Navy;
            btnCancel.Location = new Point(246, 336);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnTransfer
            //
            btnTransfer.BackColor = Color.Navy;
            btnTransfer.Cursor = Cursors.Hand;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.Location = new Point(346, 336);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(90, 34);
            btnTransfer.TabIndex = 8;
            btnTransfer.Text = "Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            //
            // TransferForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 392);
            Controls.Add(btnTransfer);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(txtAmount);
            Controls.Add(lblAmountCaption);
            Controls.Add(cmbDestinationAccount);
            Controls.Add(lblDestinationCaption);
            Controls.Add(cmbSourceAccount);
            Controls.Add(lblSourceCaption);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TransferForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bank4U - Transfer Between Accounts";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSourceCaption;
        private ComboBox cmbSourceAccount;
        private Label lblDestinationCaption;
        private ComboBox cmbDestinationAccount;
        private Label lblAmountCaption;
        private TextBox txtAmount;
        private Label lblError;
        private Button btnCancel;
        private Button btnTransfer;
    }
}
