namespace NurseGuideApp
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnCancel = new Button();
            btnUserLogin = new Button();
            panelFooter = new Panel();
            lblDevPhone = new Label();
            lblDevDate = new Label();
            lblDevName = new Label();
            lblTagline = new Label();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(88, 72, 120);
            lblTitle.Location = new Point(72, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ورود به راهنمای پرستاری و مامایی";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Tahoma", 9.25F);
            lblSubtitle.ForeColor = Color.FromArgb(120, 105, 145);
            lblSubtitle.Location = new Point(52, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(290, 16);
            lblSubtitle.TabIndex = 9;
            lblSubtitle.Text = "مطالعه و یادگیری آسان — برای کادر درمانی عزیز";
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(12, 56);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(58, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "نام کاربری:";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtUsername.Location = new Point(77, 53);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(210, 23);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(18, 92);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(51, 15);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "رمز عبور:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPassword.Location = new Point(77, 89);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(210, 23);
            txtPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLogin.Location = new Point(166, 135);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(88, 26);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "ورود مدیر";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(18, 135);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(70, 26);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "خروج";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnUserLogin
            // 
            btnUserLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUserLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUserLogin.Location = new Point(262, 135);
            btnUserLogin.Margin = new Padding(3, 2, 3, 2);
            btnUserLogin.Name = "btnUserLogin";
            btnUserLogin.Size = new Size(114, 26);
            btnUserLogin.TabIndex = 6;
            btnUserLogin.Text = "ورود سریع";
            btnUserLogin.UseVisualStyleBackColor = true;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(240, 240, 240);
            panelFooter.Controls.Add(lblDevPhone);
            panelFooter.Controls.Add(lblDevDate);
            panelFooter.Controls.Add(lblDevName);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 180);
            panelFooter.Margin = new Padding(3, 2, 3, 2);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(394, 60);
            panelFooter.TabIndex = 8;
            // 
            // lblDevPhone
            // 
            lblDevPhone.AutoSize = true;
            lblDevPhone.Font = new Font("Tahoma", 8F, FontStyle.Bold);
            lblDevPhone.ForeColor = Color.SteelBlue;
            lblDevPhone.Location = new Point(144, 39);
            lblDevPhone.Name = "lblDevPhone";
            lblDevPhone.Size = new Size(84, 13);
            lblDevPhone.TabIndex = 2;
            lblDevPhone.Text = "09136381995";
            // 
            // lblDevDate
            // 
            lblDevDate.AutoSize = true;
            lblDevDate.Font = new Font("Tahoma", 8F);
            lblDevDate.ForeColor = Color.Gray;
            lblDevDate.Location = new Point(158, 24);
            lblDevDate.Name = "lblDevDate";
            lblDevDate.Size = new Size(58, 13);
            lblDevDate.TabIndex = 1;
            lblDevDate.Text = "بهمن 1404";
            // 
            // lblDevName
            // 
            lblDevName.AutoSize = true;
            lblDevName.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblDevName.ForeColor = Color.DimGray;
            lblDevName.Location = new Point(88, 8);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(238, 14);
            lblDevName.TabIndex = 0;
            lblDevName.Text = "توسعه توسط مهندس مهران سلطانی‌پور";
            lblDevName.TextAlign = ContentAlignment.MiddleCenter;
            lblDevName.Click += lblDevName_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(394, 240);
            Controls.Add(panelFooter);
            Controls.Add(btnUserLogin);
            Controls.Add(btnCancel);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ورود بخش پرستاری";
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnUserLogin;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label lblDevName;
        private System.Windows.Forms.Label lblDevDate;
        private System.Windows.Forms.Label lblDevPhone;
    }
}
