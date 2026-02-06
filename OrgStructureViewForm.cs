using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Models;

namespace NurseGuideApp
{
    /// <summary>
    /// فرم نمایش ساختار بیمارستان (واحدها و نقش‌ها) برای آشنایی کاربران. فقط خواندنی.
    /// </summary>
    public class OrgStructureViewForm : Form
    {
        private ComboBox _cmbUnit = null!;
        private ListBox _lstRoles = null!;
        private RichTextBox _rtbDuties = null!;
        private Button _btnClose = null!;
        private List<OrgUnit> _units = new();
        private List<OrgRole> _allRoles = new();
        private static readonly string PlaceholderDuties = "یک نقش را از لیست انتخاب کنید تا توضیح آن نمایش داده شود.";

        public OrgStructureViewForm()
        {
            Text = "ساختار بیمارستان و نقش‌ها";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false; // چیدمان LTR تا واحدها و نقش‌ها کامل دیده شوند، متن‌ها RTL می‌مانند
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new System.Drawing.Size(720, 480);
            ClientSize = new System.Drawing.Size(800, 520);
            BackColor = System.Drawing.Color.FromArgb(248, 246, 243);
            Font = new System.Drawing.Font("Tahoma", 10.2f);
            AutoScroll = false;

            _btnClose = new Button
            {
                Text = "بستن",
                Size = new System.Drawing.Size(100, 36),
                Font = new System.Drawing.Font("Tahoma", 10.2f)
            };
            var pnlBottom = new Panel { Height = 52, BackColor = BackColor, Dock = DockStyle.Fill };
            pnlBottom.Controls.Add(_btnClose);
            _btnClose.Location = new System.Drawing.Point(12, 8);

            var pnlFilter = new FlowLayoutPanel
            {
                Height = 56,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 10, 10, 10),
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = BackColor
            };
            _cmbUnit = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 280,
                DropDownWidth = 320,
                DropDownHeight = 220,
                Font = new System.Drawing.Font("Tahoma", 10.2f),
                MaxDropDownItems = 15
            };
            var lblUnit = new Label { Text = "واحد:", AutoSize = true, Margin = new Padding(0, 8, 8, 0) };
            pnlFilter.Controls.Add(_cmbUnit);
            pnlFilter.Controls.Add(lblUnit);

