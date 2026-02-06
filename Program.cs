using System;
using System.Windows.Forms;

namespace NurseGuideApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            // Initialize database BEFORE showing login form
            try
            {
                NurseGuideApp.Data.DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"خطا در راه‌اندازی دیتابیس: {ex.Message}", 
                    "خطا", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                return;
            }
            
            // Show login form first
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // User authenticated successfully, show main form
                    Application.Run(new MainForm());
                }
                // If login cancelled or failed, application exits
            }
        }
    }
}