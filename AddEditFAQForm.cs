using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Models;

namespace NurseGuideApp
{
    public partial class AddEditFAQForm : Form
    {
        private FAQ? _editingFaq;
        private readonly List<string> _pendingAttachmentPaths = new();

        private sealed class AttachmentItem
        {
            public int? Id { get; init; }
            public string FileName { get; init; } = string.Empty;
            public string? RelativePath { get; init; }
            public string? SourcePath { get; init; }
            public bool IsExisting => Id.HasValue && Id.Value > 0;
            public override string ToString() => FileName;
        }

        public AddEditFAQForm(FAQ? faq = null)
        {
            InitializeComponent();
            _editingFaq = faq;
            LoadCategories();
            LoadData();
            SetupEvents();
            InitializeToolbar();
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            
            // Load categories from database
            var categoryRepo = new CategoryRepository();
            var categories = categoryRepo.GetAll();
            
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(category.Name);
            }
        }

        private void LoadData()
        {
            if (_editingFaq != null)
            {
                txtQuestion.Text = _editingFaq.Question;
                
                // Try to load as RTF, fallback to plain text
                try
                {
                    rtbAnswer.Rtf = _editingFaq.Answer;
                }
                catch
                {
                    // If RTF parsing fails, treat as plain text
                    rtbAnswer.Text = _editingFaq.Answer;
                }
                
                cmbCategory.Text = _editingFaq.Category;
                this.Text = "ویرایش سوال";

                lstAttachments.Items.Clear();
                foreach (var att in DatabaseHelper.GetAttachments(_editingFaq.Id))
                {
                    lstAttachments.Items.Add(new AttachmentItem
                    {
                        Id = att.Id,
                        FileName = att.FileName,
                        RelativePath = att.RelativePath
                    });
                }
            }
            else
            {
                this.Text = "افزودن سوال جدید";
                if (cmbCategory.Items.Count > 0)
                    cmbCategory.SelectedIndex = 0;
            }
        }

        private void InitializeToolbar()
        {
            // Initialize font size combo
            cmbFontSize.Items.AddRange(new object[] { "8", "10", "12", "14", "16", "18", "20", "24" });
            cmbFontSize.SelectedIndex = 2; // Default to 12

            // Initialize font family combo
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFontFamily.Items.Add(font.Name);
            }
            
