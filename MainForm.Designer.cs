namespace NurseGuideApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbCategories = new System.Windows.Forms.ComboBox();
            this.lstQuestions = new System.Windows.Forms.ListBox();
            this.rtbAnswer = new System.Windows.Forms.RichTextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblLastUpdated = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelListContainer = new System.Windows.Forms.Panel();
            this.lblQuestionsTitle = new System.Windows.Forms.Label();
            this.panelAnswerContainer = new System.Windows.Forms.Panel();
            this.flpAttachments = new System.Windows.Forms.FlowLayoutPanel();
            this.picImagePreview = new System.Windows.Forms.PictureBox();
            this.flpImageThumbs = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTop = new System.Windows.Forms.Panel();
            this.flowLayoutSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.panelButtonsArea = new System.Windows.Forms.Panel();
            this.flowLayoutUserButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnZoomOut = new System.Windows.Forms.Button();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnStructure = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnManageCategories = new System.Windows.Forms.Button();
            this.btnManageStructure = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.flowLayoutSearch.SuspendLayout();
            this.panelButtonsArea.SuspendLayout();
            this.flowLayoutUserButtons.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.panelListContainer.SuspendLayout();
            this.panelAnswerContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.panelTop.Controls.Add(this.panelButtonsArea);
            this.panelTop.Controls.Add(this.flowLayoutSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(12);
            this.panelTop.Size = new System.Drawing.Size(900, 120);
            this.panelTop.TabIndex = 0;
            // 
            // flowLayoutSearch
            // 
            this.flowLayoutSearch.Controls.Add(this.lblSearch);
            this.flowLayoutSearch.Controls.Add(this.txtSearch);
            this.flowLayoutSearch.Controls.Add(this.lblCategory);
            this.flowLayoutSearch.Controls.Add(this.cmbCategories);
            this.flowLayoutSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutSearch.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutSearch.Location = new System.Drawing.Point(412, 12);
            this.flowLayoutSearch.Name = "flowLayoutSearch";
            this.flowLayoutSearch.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.flowLayoutSearch.Size = new System.Drawing.Size(476, 96);
            this.flowLayoutSearch.TabIndex = 0;
            this.flowLayoutSearch.WrapContents = false;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSearch.Location = new System.Drawing.Point(408, 7);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(57, 21);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "جستجو:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSearch.Location = new System.Drawing.Point(268, 4);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(8, 0, 12, 0);
            this.txtSearch.MinimumSize = new System.Drawing.Size(240, 34);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(248, 28);
            this.txtSearch.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblCategory.Location = new System.Drawing.Point(247, 7);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(78, 21);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "دسته‌بندی:";
            this.lblCategory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbCategories
            // 
            this.cmbCategories.DropDownHeight = 260;
            this.cmbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategories.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbCategories.FormattingEnabled = true;
            this.cmbCategories.IntegralHeight = false;
            this.cmbCategories.Location = new System.Drawing.Point(56, 4);
            this.cmbCategories.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cmbCategories.MinimumSize = new System.Drawing.Size(200, 0);
            this.cmbCategories.Name = "cmbCategories";
            this.cmbCategories.Size = new System.Drawing.Size(218, 29);
            this.cmbCategories.TabIndex = 3;
            // 
            // panelButtonsArea
            // 
            this.panelButtonsArea.Controls.Add(this.flowLayoutUserButtons);
            this.panelButtonsArea.Controls.Add(this.panelButtons);
            this.panelButtonsArea.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelButtonsArea.Location = new System.Drawing.Point(488, 12);
            this.panelButtonsArea.Name = "panelButtonsArea";
            this.panelButtonsArea.Size = new System.Drawing.Size(560, 96);
            this.panelButtonsArea.TabIndex = 1;
            // 
            // flowLayoutUserButtons
            // 
            this.flowLayoutUserButtons.Controls.Add(this.btnLogout);
            this.flowLayoutUserButtons.Controls.Add(this.btnStructure);
            this.flowLayoutUserButtons.Controls.Add(this.btnPrint);
            this.flowLayoutUserButtons.Controls.Add(this.btnZoomOut);
            this.flowLayoutUserButtons.Controls.Add(this.btnZoomIn);
            this.flowLayoutUserButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutUserButtons.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutUserButtons.Name = "flowLayoutUserButtons";
            this.flowLayoutUserButtons.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.flowLayoutUserButtons.Size = new System.Drawing.Size(400, 44);
            this.flowLayoutUserButtons.TabIndex = 0;
            this.flowLayoutUserButtons.WrapContents = false;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.Location = new System.Drawing.Point(306, 5);
            this.btnLogout.MinimumSize = new System.Drawing.Size(90, 36);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(91, 36);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "خروج";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnPrint.Location = new System.Drawing.Point(164, 5);
            this.btnPrint.MinimumSize = new System.Drawing.Size(130, 36);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(138, 36);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "چاپ این مطلب";
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnStructure
            // 
            this.btnStructure.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnStructure.Location = new System.Drawing.Point(164, 5);
            this.btnStructure.MinimumSize = new System.Drawing.Size(130, 36);
            this.btnStructure.Name = "btnStructure";
            this.btnStructure.Size = new System.Drawing.Size(138, 36);
            this.btnStructure.TabIndex = 5;
            this.btnStructure.Text = "ساختار بیمارستان";
            this.btnStructure.UseVisualStyleBackColor = true;
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(216)))), ((int)(((byte)(222)))));
            this.btnZoomOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(188)))), ((int)(((byte)(198)))));
            this.btnZoomOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoomOut.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnZoomOut.Location = new System.Drawing.Point(118, 5);
            this.btnZoomOut.MinimumSize = new System.Drawing.Size(44, 36);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(44, 36);
            this.btnZoomOut.TabIndex = 2;
            this.btnZoomOut.Text = "−";
            this.btnZoomOut.UseVisualStyleBackColor = false;
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(217)))), ((int)(((byte)(236)))));
            this.btnZoomIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.btnZoomIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoomIn.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnZoomIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnZoomIn.Location = new System.Drawing.Point(68, 5);
            this.btnZoomIn.MinimumSize = new System.Drawing.Size(44, 36);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(44, 36);
            this.btnZoomIn.TabIndex = 3;
            this.btnZoomIn.Text = "+";
            this.btnZoomIn.UseVisualStyleBackColor = false;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnManageStructure);
            this.panelButtons.Controls.Add(this.btnManageCategories);
            this.panelButtons.Controls.Add(this.btnDelete);
            this.panelButtons.Controls.Add(this.btnEdit);
            this.panelButtons.Controls.Add(this.btnAdd);
            this.panelButtons.Location = new System.Drawing.Point(0, 50);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(560, 46);
            this.panelButtons.TabIndex = 1;
            this.panelButtons.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAdd.Location = new System.Drawing.Point(220, 4);
            this.btnAdd.MinimumSize = new System.Drawing.Size(100, 36);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(106, 36);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "افزودن سوال";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnEdit.Location = new System.Drawing.Point(112, 4);
            this.btnEdit.MinimumSize = new System.Drawing.Size(100, 36);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(106, 36);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "ویرایش";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDelete.Location = new System.Drawing.Point(4, 4);
            this.btnDelete.MinimumSize = new System.Drawing.Size(100, 36);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(106, 36);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnManageCategories
            // 
            this.btnManageCategories.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnManageCategories.Location = new System.Drawing.Point(328, 4);
            this.btnManageCategories.MinimumSize = new System.Drawing.Size(108, 36);
            this.btnManageCategories.Name = "btnManageCategories";
            this.btnManageCategories.Size = new System.Drawing.Size(114, 36);
            this.btnManageCategories.TabIndex = 3;
            this.btnManageCategories.Text = "مدیریت دسته‌ها";
            this.btnManageCategories.UseVisualStyleBackColor = true;
            // 
            // btnManageStructure
            // 
            this.btnManageStructure.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnManageStructure.Location = new System.Drawing.Point(436, 4);
            this.btnManageStructure.MinimumSize = new System.Drawing.Size(120, 36);
            this.btnManageStructure.Name = "btnManageStructure";
            this.btnManageStructure.Size = new System.Drawing.Size(122, 36);
            this.btnManageStructure.TabIndex = 6;
            this.btnManageStructure.Text = "مدیریت ساختار";
            this.btnManageStructure.UseVisualStyleBackColor = true;
            // 
            // panelListContainer
            // 
            this.panelListContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.panelListContainer.Controls.Add(this.lstQuestions);
            this.panelListContainer.Controls.Add(this.lblQuestionsTitle);
            this.panelListContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelListContainer.Location = new System.Drawing.Point(0, 0);
            this.panelListContainer.Name = "panelListContainer";
            this.panelListContainer.Size = new System.Drawing.Size(286, 430);
            this.panelListContainer.TabIndex = 0;
            this.panelListContainer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // lblQuestionsTitle
            // 
            this.lblQuestionsTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(155)))), ((int)(((byte)(213)))));
            this.lblQuestionsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuestionsTitle.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuestionsTitle.ForeColor = System.Drawing.Color.White;
            this.lblQuestionsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblQuestionsTitle.Name = "lblQuestionsTitle";
            this.lblQuestionsTitle.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblQuestionsTitle.Size = new System.Drawing.Size(286, 36);
            this.lblQuestionsTitle.TabIndex = 0;
            this.lblQuestionsTitle.Text = "سوالات برای مطالعه";
            this.lblQuestionsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lstQuestions
            // 
            this.lstQuestions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(248)))));
            this.lstQuestions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstQuestions.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstQuestions.FormattingEnabled = true;
            this.lstQuestions.ItemHeight = 34;
            this.lstQuestions.Location = new System.Drawing.Point(0, 36);
            this.lstQuestions.Name = "lstQuestions";
            this.lstQuestions.Size = new System.Drawing.Size(286, 394);
            this.lstQuestions.TabIndex = 1;
            this.lstQuestions.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            // 
            // panelAnswerContainer
            // 
            this.panelAnswerContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(251)))));
            this.panelAnswerContainer.Controls.Add(this.rtbAnswer);
            this.panelAnswerContainer.Controls.Add(this.flpImageThumbs);
            this.panelAnswerContainer.Controls.Add(this.picImagePreview);
            this.panelAnswerContainer.Controls.Add(this.flpAttachments);
            this.panelAnswerContainer.Controls.Add(this.lblLastUpdated);
            this.panelAnswerContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAnswerContainer.Location = new System.Drawing.Point(0, 0);
            this.panelAnswerContainer.Name = "panelAnswerContainer";
            this.panelAnswerContainer.Size = new System.Drawing.Size(608, 430);
            this.panelAnswerContainer.TabIndex = 0;
            this.panelAnswerContainer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // flpAttachments
            // 
            this.flpAttachments.AutoScroll = true;
            this.flpAttachments.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAttachments.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpAttachments.Location = new System.Drawing.Point(0, 28);
            this.flpAttachments.Name = "flpAttachments";
            this.flpAttachments.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.flpAttachments.Size = new System.Drawing.Size(608, 34);
            this.flpAttachments.TabIndex = 2;
            this.flpAttachments.WrapContents = false;
            // 
            // picImagePreview
            // 
            this.picImagePreview.BackColor = System.Drawing.Color.White;
            this.picImagePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picImagePreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.picImagePreview.Location = new System.Drawing.Point(0, 62);
            this.picImagePreview.Name = "picImagePreview";
            this.picImagePreview.Size = new System.Drawing.Size(608, 220);
            this.picImagePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagePreview.TabIndex = 3;
            this.picImagePreview.TabStop = false;
            // 
            // flpImageThumbs
            // 
            this.flpImageThumbs.AutoScroll = true;
            this.flpImageThumbs.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpImageThumbs.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpImageThumbs.Location = new System.Drawing.Point(0, 282);
            this.flpImageThumbs.Name = "flpImageThumbs";
            this.flpImageThumbs.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.flpImageThumbs.Size = new System.Drawing.Size(608, 86);
            this.flpImageThumbs.TabIndex = 4;
            this.flpImageThumbs.WrapContents = false;
            // 
            // lblLastUpdated
            // 
            this.lblLastUpdated.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLastUpdated.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLastUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(154)))));
            this.lblLastUpdated.Location = new System.Drawing.Point(0, 0);
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Padding = new System.Windows.Forms.Padding(8, 6, 8, 4);
            this.lblLastUpdated.Size = new System.Drawing.Size(608, 28);
            this.lblLastUpdated.TabIndex = 1;
            this.lblLastUpdated.Text = "";
            // 
            // rtbAnswer
            // 
            this.rtbAnswer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(251)))));
            this.rtbAnswer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbAnswer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbAnswer.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rtbAnswer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.rtbAnswer.Location = new System.Drawing.Point(0, 368);
            this.rtbAnswer.Margin = new System.Windows.Forms.Padding(8);
            this.rtbAnswer.Name = "rtbAnswer";
            this.rtbAnswer.ReadOnly = true;
            this.rtbAnswer.Size = new System.Drawing.Size(608, 62);
            this.rtbAnswer.TabIndex = 0;
            this.rtbAnswer.Text = "";
            // 
            // splitContainer1 — چپ: سوالات، راست: پاسخ (کل فضا)
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 120);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitContainer1.Panel1MinSize = 260;
            this.splitContainer1.Panel2MinSize = 400;
            this.splitContainer1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.splitContainer1.Size = new System.Drawing.Size(900, 430);
            // default is overridden on first show to 30/70
            this.splitContainer1.SplitterDistance = 286;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 1;
            // 
            // splitContainer1.Panel1 — لیست سوالات (سمت چپ)
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panelListContainer);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer1.Panel2 — محیط مطالعه/پاسخ (سمت راست، پر کردن کل فضا)
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panelAnswerContainer);
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(243)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "راهنمای پرستاران";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelListContainer.ResumeLayout(false);
            this.panelAnswerContainer.ResumeLayout(false);
            this.flowLayoutSearch.ResumeLayout(false);
            this.flowLayoutSearch.PerformLayout();
            this.panelButtonsArea.ResumeLayout(false);
            this.flowLayoutUserButtons.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutSearch;
        private System.Windows.Forms.Panel panelButtonsArea;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutUserButtons;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbCategories;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panelListContainer;
        private System.Windows.Forms.Label lblQuestionsTitle;
        private System.Windows.Forms.ListBox lstQuestions;
        private System.Windows.Forms.Panel panelAnswerContainer;
        private System.Windows.Forms.FlowLayoutPanel flpAttachments;
        private System.Windows.Forms.PictureBox picImagePreview;
        private System.Windows.Forms.FlowLayoutPanel flpImageThumbs;
        private System.Windows.Forms.RichTextBox rtbAnswer;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnManageCategories;
        private System.Windows.Forms.Button btnManageStructure;
        private System.Windows.Forms.Button btnStructure;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnZoomOut;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.Label lblLastUpdated;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
