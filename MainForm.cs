using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Models;
using NurseGuideApp.Services;

namespace NurseGuideApp
{
    public partial class MainForm : Form
    {
        private bool _defaultSplitApplied;
        private bool _userMovedSplitter;

        private Image? _zoomInIcon;
        private Image? _zoomOutIcon;
        private readonly Font _listItemFont = new Font("Tahoma", 10.2f, FontStyle.Regular);
        private string? _currentPreviewImagePath;

        private List<FAQ> _allFaqs = new();
        private readonly ISessionManager _sessionManager;

        private static readonly Color AccentBlue = Color.FromArgb(91, 155, 213);
        private static readonly Color ZoomInBg = Color.FromArgb(179, 217, 236);
        private static readonly Color ZoomOutBg = Color.FromArgb(209, 216, 222);
        private static readonly Color ListSelected = Color.FromArgb(212, 232, 240);
        private static readonly Color ListAlt = Color.FromArgb(255, 251, 248);

        public MainForm()
        {
            InitializeComponent();
            _sessionManager = SessionManager.Instance;
            txtSearch.PlaceholderText = "جستجو در سوالات (مثلاً: پوز، پرونده، علائم حیاتی)...";
            ApplyZoomIcons();
            LoadData();
            SetupEvents();
            ApplyRoleBasedPermissions();
            panelAnswerContainer.Paint += PanelAnswerContainer_Paint;
            this.Shown += (_, __) => ApplyDefaultSplitRatioIfNeeded();
            this.Disposed += (_, __) =>
            {
                _zoomInIcon?.Dispose();
                _zoomOutIcon?.Dispose();
                _listItemFont.Dispose();
            };
            picImagePreview.Click += (_, __) => OpenImageViewerIfAvailable();
        }

        private void ApplyDefaultSplitRatioIfNeeded()
        {
            if (_defaultSplitApplied || _userMovedSplitter) return;

            // 30% سوالات (چپ) / 70% پاسخ (راست)
            int width = splitContainer1.ClientSize.Width;
            if (width <= 0) return;

            int desired = (int)Math.Round(width * 0.30);
            desired = Math.Max(splitContainer1.Panel1MinSize, desired);

            // Ensure Panel2 still has at least its minimum size
            int maxAllowed = width - splitContainer1.SplitterWidth - splitContainer1.Panel2MinSize;
            desired = Math.Min(desired, maxAllowed);

            if (desired > 0)
                splitContainer1.SplitterDistance = desired;

            _defaultSplitApplied = true;
        }

        private void ApplyZoomIcons()
        {
            _zoomInIcon?.Dispose();
            _zoomOutIcon?.Dispose();
            const int iconSize = 40;
            _zoomInIcon = CreateMagnifierIcon(iconSize, true);
            _zoomOutIcon = CreateMagnifierIcon(iconSize, false);

            btnZoomIn.Image = _zoomInIcon;
            btnZoomIn.ImageAlign = ContentAlignment.MiddleCenter;
            btnZoomIn.Text = "";
            btnZoomIn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnZoomIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(159, 207, 230);
            btnZoomIn.Size = new Size(iconSize + 8, iconSize + 6);
            btnZoomIn.MinimumSize = new Size(iconSize + 8, iconSize + 6);
            toolTip1?.SetToolTip(btnZoomIn, "بزرگنمایی متن");
            btnZoomOut.Image = _zoomOutIcon;
            btnZoomOut.ImageAlign = ContentAlignment.MiddleCenter;
            btnZoomOut.Text = "";
            btnZoomOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(189, 196, 204);
            btnZoomOut.Size = new Size(iconSize + 8, iconSize + 6);
            btnZoomOut.MinimumSize = new Size(iconSize + 8, iconSize + 6);
            toolTip1?.SetToolTip(btnZoomOut, "کوچکنمایی متن");
        }

        private static Image CreateMagnifierIcon(int size, bool zoomIn)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float cx = size * 0.42f;
                float cy = size * 0.42f;
                float r = size * 0.28f;
                var color = zoomIn ? AccentBlue : Color.FromArgb(100, 115, 130);
                var colorBorder = zoomIn ? Color.FromArgb(61, 125, 173) : Color.FromArgb(80, 95, 110);

