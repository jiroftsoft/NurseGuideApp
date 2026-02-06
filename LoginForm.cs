using System;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Services;

namespace NurseGuideApp
{
    /// <summary>
    /// Login form for user authentication
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;
        private readonly ISessionManager _sessionManager;

        public LoginForm()
        {
            InitializeComponent();

            // Initialize services with dependency injection pattern
            var userRepository = new UserRepository();
            _authService = new AuthService(userRepository);
            _sessionManager = SessionManager.Instance;

            SetupEvents();
        }

        private void SetupEvents()
        {
            btnLogin.Click += BtnLogin_Click;
            btnUserLogin.Click += BtnUserLogin_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Allow Enter key to submit admin login
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    BtnLogin_Click(s, e);
                }
            };
        }

        private void BtnUserLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                // Auto-login as default user
                var user = _authService.Authenticate("user", "user123");

                if (user != null)
                {
                    _sessionManager.SetCurrentUser(user);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("خطا در ورود خودکار. لطفاً با مدیر سیستم تماس بگیرید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ورود به سیستم: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("لطفاً نام کاربری را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("لطفاً رمز عبور را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                var user = _authService.Authenticate(username, password);

                if (user != null)
                {
                    _sessionManager.SetCurrentUser(user);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ورود به سیستم: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblDevName_Click(object sender, EventArgs e)
        {
            string aboutMsg = "راهنمای پرستاری و مامایی\n\n" +
                             "برنامه‌نویس: مهندس مهران سلطانی‌پور\n" +
                             "تاریخ انتشار: بهمن 1404\n" +
                             "شماره تماس: 09136381995\n\n" +
                             "برنامه مشتاق ورد و مطالعه — طراحی شده برای یادگیری و استفادهٔ کادر درمانی.\n" +
                             "با .NET 8";

            MessageBox.Show(aboutMsg, "درباره برنامه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