            // Set default font to Tahoma if available, otherwise Segoe UI
            int index = cmbFontFamily.FindStringExact("Tahoma");
            if (index == -1) index = cmbFontFamily.FindStringExact("Segoe UI");
            if (index != -1) cmbFontFamily.SelectedIndex = index;
            else if (cmbFontFamily.Items.Count > 0) cmbFontFamily.SelectedIndex = 0;
        }

        private void SetupEvents()
        {
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            btnAddAttachment.Click += BtnAddAttachment_Click;
            btnRemoveAttachment.Click += BtnRemoveAttachment_Click;
            
            // Formatting toolbar events
            btnBold.Click += (s, e) => ToggleFontStyle(FontStyle.Bold);
            btnItalic.Click += (s, e) => ToggleFontStyle(FontStyle.Italic);
            btnUnderline.Click += (s, e) => ToggleFontStyle(FontStyle.Underline);
            cmbFontSize.SelectedIndexChanged += CmbFontSize_SelectedIndexChanged;
            cmbFontFamily.SelectedIndexChanged += CmbFontFamily_SelectedIndexChanged;
            btnBulletList.Click += BtnBulletList_Click;
            btnColor.Click += BtnColor_Click;
            btnAlignLeft.Click += (s, e) => SetAlignment(HorizontalAlignment.Left);
            btnAlignCenter.Click += (s, e) => SetAlignment(HorizontalAlignment.Center);
            btnAlignRight.Click += (s, e) => SetAlignment(HorizontalAlignment.Right);
        }

        private void BtnAddAttachment_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "انتخاب عکس یا ویدیو",
                Multiselect = true,
                Filter = "Images & Videos|*.jpg;*.jpeg;*.png;*.webp;*.gif;*.mp4;*.mov;*.avi;*.mkv;*.wmv|All files|*.*"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            foreach (var p in ofd.FileNames)
            {
                if (_pendingAttachmentPaths.Contains(p)) continue;
                _pendingAttachmentPaths.Add(p);
                lstAttachments.Items.Add(new AttachmentItem
                {
                    Id = null,
                    FileName = Path.GetFileName(p),
                    SourcePath = p
                });
            }
        }

        private void BtnRemoveAttachment_Click(object? sender, EventArgs e)
        {
            if (lstAttachments.SelectedItem is not AttachmentItem item) return;

            if (item.IsExisting && item.Id.HasValue && _editingFaq != null)
            {
                var res = MessageBox.Show(this,
                    $"ضمیمه '{item.FileName}' حذف شود؟",
                    "حذف ضمیمه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (res != DialogResult.Yes) return;

                try
                {
                    DatabaseHelper.DeleteAttachment(item.Id.Value);
                    if (!string.IsNullOrWhiteSpace(item.RelativePath))
                    {
                        string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.RelativePath);
                        if (File.Exists(full)) File.Delete(full);
                        // Cleanup directory if empty
                        var dir = Path.GetDirectoryName(full);
                        if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) && Directory.GetFiles(dir).Length == 0)
                            Directory.Delete(dir, recursive: false);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"خطا در حذف ضمیمه: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (!string.IsNullOrWhiteSpace(item.SourcePath))
            {
                _pendingAttachmentPaths.Remove(item.SourcePath);
            }

            lstAttachments.Items.Remove(item);
        }

        private void SetAlignment(HorizontalAlignment alignment)
        {
            rtbAnswer.SelectionAlignment = alignment;
        }

        private void CmbFontFamily_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbFontFamily.SelectedItem != null)
            {
                string fontName = cmbFontFamily.SelectedItem.ToString()!;
                if (rtbAnswer.SelectionLength > 0)
                {
                    Font currentFont = rtbAnswer.SelectionFont ?? rtbAnswer.Font;
                    rtbAnswer.SelectionFont = new Font(fontName, currentFont.Size, currentFont.Style);
                }
            }
        }

        private void BtnColor_Click(object? sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbAnswer.SelectionColor = colorDialog1.Color;
            }
        }

        private void ToggleFontStyle(FontStyle style)
        {
            if (rtbAnswer.SelectionLength > 0 || rtbAnswer.Text.Length == 0)
            {
                Font currentFont = rtbAnswer.SelectionFont ?? rtbAnswer.Font;
                FontStyle newStyle = currentFont.Style ^ style; // Toggle the style
                rtbAnswer.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void CmbFontSize_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbFontSize.SelectedItem != null && float.TryParse(cmbFontSize.SelectedItem.ToString(), out float size))
            {
                if (rtbAnswer.SelectionLength > 0)
                {
                    Font currentFont = rtbAnswer.SelectionFont ?? rtbAnswer.Font;
                    rtbAnswer.SelectionFont = new Font(currentFont.FontFamily, size, currentFont.Style);
                }
            }
        }

        private void BtnBulletList_Click(object? sender, EventArgs e)
        {
            rtbAnswer.SelectionBullet = !rtbAnswer.SelectionBullet;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Text))
            {
                MessageBox.Show("لطفاً سوال را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuestion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(rtbAnswer.Text))
            {
                MessageBox.Show("لطفاً پاسخ را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rtbAnswer.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("لطفاً دسته‌بندی را انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            try
            {
                // Save as RTF to preserve formatting
                string answerRtf = rtbAnswer.Rtf ?? string.Empty;
                
                if (_editingFaq != null)
                {
                    DatabaseHelper.UpdateFAQ(_editingFaq.Id, txtQuestion.Text.Trim(), answerRtf, cmbCategory.Text.Trim());
                    SaveAttachments(_editingFaq.Id);
                }
                else
                {
                    int newId = DatabaseHelper.AddFAQ(txtQuestion.Text.Trim(), answerRtf, cmbCategory.Text.Trim());
                    SaveAttachments(newId);
                }

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ذخیره: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAttachments(int faqId)
        {
            if (_pendingAttachmentPaths.Count == 0) return;

            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Media", faqId.ToString());
            Directory.CreateDirectory(baseDir);

            foreach (var src in _pendingAttachmentPaths)
            {
                string fileName = Path.GetFileName(src);
                string dest = Path.Combine(baseDir, fileName);

                if (File.Exists(dest))
                {
                    string name = Path.GetFileNameWithoutExtension(fileName);
                    string ext = Path.GetExtension(fileName);
                    dest = Path.Combine(baseDir, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}");
                    fileName = Path.GetFileName(dest);
                }

                File.Copy(src, dest, overwrite: false);

                string rel = Path.Combine("Data", "Media", faqId.ToString(), fileName);
                DatabaseHelper.AddAttachment(faqId, fileName, rel, GetAttachmentTypeByExtension(fileName));
            }

            _pendingAttachmentPaths.Clear();
            // Refresh list to show saved attachments as existing
            if (_editingFaq == null)
            {
                // after add, treat as editing for UI refresh
                _editingFaq = new FAQ { Id = faqId };
            }
            lstAttachments.Items.Clear();
            foreach (var att in DatabaseHelper.GetAttachments(faqId))
            {
                lstAttachments.Items.Add(new AttachmentItem
                {
                    Id = att.Id,
                    FileName = att.FileName,
                    RelativePath = att.RelativePath
                });
            }
        }

        private static string GetAttachmentTypeByExtension(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp" => "image",
                ".mp4" or ".mov" or ".avi" or ".mkv" or ".wmv" => "video",
                _ => "file"
            };
        }
    }
}
