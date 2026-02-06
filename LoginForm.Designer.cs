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
            lblTagline = new Label();
            lblDevPhone = new Label();
            lblDevDate = new Label();
            lblDevName = new Label();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("B Titr", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblTitle.ForeColor = Color.FromArgb(88, 72, 120);
            lblTitle.Location = new Point(77, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ورود به راهنمای پرستاری و مامایی";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblSubtitle.ForeColor = Color.FromArgb(120, 105, 145);
            lblSubtitle.Location = new Point(77, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(270, 26);
            lblSubtitle.TabIndex = 9;
            lblSubtitle.Text = "بیمارستان آیت الله کاشانی جیرفت-واحد ای تی";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // lblUsername
            // 
            lblUsername.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("B Nazanin", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblUsername.ForeColor = Color.FromArgb(88, 72, 120);
            lblUsername.Location = new Point(12, 82);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(58, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "نام کاربری:";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtUsername.Font = new Font("Tahoma", 10F);
            txtUsername.Location = new Point(77, 79);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(305, 24);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("B Nazanin", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblPassword.ForeColor = Color.FromArgb(88, 72, 120);
            lblPassword.Location = new Point(18, 118);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(52, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "رمز عبور:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPassword.Font = new Font("Tahoma", 10F);
            txtPassword.Location = new Point(77, 115);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(305, 24);
            txtPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLogin.BackColor = Color.FromArgb(118, 95, 158);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("B Nazanin", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(192, 158);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(95, 32);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "ورود مدیر";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(200, 192, 212);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("B Nazanin", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnCancel.ForeColor = Color.FromArgb(70, 60, 90);
            btnCancel.Location = new Point(18, 158);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(78, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "خروج";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnUserLogin
            // 
            btnUserLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUserLogin.BackColor = Color.FromArgb(95, 140, 155);
            btnUserLogin.FlatStyle = FlatStyle.Flat;
            btnUserLogin.Font = new Font("B Titr", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            btnUserLogin.ForeColor = Color.White;
            btnUserLogin.Location = new Point(293, 158);
            btnUserLogin.Margin = new Padding(3, 2, 3, 2);
            btnUserLogin.Name = "btnUserLogin";
            btnUserLogin.Size = new Size(89, 32);
            btnUserLogin.TabIndex = 6;
            btnUserLogin.Text = "ورود سریع";
            btnUserLogin.UseVisualStyleBackColor = false;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(245, 242, 250);
            panelFooter.Controls.Add(lblTagline);
            panelFooter.Controls.Add(lblDevPhone);
            panelFooter.Controls.Add(lblDevDate);
            panelFooter.Controls.Add(lblDevName);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 205);
            panelFooter.Margin = new Padding(3, 2, 3, 2);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(400, 72);
            panelFooter.TabIndex = 8;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("B Nazanin", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblTagline.ForeColor = Color.FromArgb(120, 105, 145);
            lblTagline.Location = new Point(92, 52);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(241, 19);
            lblTagline.TabIndex = 3;
            lblTagline.Text = "برنامه مشتاق ورد و مطالعه — طراحی شده برای یادگیری";
            lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDevPhone
            // 
            lblDevPhone.AutoSize = true;
            lblDevPhone.Font = new Font("B Nazanin", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDevPhone.ForeColor = Color.FromArgb(95, 140, 155);
            lblDevPhone.Location = new Point(158, 28);
            lblDevPhone.Name = "lblDevPhone";
            lblDevPhone.Size = new Size(86, 24);
            lblDevPhone.TabIndex = 2;
            lblDevPhone.Text = "09136381995";
            // 
            // lblDevDate
            // 
            lblDevDate.AutoSize = true;
            lblDevDate.Font = new Font("B Nazanin", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDevDate.ForeColor = Color.FromArgb(120, 105, 145);
            lblDevDate.Location = new Point(12, 9);
            lblDevDate.Name = "lblDevDate";
            lblDevDate.Size = new Size(52, 19);
            lblDevDate.TabIndex = 1;
            lblDevDate.Text = "بهمن 1404";
            // 
            // lblDevName
            // 
            lblDevName.AutoSize = true;
            lblDevName.Font = new Font("B Nazanin", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDevName.ForeColor = Color.FromArgb(88, 72, 120);
            lblDevName.Location = new Point(101, 2);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(206, 24);
            lblDevName.TabIndex = 0;
            lblDevName.Text = "برنامه‌نویس: مهندس مهران سلطانی‌پور";
            lblDevName.TextAlign = ContentAlignment.MiddleCenter;
            lblDevName.Click += lblDevName_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(252, 250, 254);
            CancelButton = btnCancel;
            ClientSize = new Size(400, 277);
            Controls.Add(lblSubtitle);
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
            Text = "ورود — راهنمای پرستاری و مامایی";
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTagline;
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