            var mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = BackColor,
                Padding = new Padding(0)
            };
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlList = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.FromArgb(248, 250, 252), Padding = new Padding(0), Margin = new Padding(0) };
            var lblRoles = new Label
            {
                Text = "نقش‌ها",
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = System.Drawing.Color.FromArgb(91, 155, 213),
                ForeColor = System.Drawing.Color.White,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding = new Padding(8, 0, 8, 0),
                Font = new System.Drawing.Font("Tahoma", 10.2f, System.Drawing.FontStyle.Bold)
            };
            var pnlListWrap = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(248, 250, 252),
                ColumnCount = 1,
                RowCount = 1,
                Padding = new Padding(6, 6, 6, 6)
            };
            pnlListWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlListWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _lstRoles = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Tahoma", 10.2f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = System.Drawing.Color.White,
                HorizontalScrollbar = true,
                IntegralHeight = false,
                ItemHeight = 22
            };
            pnlListWrap.Controls.Add(_lstRoles, 0, 0);
            pnlList.Controls.Add(pnlListWrap);
            pnlList.Controls.Add(lblRoles);
            pnlList.RightToLeft = RightToLeft.Yes;

            var pnlDuties = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.White, Padding = new Padding(0), Margin = new Padding(0) };
            var lblDuties = new Label
            {
                Text = "توضیح در خصوص نقش",
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = System.Drawing.Color.FromArgb(91, 155, 213),
                ForeColor = System.Drawing.Color.White,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding = new Padding(8, 0, 8, 0),
                Font = new System.Drawing.Font("Tahoma", 10.2f, System.Drawing.FontStyle.Bold)
            };
            var pnlRtbWrap = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                ColumnCount = 1,
                RowCount = 1,
                Padding = new Padding(10, 10, 10, 10)
            };
            pnlRtbWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlRtbWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rtbDuties = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Tahoma", 10.2f),
                RightToLeft = RightToLeft.Yes,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Text = PlaceholderDuties
            };
            pnlRtbWrap.Controls.Add(_rtbDuties, 0, 0);
            pnlDuties.Controls.Add(pnlRtbWrap);
            pnlDuties.Controls.Add(lblDuties);
            pnlDuties.RightToLeft = RightToLeft.Yes;

            mainTable.Controls.Add(pnlList, 0, 0);
            mainTable.Controls.Add(pnlDuties, 1, 0);

            // بهترین روش: یک TableLayoutPanel ریشه با Padding — فاصله از عنوان و لبه‌ها یک‌جا و قطعی اعمال می‌شود
            const int padTop = 20;   // فاصله از نوار عنوان
            const int padSides = 12;
            const int padBottom = 12;
            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = BackColor,
                Padding = new Padding(padSides, padTop, padSides, padBottom)
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));   // نوار واحد
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // محتوای اصلی
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // نوار دکمه
            rootLayout.Controls.Add(pnlFilter, 0, 0);
            rootLayout.Controls.Add(mainTable, 0, 1);
            rootLayout.Controls.Add(pnlBottom, 0, 2);
            Controls.Add(rootLayout);

            this.Shown += (_, __) => CmbUnit_SelectedIndexChanged(_cmbUnit, EventArgs.Empty);

            _cmbUnit.SelectedIndexChanged += CmbUnit_SelectedIndexChanged;
            _lstRoles.SelectedIndexChanged += LstRoles_SelectedIndexChanged;
            _btnClose.Click += (s, e) => Close();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _units = DatabaseHelper.GetAllOrgUnits();
                _allRoles = DatabaseHelper.GetAllOrgRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری ساختار: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _cmbUnit.Items.Clear();
            _cmbUnit.Items.Add("همه واحدها");
            foreach (var u in _units)
                _cmbUnit.Items.Add(u);
            // نمایش: آیتم اول رشته است؛ بقیه OrgUnit با ToString() = Name
            _cmbUnit.SelectedIndex = 0;
        }

        private void CmbUnit_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _lstRoles.Items.Clear();
            int idx = _cmbUnit.SelectedIndex;
            if (idx < 0) return;

            List<OrgRole> roles;
            if (idx == 0)
            {
                roles = _allRoles;
                _rtbDuties.Text = PlaceholderDuties;
            }
            else if (idx >= 1 && idx - 1 < _units.Count)
            {
                var unit = _units[idx - 1];
                roles = _allRoles.Where(r => r.UnitId == unit.Id).ToList();
                _rtbDuties.Text = string.IsNullOrEmpty(unit.Description)
                    ? PlaceholderDuties
                    : $"[توضیحات واحد: {unit.Name}]\r\n\r\n{unit.Description}";
            }
            else
                return;

            foreach (var r in roles)
                _lstRoles.Items.Add(r);
            _lstRoles.DisplayMember = "Name";
            UpdateRolesListHorizontalExtent();
            ScrollDutiesToTop();
        }

        private void UpdateRolesListHorizontalExtent()
        {
            if (_lstRoles.Items.Count == 0) return;
            using var g = _lstRoles.CreateGraphics();
            int maxW = 0;
            foreach (var item in _lstRoles.Items)
            {
                string text = item is OrgRole r ? r.ToString() : item?.ToString() ?? "";
                if (string.IsNullOrEmpty(text)) continue;
                var sz = g.MeasureString(text, _lstRoles.Font);
                if ((int)sz.Width > maxW) maxW = (int)sz.Width;
            }
            _lstRoles.HorizontalExtent = Math.Max(maxW + 8, _lstRoles.Width);
        }

        private void LstRoles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_lstRoles.SelectedItem is not OrgRole role)
            {
                // اگر نقش انتخاب نشده، توضیحات واحد انتخاب‌شده را نشان بده (در صورت وجود)
                int idx = _cmbUnit.SelectedIndex;
                if (idx >= 1 && idx - 1 < _units.Count)
                {
                    var unit = _units[idx - 1];
                    _rtbDuties.Text = string.IsNullOrEmpty(unit.Description)
                        ? PlaceholderDuties
                        : $"[توضیحات واحد: {unit.Name}]\r\n\r\n{unit.Description}";
                }
                else
                    _rtbDuties.Text = PlaceholderDuties;
                ScrollDutiesToTop();
                return;
            }
            _rtbDuties.Text = role.Duties;
            if (!string.IsNullOrEmpty(role.UnitName))
                _rtbDuties.Text = $"[واحد: {role.UnitName}]\r\n\r\n" + _rtbDuties.Text;
            ScrollDutiesToTop();
        }

        private void ScrollDutiesToTop()
        {
            _rtbDuties.SelectionStart = 0;
            _rtbDuties.SelectionLength = 0;
            _rtbDuties.ScrollToCaret();
        }
    }
}
