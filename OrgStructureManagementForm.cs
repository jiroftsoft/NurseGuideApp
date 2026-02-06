using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using NurseGuideApp.Data;
using NurseGuideApp.Models;

namespace NurseGuideApp
{
    /// <summary>
    /// فرم مدیریت واحدها و نقش‌های ساختار بیمارستان (فقط ادمین).
    /// </summary>
    public class OrgStructureManagementForm : Form
    {
        private TabControl _tabControl = null!;
        private ListBox _lstUnits = null!;
        private ListBox _lstRoles = null!;
        private Button _btnUnitAdd, _btnUnitEdit, _btnUnitDelete = null!;
        private Button _btnRoleAdd, _btnRoleEdit, _btnRoleDelete = null!;
        private Button _btnClose = null!;
        private List<OrgUnit> _units = new();
        private List<OrgRole> _roles = new();

        public OrgStructureManagementForm()
        {
            Text = "مدیریت ساختار بیمارستان (واحدها و نقش‌ها)";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new System.Drawing.Size(520, 420);
            ClientSize = new System.Drawing.Size(560, 460);
            BackColor = System.Drawing.Color.White;
            Font = new System.Drawing.Font("Tahoma", 10.2f);

            _tabControl = new TabControl { Dock = DockStyle.Fill };
            var tabUnits = new TabPage("واحدها");
            var tabRoles = new TabPage("نقش‌ها");

            // Tab واحدها
            _lstUnits = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Tahoma", 10.2f),
                DisplayMember = "Name"
            };
            var pnlUnitButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8, 4, 8, 4)
            };
            _btnUnitAdd = new Button { Text = "افزودن واحد", Size = new System.Drawing.Size(110, 34) };
            _btnUnitEdit = new Button { Text = "ویرایش", Size = new System.Drawing.Size(90, 34) };
            _btnUnitDelete = new Button { Text = "حذف", Size = new System.Drawing.Size(90, 34) };
            pnlUnitButtons.Controls.AddRange(new Control[] { _btnUnitDelete, _btnUnitEdit, _btnUnitAdd });
            tabUnits.Controls.Add(_lstUnits);
            tabUnits.Controls.Add(pnlUnitButtons);

            // Tab نقش‌ها
            _lstRoles = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Tahoma", 10.2f),
                DisplayMember = "Name"
            };
            var pnlRoleButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8, 4, 8, 4)
            };
            _btnRoleAdd = new Button { Text = "افزودن نقش", Size = new System.Drawing.Size(110, 34) };
            _btnRoleEdit = new Button { Text = "ویرایش", Size = new System.Drawing.Size(90, 34) };
            _btnRoleDelete = new Button { Text = "حذف", Size = new System.Drawing.Size(90, 34) };
            pnlRoleButtons.Controls.AddRange(new Control[] { _btnRoleDelete, _btnRoleEdit, _btnRoleAdd });
            tabRoles.Controls.Add(_lstRoles);
            tabRoles.Controls.Add(pnlRoleButtons);

            _tabControl.TabPages.Add(tabUnits);
            _tabControl.TabPages.Add(tabRoles);
            Controls.Add(_tabControl);

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(10, 6, 10, 6) };
            _btnClose = new Button { Text = "بستن", Size = new System.Drawing.Size(100, 36) };
            _btnClose.Location = new System.Drawing.Point(10, 6);
            pnlBottom.Controls.Add(_btnClose);
            Controls.Add(pnlBottom);

            _btnUnitAdd.Click += BtnUnitAdd_Click;
            _btnUnitEdit.Click += BtnUnitEdit_Click;
            _btnUnitDelete.Click += BtnUnitDelete_Click;
            _btnRoleAdd.Click += BtnRoleAdd_Click;
            _btnRoleEdit.Click += BtnRoleEdit_Click;
            _btnRoleDelete.Click += BtnRoleDelete_Click;
            _btnClose.Click += (s, e) => Close();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _units = DatabaseHelper.GetAllOrgUnits();
                _roles = DatabaseHelper.GetAllOrgRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _lstUnits.Items.Clear();
            foreach (var u in _units) _lstUnits.Items.Add(u);
            _lstRoles.Items.Clear();
            foreach (var r in _roles) _lstRoles.Items.Add(r);
        }

        private void BtnUnitAdd_Click(object? sender, EventArgs e)
        {
            using var dlg = new UnitEditForm(null);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                int order = _units.Count;
                DatabaseHelper.AddOrgUnit(dlg.UnitName, dlg.Description, order);
                LoadData();
                MessageBox.Show("واحد اضافه شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUnitEdit_Click(object? sender, EventArgs e)
        {
            if (_lstUnits.SelectedItem is not OrgUnit u)
            {
                MessageBox.Show("یک واحد را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var dlg = new UnitEditForm(u);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                DatabaseHelper.UpdateOrgUnit(u.Id, dlg.UnitName, dlg.Description, u.DisplayOrder);
                LoadData();
                MessageBox.Show("واحد ویرایش شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUnitDelete_Click(object? sender, EventArgs e)
        {
            if (_lstUnits.SelectedItem is not OrgUnit u)
            {
                MessageBox.Show("یک واحد را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"حذف واحد «{u.Name}»؟ نقش‌های این واحد هم حذف می‌شوند.", "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                DatabaseHelper.DeleteOrgUnit(u.Id);
                LoadData();
                MessageBox.Show("واحد حذف شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoleAdd_Click(object? sender, EventArgs e)
        {
            if (_units.Count == 0)
            {
                MessageBox.Show("ابتدا حداقل یک واحد تعریف کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var dlg = new RoleEditForm(_units, null);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                DatabaseHelper.AddOrgRole(dlg.UnitId, dlg.RoleName, dlg.Duties, 0);
                LoadData();
                MessageBox.Show("نقش اضافه شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoleEdit_Click(object? sender, EventArgs e)
        {
            if (_lstRoles.SelectedItem is not OrgRole r)
            {
                MessageBox.Show("یک نقش را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var dlg = new RoleEditForm(_units, r);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                DatabaseHelper.UpdateOrgRole(r.Id, dlg.UnitId, dlg.RoleName, dlg.Duties, r.DisplayOrder);
                LoadData();
                MessageBox.Show("نقش ویرایش شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRoleDelete_Click(object? sender, EventArgs e)
        {
            if (_lstRoles.SelectedItem is not OrgRole r)
            {
                MessageBox.Show("یک نقش را انتخاب کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"حذف نقش «{r.Name}»؟", "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                DatabaseHelper.DeleteOrgRole(r.Id);
                LoadData();
                MessageBox.Show("نقش حذف شد.", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// دیالوگ افزودن/ویرایش نقش (واحد، نام، وظایف).
    /// </summary>
    public class RoleEditForm : Form
    {
        private ComboBox _cmbUnit = null!;
        private TextBox _txtName = null!;
        private TextBox _txtDuties = null!;
        private Button _btnOk, _btnCancel = null!;
        private readonly List<OrgUnit> _units;
        private readonly OrgRole? _role;

        public int UnitId { get; private set; }
        public string RoleName => _txtName.Text.Trim();
        public string Duties => _txtDuties.Text.Trim();

        public RoleEditForm(List<OrgUnit> units, OrgRole? role)
        {
            _units = units;
            _role = role;
            Text = _role == null ? "افزودن نقش" : "ویرایش نقش";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Size = new System.Drawing.Size(420, 320);
            MinimizeBox = false;
            MaximizeBox = false;
            Font = new System.Drawing.Font("Tahoma", 10.2f);

            var lblUnit = new Label { Text = "واحد:", AutoSize = true, Location = new System.Drawing.Point(340, 20) };
            _cmbUnit = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 220,
                Location = new System.Drawing.Point(110, 17),
                Font = new System.Drawing.Font("Tahoma", 10.2f)
            };
            _cmbUnit.DataSource = new List<OrgUnit>(_units);
            _cmbUnit.DisplayMember = "Name";

            var lblName = new Label { Text = "نام نقش:", AutoSize = true, Location = new System.Drawing.Point(340, 58) };
            _txtName = new TextBox { Width = 220, Location = new System.Drawing.Point(110, 55), MaxLength = 200 };
            var lblDuties = new Label { Text = "وظایف و توضیحات:", AutoSize = true, Location = new System.Drawing.Point(340, 96) };
            _txtDuties = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Size = new System.Drawing.Size(350, 120),
                Location = new System.Drawing.Point(20, 95),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new System.Drawing.Font("Tahoma", 10.2f)
            };

            _btnOk = new Button { Text = "تأیید", Size = new System.Drawing.Size(90, 32), DialogResult = DialogResult.OK };
            _btnCancel = new Button { Text = "انصراف", Size = new System.Drawing.Size(90, 32), DialogResult = DialogResult.Cancel };
            _btnOk.Location = new System.Drawing.Point(220, 225);
            _btnCancel.Location = new System.Drawing.Point(120, 225);
            AcceptButton = _btnOk;
            CancelButton = _btnCancel;

            Controls.Add(_cmbUnit);
            Controls.Add(lblUnit);
            Controls.Add(_txtName);
            Controls.Add(lblName);
            Controls.Add(_txtDuties);
            Controls.Add(lblDuties);
            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);

            if (_role != null)
            {
                _txtName.Text = _role.Name;
                _txtDuties.Text = _role.Duties;
                for (int i = 0; i < _cmbUnit.Items.Count; i++)
                {
                    if (_cmbUnit.Items[i] is OrgUnit ou && ou.Id == _role.UnitId)
                    {
                        _cmbUnit.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                if (_cmbUnit.Items.Count > 0) _cmbUnit.SelectedIndex = 0;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("نام نقش را وارد کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            if (DialogResult == DialogResult.OK && _cmbUnit.SelectedItem is OrgUnit u)
                UnitId = u.Id;
            base.OnFormClosing(e);
        }
    }

    /// <summary>
    /// دیالوگ افزودن/ویرایش واحد (نام، توضیحات).
    /// </summary>
    public class UnitEditForm : Form
    {
        private TextBox _txtName = null!;
        private TextBox _txtDescription = null!;
        private Button _btnOk, _btnCancel = null!;
        private readonly OrgUnit? _unit;

        public string UnitName => _txtName.Text.Trim();
        /// <summary>توضیحات واحد؛ رشته خالی یا null برای بدون توضیح.</summary>
        public string? Description
        {
            get
            {
                var s = _txtDescription.Text.Trim();
                return string.IsNullOrEmpty(s) ? null : s;
            }
        }

        public UnitEditForm(OrgUnit? unit)
        {
            _unit = unit;
            Text = _unit == null ? "افزودن واحد" : "ویرایش واحد";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Size = new System.Drawing.Size(420, 300);
            MinimizeBox = false;
            MaximizeBox = false;
            Font = new System.Drawing.Font("Tahoma", 10.2f);

            var lblName = new Label { Text = "نام واحد:", AutoSize = true, Location = new System.Drawing.Point(340, 20) };
            _txtName = new TextBox { Width = 220, Location = new System.Drawing.Point(110, 17), MaxLength = 200 };

            var lblDesc = new Label { Text = "توضیحات (اختیاری):", AutoSize = true, Location = new System.Drawing.Point(340, 58) };
            _txtDescription = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Size = new System.Drawing.Size(350, 120),
                Location = new System.Drawing.Point(20, 55),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new System.Drawing.Font("Tahoma", 10.2f)
            };

            _btnOk = new Button { Text = "تأیید", Size = new System.Drawing.Size(90, 32), DialogResult = DialogResult.OK };
            _btnCancel = new Button { Text = "انصراف", Size = new System.Drawing.Size(90, 32), DialogResult = DialogResult.Cancel };
            _btnOk.Location = new System.Drawing.Point(220, 185);
            _btnCancel.Location = new System.Drawing.Point(120, 185);
            AcceptButton = _btnOk;
            CancelButton = _btnCancel;

            Controls.Add(_txtName);
            Controls.Add(lblName);
            Controls.Add(_txtDescription);
            Controls.Add(lblDesc);
            Controls.Add(_btnOk);
            Controls.Add(_btnCancel);

            if (_unit != null)
            {
                _txtName.Text = _unit.Name;
                _txtDescription.Text = _unit.Description ?? "";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("نام واحد را وارد کنید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}
