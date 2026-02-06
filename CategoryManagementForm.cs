using System;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Models;

namespace NurseGuideApp
{
    public partial class CategoryManagementForm : Form
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryManagementForm()
        {
            InitializeComponent();
            _categoryRepository = new CategoryRepository();
            SetupEvents();
            LoadCategories();
        }

        private void SetupEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click += (s, e) => this.Close();
            lstCategories.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryRepository.GetAll();
                lstCategories.Items.Clear();
                lstCategories.DisplayMember = "Name";
                foreach (var category in categories)
                {
                    lstCategories.Items.Add(category);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری دسته‌بندی‌ها: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("نام دسته‌بندی جدید:", "افزودن دسته‌بندی", "");
            
            if (string.IsNullOrWhiteSpace(name))
                return;

            try
            {
                if (_categoryRepository.NameExists(name))
                {
                    MessageBox.Show("این نام قبلاً استفاده شده است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var category = new Category
                {
                    Name = name.Trim(),
                    DisplayOrder = lstCategories.Items.Count
                };

                _categoryRepository.Add(category);
                LoadCategories();
                MessageBox.Show("دسته‌بندی با موفقیت اضافه شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در افزودن دسته‌بندی: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (lstCategories.SelectedItem is not Category category)
            {
                MessageBox.Show("لطفاً یک دسته‌بندی را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newName = Microsoft.VisualBasic.Interaction.InputBox("نام جدید:", "ویرایش دسته‌بندی", category.Name);
            
            if (string.IsNullOrWhiteSpace(newName) || newName == category.Name)
                return;

            try
            {
                if (_categoryRepository.NameExists(newName, category.Id))
                {
                    MessageBox.Show("این نام قبلاً استفاده شده است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                category.Name = newName.Trim();
                _categoryRepository.Update(category);
                LoadCategories();
                MessageBox.Show("دسته‌بندی با موفقیت ویرایش شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ویرایش دسته‌بندی: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (lstCategories.SelectedItem is not Category category)
            {
                MessageBox.Show("لطفاً یک دسته‌بندی را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"آیا مطمئن هستید که می‌خواهید دسته‌بندی '{category.Name}' را حذف کنید؟\n\nتوجه: FAQ‌های این دسته حذف نمی‌شوند، فقط دسته‌بندی آنها خالی می‌شود.",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _categoryRepository.Delete(category.Id);
                    LoadCategories();
                    MessageBox.Show("دسته‌بندی با موفقیت حذف شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطا در حذف دسته‌بندی: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