                using (var pen = new Pen(colorBorder, 2.2f))
                {
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
                    float handleEndX = cx + r * 1.35f;
                    float handleEndY = cy + r * 1.35f;
                    g.DrawLine(pen, cx + r * 0.65f, cy + r * 0.65f, handleEndX, handleEndY);
                }

                float symbolLen = size * 0.22f;
                float stroke = Math.Max(2f, size * 0.08f);
                using (var penSym = new Pen(color, stroke))
                {
                    penSym.StartCap = LineCap.Round;
                    penSym.EndCap = LineCap.Round;
                    if (zoomIn)
                    {
                        g.DrawLine(penSym, cx - symbolLen, cy, cx + symbolLen, cy);
                        g.DrawLine(penSym, cx, cy - symbolLen, cx, cy + symbolLen);
                    }
                    else
                        g.DrawLine(penSym, cx - symbolLen, cy, cx + symbolLen, cy);
                }
            }
            return bmp;
        }

        private void PanelAnswerContainer_Paint(object? sender, PaintEventArgs e)
        {
            var r = panelAnswerContainer.ClientRectangle;
            using (var pen = new Pen(AccentBlue, 3))
                e.Graphics.DrawLine(pen, r.Right - 1, r.Top + 20, r.Right - 1, r.Bottom - 10);
        }

        private void LstQuestions_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();
            var isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var backColor = isSelected ? ListSelected : (e.Index % 2 == 0 ? ListAlt : Color.FromArgb(252, 249, 246));
            using (var brush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(brush, e.Bounds);
            if (isSelected)
            {
                using var pen = new Pen(AccentBlue, 1);
                e.Graphics.DrawRectangle(pen, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
            }
            var question = lstQuestions.Items[e.Index] is FAQ faq ? faq.Question : lstQuestions.Items[e.Index]?.ToString() ?? "";
            var number = (e.Index + 1).ToString("00");
            var text = $"{number}) {question}";
            var textColor = isSelected ? Color.FromArgb(44, 62, 80) : Color.FromArgb(64, 64, 64);
            // single-line layout with padding to prevent overlap
            var bounds = new Rectangle(e.Bounds.X + 10, e.Bounds.Y + 2, e.Bounds.Width - 20, e.Bounds.Height - 4);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                _listItemFont,
                bounds,
                textColor,
                TextFormatFlags.RightToLeft | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
        }

        private void LoadData()
        {
            try
            {
                DatabaseHelper.InitializeDatabase();
                LoadCategories();
                RefreshQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری اطلاعات: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            var categoryRepo = new CategoryRepository();
            var categories = categoryRepo.GetAll();
            cmbCategories.Items.Clear();
            cmbCategories.Items.Add("همه");
            foreach (var cat in categories)
            {
                cmbCategories.Items.Add(cat.Name);
            }
            cmbCategories.SelectedIndex = 0;
        }

        private void RefreshQuestions()
        {
            string search = txtSearch.Text;
            string category = cmbCategories.SelectedItem?.ToString() ?? "همه";

            _allFaqs = DatabaseHelper.SearchFAQs(search, category);

            lstQuestions.Items.Clear();
            lstQuestions.DisplayMember = "Question";
            foreach (var faq in _allFaqs)
            {
                lstQuestions.Items.Add(faq);
            }

            if (lstQuestions.Items.Count > 0)
                lstQuestions.SelectedIndex = 0;
            else
                rtbAnswer.Clear();
        }

        private void SetupEvents()
        {
            txtSearch.TextChanged += (s, e) => RefreshQuestions();
            cmbCategories.SelectedIndexChanged += (s, e) => RefreshQuestions();
            lstQuestions.SelectedIndexChanged += LstQuestions_SelectedIndexChanged;
            lstQuestions.DrawItem += LstQuestions_DrawItem;
            splitContainer1.SplitterMoved += (_, __) => _userMovedSplitter = true;

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnManageCategories.Click += BtnManageCategories_Click;
            btnStructure.Click += BtnStructure_Click;
            btnManageStructure.Click += BtnManageStructure_Click;
            btnLogout.Click += BtnLogout_Click;
            btnPrint.Click += BtnPrint_Click;
            btnZoomIn.Click += (s, e) => SetAnswerFontSize(+2);
            btnZoomOut.Click += (s, e) => SetAnswerFontSize(-2);
        }

        private void SetAnswerFontSize(int delta)
        {
            float size = rtbAnswer.Font.Size;
            size = Math.Clamp(size + delta, 10, 28);
            rtbAnswer.Font = new Font(rtbAnswer.Font.FontFamily, size, rtbAnswer.Font.Style);
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            if (lstQuestions.SelectedItem is not FAQ faq)
            {
                MessageBox.Show("لطفاً یک سوال را برای چاپ انتخاب کنید.", "چاپ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string title = faq.Question;
            string body = rtbAnswer.Text;
            string fullText = $"سوال:\r\n{title}\r\n\r\nپاسخ:\r\n{body}";
            using var doc = new PrintDocument();
            doc.DocumentName = "راهنمای پرستاران - سوال و پاسخ";
            var font = new Font("Tahoma", 12, FontStyle.Regular);
            var sf = new StringFormat(StringFormatFlags.DirectionRightToLeft) { Trimming = StringTrimming.Word };

            // IMPORTANT: PrintPreviewDialog renders pages first and may call PrintPage multiple times.
            // If we mutate a shared "remaining" string, the toolbar print button can end up printing blank pages.
            // So we track position and reset it on every (pre)view print cycle.
            int position = 0;
            doc.BeginPrint += (_, __) => position = 0;
            doc.PrintPage += (s, ev) =>
            {
                var bounds = ev.MarginBounds;
                int charsFitted, linesFilled;
                var remainingText = position >= fullText.Length ? string.Empty : fullText.Substring(position);

                ev.Graphics!.MeasureString(remainingText, font, bounds.Size, sf, out charsFitted, out linesFilled);
                if (charsFitted <= 0)
                {
                    ev.HasMorePages = false;
                    return;
                }

                var chunk = remainingText.Length <= charsFitted ? remainingText : remainingText.Substring(0, charsFitted);
                ev.Graphics.DrawString(chunk, font, Brushes.Black, bounds, sf);
                position += charsFitted;
                ev.HasMorePages = position < fullText.Length;
            };

            // Make the Print button reliable by showing PrintDialog and catching errors.
            using var dlg = new PrintPreviewDialog { Document = doc };
            dlg.Shown += (_, __) =>
            {
                try
                {
                    var toolStrip = FindFirstToolStrip(dlg);
                    if (toolStrip == null) return;

                    // Default name in WinForms is usually "printToolStripButton"
                    var printButton = toolStrip.Items
                        .OfType<ToolStripButton>()
                        .FirstOrDefault(b => string.Equals(b.Name, "printToolStripButton", StringComparison.OrdinalIgnoreCase))
                        ?? toolStrip.Items.OfType<ToolStripButton>().FirstOrDefault(b => b.ToolTipText?.Contains("Print", StringComparison.OrdinalIgnoreCase) == true);

                    if (printButton == null) return;

                    // Replace default behavior
                    printButton.Click -= PrintButton_Click_NoThrow;
                    printButton.Click += PrintButton_Click_NoThrow;
                }
                catch
                {
                    // ignore - preview still works even if we can't hook the button
                }
            };

            void PrintButton_Click_NoThrow(object? s, EventArgs e2)
            {
                using var pd = new PrintDialog { Document = doc, UseEXDialog = true };
                if (pd.ShowDialog(dlg) != DialogResult.OK) return;
                try
                {
                    doc.Print();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(dlg, $"خطا در چاپ: {ex.Message}", "چاپ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            dlg.ShowDialog();
            font.Dispose();
        }

        private static ToolStrip? FindFirstToolStrip(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is ToolStrip ts) return ts;
                var nested = FindFirstToolStrip(c);
                if (nested != null) return nested;
            }
            return null;
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "آیا مطمئن هستید که می‌خواهید از سیستم خارج شوید؟",
                "تأیید خروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _sessionManager.ClearSession();
                Application.Restart();
            }
        }

        private void BtnManageCategories_Click(object? sender, EventArgs e)
        {
            using var form = new CategoryManagementForm();
            form.ShowDialog();
            LoadCategories();
        }

        private void BtnStructure_Click(object? sender, EventArgs e)
        {
            using var form = new OrgStructureViewForm();
            form.ShowDialog();
        }

        private void BtnManageStructure_Click(object? sender, EventArgs e)
        {
            using var form = new OrgStructureManagementForm();
            form.ShowDialog();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var form = new AddEditFAQForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCategories();
                RefreshQuestions();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (lstQuestions.SelectedItem is FAQ faq)
            {
                using var form = new AddEditFAQForm(faq);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCategories();
                    RefreshQuestions();
                }
            }
            else
            {
                MessageBox.Show("لطفاً یک سوال را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (lstQuestions.SelectedItem is FAQ faq)
            {
                var result = MessageBox.Show($"آیا مطمئن هستید که می‌خواهید این سوال را حذف کنید؟\n\n{faq.Question}",
                    "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DatabaseHelper.DeleteFAQ(faq.Id);
                        LoadCategories();
                        RefreshQuestions();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در حذف: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("لطفاً یک سوال را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LstQuestions_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstQuestions.SelectedIndex >= 0 && lstQuestions.SelectedItem is FAQ faq)
            {
                try
                {
                    rtbAnswer.Rtf = faq.Answer;
                }
                catch
                {
                    rtbAnswer.Text = faq.Answer;
                }
                lblLastUpdated.Text = faq.LastUpdated.HasValue
                    ? "آخرین به‌روزرسانی: " + faq.LastUpdated.Value.ToString("yyyy/MM/dd")
                    : "";

                RenderAttachments(faq.Id);
            }
            else
            {
                lblLastUpdated.Text = "";
                flpAttachments.Controls.Clear();
                flpImageThumbs.Controls.Clear();
                picImagePreview.Image?.Dispose();
                picImagePreview.Image = null;
                picImagePreview.Visible = false;
                flpImageThumbs.Visible = false;
            }
        }

        private void RenderAttachments(int faqId)
        {
            var atts = DatabaseHelper.GetAttachments(faqId);

            // Reset
            flpAttachments.SuspendLayout();
            flpImageThumbs.SuspendLayout();
            flpAttachments.Controls.Clear();
            flpImageThumbs.Controls.Clear();
            picImagePreview.Image?.Dispose();
            picImagePreview.Image = null;

            if (atts.Count == 0)
            {
                flpAttachments.Visible = false;
                flpImageThumbs.Visible = false;
                picImagePreview.Visible = false;
                flpImageThumbs.ResumeLayout();
                flpAttachments.ResumeLayout();
                return;
            }

            // Videos: show play buttons inside program
            var videos = atts.Where(a => string.Equals(a.Type, "video", StringComparison.OrdinalIgnoreCase)).ToList();
            var images = atts.Where(a => string.Equals(a.Type, "image", StringComparison.OrdinalIgnoreCase)).ToList();
            var others = atts.Where(a => a.Type != "video" && a.Type != "image").ToList();

            flpAttachments.Visible = videos.Count > 0 || others.Count > 0;
            foreach (var v in videos)
            {
                var btn = new Button
                {
                    AutoSize = true,
                    Height = 28,
                    Text = "▶ پخش: " + v.FileName,
                    BackColor = Color.FromArgb(232, 238, 242),
                    FlatStyle = FlatStyle.Flat,
                    Margin = new Padding(6, 4, 6, 4)
                };
                btn.FlatAppearance.BorderColor = AccentBlue;
                btn.Click += (_, __) => PlayVideoInsideApp(v.RelativePath);
                flpAttachments.Controls.Add(btn);
            }

            foreach (var f in others)
            {
                var link = new LinkLabel
                {
                    AutoSize = true,
                    Text = "📎 " + f.FileName,
                    LinkColor = Color.FromArgb(41, 128, 185),
                    ActiveLinkColor = Color.FromArgb(31, 97, 141),
                    VisitedLinkColor = Color.FromArgb(41, 128, 185),
                    Margin = new Padding(6, 6, 6, 6)
                };
                link.Click += (_, __) => OpenAttachment(f.RelativePath);
                flpAttachments.Controls.Add(link);
            }

            // Images: show preview + thumbnails inside program
            flpImageThumbs.Visible = images.Count > 0;
            picImagePreview.Visible = images.Count > 0;
            if (images.Count > 0)
            {
                SetImagePreview(images[0].RelativePath);
                foreach (var img in images)
                {
                    var thumb = new PictureBox
                    {
                        Width = 68,
                        Height = 68,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BorderStyle = BorderStyle.FixedSingle,
                        Margin = new Padding(6),
                        Cursor = Cursors.Hand
                    };
                    thumb.Image = LoadImageNoLock(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, img.RelativePath), maxSize: 200);
                    thumb.Click += (_, __) => SetImagePreview(img.RelativePath);
                    flpImageThumbs.Controls.Add(thumb);
                }
            }

            flpImageThumbs.ResumeLayout();
            flpAttachments.ResumeLayout();
        }

        private void SetImagePreview(string relativePath)
        {
            try
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                if (!File.Exists(full)) return;
                picImagePreview.Image?.Dispose();
                picImagePreview.Image = LoadImageNoLock(full, maxSize: 1600);
                _currentPreviewImagePath = full;
            }
            catch
            {
                // ignore
            }
        }

        private void OpenImageViewerIfAvailable()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentPreviewImagePath) || !File.Exists(_currentPreviewImagePath))
                    return;

                using var img = Image.FromFile(_currentPreviewImagePath);
                // clone to keep file free
                using var clone = new Bitmap(img);
                using var viewer = new ImageViewerForm(new Bitmap(clone), Path.GetFileName(_currentPreviewImagePath));
                viewer.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"خطا در نمایش عکس: {ex.Message}", "عکس", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static Image LoadImageNoLock(string path, int maxSize)
        {
            // Read bytes to avoid locking the file on disk
            var bytes = File.ReadAllBytes(path);
            using var ms = new MemoryStream(bytes);
            using var img = Image.FromStream(ms);
            var scale = Math.Min(1.0, (double)maxSize / Math.Max(img.Width, img.Height));
            int w = (int)(img.Width * scale);
            int h = (int)(img.Height * scale);
            var bmp = new Bitmap(w, h);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImage(img, 0, 0, w, h);
            return bmp;
        }

        private void PlayVideoInsideApp(string relativePath)
        {
            string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            if (!File.Exists(full))
            {
                MessageBox.Show(this, "فایل ویدیو پیدا نشد.", "ویدیو", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var form = new VideoPlayerForm(full);
            form.ShowDialog(this);
        }

        private void OpenAttachment(string relativePath)
        {
            try
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                if (!File.Exists(full))
                {
                    MessageBox.Show(this, "فایل ضمیمه پیدا نشد. ممکن است فایل از پوشه برنامه حذف شده باشد.", "ضمیمه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"خطا در باز کردن ضمیمه: {ex.Message}", "ضمیمه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Applies UI restrictions based on user role
        /// </summary>
        private void ApplyRoleBasedPermissions()
        {
            bool isAdmin = _sessionManager.IsAdmin;

            // Show/hide management buttons based on role
            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;
            btnManageCategories.Visible = isAdmin;
            btnManageStructure.Visible = isAdmin;
            panelButtons.Visible = isAdmin;

            // Update form title to show current user
            if (_sessionManager.CurrentUser != null)
            {
                this.Text = $"راهنمای پرستاران - {_sessionManager.CurrentUser.DisplayName} ({(_sessionManager.IsAdmin ? "مدیر" : "کاربر")})";
            }
        }

        private void lstQuestions_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
