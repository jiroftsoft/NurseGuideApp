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
            components = new System.ComponentModel.Container();
            txtSearch = new TextBox();
            cmbCategories = new ComboBox();
            lstQuestions = new ListBox();
            rtbAnswer = new RichTextBox();
            lblSearch = new Label();
            lblCategory = new Label();
            lblLastUpdated = new Label();
            splitContainer1 = new SplitContainer();
            panelListContainer = new Panel();
            lblQuestionsTitle = new Label();
            panelAnswerContainer = new Panel();
            flpImageThumbs = new FlowLayoutPanel();
            picImagePreview = new PictureBox();
            flpAttachments = new FlowLayoutPanel();
            panelTop = new Panel();
            panelButtonsArea = new Panel();
            flowLayoutUserButtons = new FlowLayoutPanel();
            btnLogout = new Button();
            btnStructure = new Button();
            btnPrint = new Button();
            btnZoomOut = new Button();
            btnZoomIn = new Button();
            panelButtons = new Panel();
            btnManageStructure = new Button();
            btnManageCategories = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            flowLayoutSearch = new FlowLayoutPanel();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panelListContainer.SuspendLayout();
            panelAnswerContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImagePreview).BeginInit();
            panelTop.SuspendLayout();
            panelButtonsArea.SuspendLayout();
            flowLayoutUserButtons.SuspendLayout();
            panelButtons.SuspendLayout();
            flowLayoutSearch.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Tahoma", 10.2F);
            txtSearch.Location = new Point(74, 5);
            txtSearch.Margin = new Padding(8, 0, 11, 0);
            txtSearch.MinimumSize = new Size(239, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(249, 34);
            txtSearch.TabIndex = 1;
            // 
            // cmbCategories
            // 
            cmbCategories.DropDownHeight = 260;
            cmbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategories.Font = new Font("Tahoma", 10.2F);
            cmbCategories.FormattingEnabled = true;
            cmbCategories.IntegralHeight = false;
            cmbCategories.Location = new Point(412, 5);
            cmbCategories.Margin = new Padding(8, 0, 0, 0);
            cmbCategories.MinimumSize = new Size(201, 0);
            cmbCategories.Name = "cmbCategories";
            cmbCategories.Size = new Size(218, 25);
            cmbCategories.TabIndex = 3;
            // 
            // lstQuestions
            // 
            lstQuestions.BackColor = Color.FromArgb(255, 251, 248);
            lstQuestions.BorderStyle = BorderStyle.None;
            lstQuestions.Dock = DockStyle.Fill;
            lstQuestions.DrawMode = DrawMode.OwnerDrawFixed;
            lstQuestions.Font = new Font("B Nazanin", 12F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lstQuestions.FormattingEnabled = true;
            lstQuestions.ItemHeight = 34;
            lstQuestions.Location = new Point(0, 43);
            lstQuestions.Name = "lstQuestions";
            lstQuestions.Size = new Size(297, 386);
            lstQuestions.TabIndex = 1;
            lstQuestions.SelectedIndexChanged += lstQuestions_SelectedIndexChanged_1;
            // 
            // rtbAnswer
            // 
            rtbAnswer.BackColor = Color.FromArgb(255, 253, 251);
            rtbAnswer.BorderStyle = BorderStyle.None;
            rtbAnswer.Dock = DockStyle.Fill;
            rtbAnswer.Font = new Font("Tahoma", 12F);
            rtbAnswer.ForeColor = Color.FromArgb(44, 62, 80);
            rtbAnswer.Location = new Point(0, 369);
            rtbAnswer.Margin = new Padding(8);
            rtbAnswer.Name = "rtbAnswer";
            rtbAnswer.ReadOnly = true;
            rtbAnswer.Size = new Size(598, 60);
            rtbAnswer.TabIndex = 0;
            rtbAnswer.Text = "";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Tahoma", 10.2F);
            lblSearch.Location = new Point(5, 13);
            lblSearch.Margin = new Padding(0, 8, 5, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(58, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "جستجو:";
            lblSearch.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Tahoma", 10.2F);
            lblCategory.Location = new Point(336, 13);
            lblCategory.Margin = new Padding(0, 8, 5, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(76, 17);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "دسته‌بندی:";
            lblCategory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLastUpdated
            // 
            lblLastUpdated.Dock = DockStyle.Top;
            lblLastUpdated.Font = new Font("Tahoma", 9F);
            lblLastUpdated.ForeColor = Color.FromArgb(127, 140, 154);
            lblLastUpdated.Location = new Point(0, 0);
            lblLastUpdated.Name = "lblLastUpdated";
            lblLastUpdated.Padding = new Padding(8, 5, 8, 4);
            lblLastUpdated.Size = new Size(598, 28);
            lblLastUpdated.TabIndex = 1;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 120);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panelListContainer);
            splitContainer1.Panel1.RightToLeft = RightToLeft.Yes;
            splitContainer1.Panel1MinSize = 260;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panelAnswerContainer);
            splitContainer1.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer1.Panel2MinSize = 400;
            splitContainer1.RightToLeft = RightToLeft.No;
            splitContainer1.Size = new Size(901, 429);
            splitContainer1.SplitterDistance = 297;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 1;
            // 
            // panelListContainer
            // 
            panelListContainer.BackColor = Color.FromArgb(248, 246, 243);
            panelListContainer.Controls.Add(lstQuestions);
            panelListContainer.Controls.Add(lblQuestionsTitle);
            panelListContainer.Dock = DockStyle.Fill;
            panelListContainer.Location = new Point(0, 0);
            panelListContainer.Name = "panelListContainer";
            panelListContainer.RightToLeft = RightToLeft.Yes;
            panelListContainer.Size = new Size(297, 429);
            panelListContainer.TabIndex = 0;
            // 
            // lblQuestionsTitle
            // 
            lblQuestionsTitle.BackColor = Color.FromArgb(91, 155, 213);
            lblQuestionsTitle.Dock = DockStyle.Top;
            lblQuestionsTitle.Font = new Font("B Nazanin", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblQuestionsTitle.ForeColor = Color.White;
            lblQuestionsTitle.Location = new Point(0, 0);
            lblQuestionsTitle.Name = "lblQuestionsTitle";
            lblQuestionsTitle.Padding = new Padding(8, 5, 8, 5);
            lblQuestionsTitle.Size = new Size(297, 43);
            lblQuestionsTitle.TabIndex = 0;
            lblQuestionsTitle.Text = "سوالات برای مطالعه";
            lblQuestionsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAnswerContainer
            // 
            panelAnswerContainer.BackColor = Color.FromArgb(255, 253, 251);
            panelAnswerContainer.Controls.Add(rtbAnswer);
            panelAnswerContainer.Controls.Add(flpImageThumbs);
            panelAnswerContainer.Controls.Add(picImagePreview);
            panelAnswerContainer.Controls.Add(flpAttachments);
            panelAnswerContainer.Controls.Add(lblLastUpdated);
            panelAnswerContainer.Dock = DockStyle.Fill;
            panelAnswerContainer.Location = new Point(0, 0);
            panelAnswerContainer.Name = "panelAnswerContainer";
            panelAnswerContainer.RightToLeft = RightToLeft.Yes;
            panelAnswerContainer.Size = new Size(598, 429);
            panelAnswerContainer.TabIndex = 0;
            // 
            // flpImageThumbs
            // 
            flpImageThumbs.AutoScroll = true;
            flpImageThumbs.Dock = DockStyle.Top;
            flpImageThumbs.FlowDirection = FlowDirection.RightToLeft;
            flpImageThumbs.Font = new Font("B Nazanin", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            flpImageThumbs.Location = new Point(0, 284);
            flpImageThumbs.Name = "flpImageThumbs";
            flpImageThumbs.Padding = new Padding(8, 5, 8, 5);
            flpImageThumbs.Size = new Size(598, 85);
            flpImageThumbs.TabIndex = 4;
            flpImageThumbs.WrapContents = false;
            // 
            // picImagePreview
            // 
            picImagePreview.BackColor = Color.White;
            picImagePreview.BorderStyle = BorderStyle.FixedSingle;
            picImagePreview.Dock = DockStyle.Top;
            picImagePreview.Location = new Point(0, 63);
            picImagePreview.Name = "picImagePreview";
            picImagePreview.Size = new Size(598, 221);
            picImagePreview.SizeMode = PictureBoxSizeMode.Zoom;
            picImagePreview.TabIndex = 3;
            picImagePreview.TabStop = false;
            // 
            // flpAttachments
            // 
            flpAttachments.AutoScroll = true;
            flpAttachments.Dock = DockStyle.Top;
            flpAttachments.FlowDirection = FlowDirection.RightToLeft;
            flpAttachments.Location = new Point(0, 28);
            flpAttachments.Name = "flpAttachments";
            flpAttachments.Padding = new Padding(8, 3, 8, 3);
            flpAttachments.Size = new Size(598, 35);
            flpAttachments.TabIndex = 2;
            flpAttachments.WrapContents = false;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(232, 238, 242);
            panelTop.Controls.Add(panelButtonsArea);
            panelTop.Controls.Add(flowLayoutSearch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(11, 12, 11, 12);
            panelTop.Size = new Size(901, 120);
            panelTop.TabIndex = 0;
            // 
            // panelButtonsArea
            // 
            panelButtonsArea.Controls.Add(flowLayoutUserButtons);
            panelButtonsArea.Controls.Add(panelButtons);
            panelButtonsArea.Dock = DockStyle.Right;
            panelButtonsArea.Location = new Point(330, 12);
            panelButtonsArea.Name = "panelButtonsArea";
            panelButtonsArea.Size = new Size(560, 96);
            panelButtonsArea.TabIndex = 1;
            // 
            // flowLayoutUserButtons
            // 
            flowLayoutUserButtons.Controls.Add(btnLogout);
            flowLayoutUserButtons.Controls.Add(btnStructure);
            flowLayoutUserButtons.Controls.Add(btnPrint);
            flowLayoutUserButtons.Controls.Add(btnZoomOut);
            flowLayoutUserButtons.Controls.Add(btnZoomIn);
            flowLayoutUserButtons.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutUserButtons.Location = new Point(0, 0);
            flowLayoutUserButtons.Name = "flowLayoutUserButtons";
            flowLayoutUserButtons.Padding = new Padding(0, 3, 0, 3);
            flowLayoutUserButtons.Size = new Size(559, 44);
            flowLayoutUserButtons.TabIndex = 0;
            flowLayoutUserButtons.WrapContents = false;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Tahoma", 10.2F);
            btnLogout.Location = new Point(3, 6);
            btnLogout.MinimumSize = new Size(90, 36);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(91, 36);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "خروج";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnStructure
            // 
            btnStructure.Font = new Font("Tahoma", 10.2F);
            btnStructure.Location = new Point(100, 6);
            btnStructure.MinimumSize = new Size(130, 36);
            btnStructure.Name = "btnStructure";
            btnStructure.Size = new Size(138, 36);
            btnStructure.TabIndex = 5;
            btnStructure.Text = "ساختار بیمارستان";
            btnStructure.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            btnPrint.Font = new Font("Tahoma", 10.2F);
            btnPrint.Location = new Point(244, 6);
            btnPrint.MinimumSize = new Size(130, 36);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(138, 36);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "چاپ این مطلب";
            btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnZoomOut
            // 
            btnZoomOut.BackColor = Color.FromArgb(209, 216, 222);
            btnZoomOut.FlatAppearance.BorderColor = Color.FromArgb(180, 188, 198);
            btnZoomOut.FlatStyle = FlatStyle.Flat;
            btnZoomOut.Font = new Font("Tahoma", 10.2F);
            btnZoomOut.Location = new Point(388, 6);
            btnZoomOut.MinimumSize = new Size(43, 36);
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.Size = new Size(62, 36);
            btnZoomOut.TabIndex = 2;
            btnZoomOut.Text = "−";
            btnZoomOut.UseVisualStyleBackColor = false;
            // 
            // btnZoomIn
            // 
            btnZoomIn.BackColor = Color.FromArgb(179, 217, 236);
            btnZoomIn.FlatAppearance.BorderColor = Color.FromArgb(91, 155, 213);
            btnZoomIn.FlatStyle = FlatStyle.Flat;
            btnZoomIn.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnZoomIn.ForeColor = Color.FromArgb(41, 128, 185);
            btnZoomIn.Location = new Point(456, 6);
            btnZoomIn.MinimumSize = new Size(43, 36);
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.Size = new Size(43, 36);
            btnZoomIn.TabIndex = 3;
            btnZoomIn.Text = "+";
            btnZoomIn.UseVisualStyleBackColor = false;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnManageStructure);
            panelButtons.Controls.Add(btnManageCategories);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Location = new Point(0, 51);
            panelButtons.Name = "panelButtons";
            panelButtons.RightToLeft = RightToLeft.Yes;
            panelButtons.Size = new Size(560, 45);
            panelButtons.TabIndex = 1;
            // 
            // btnManageStructure
            // 
            btnManageStructure.Font = new Font("Tahoma", 10.2F);
            btnManageStructure.Location = new Point(437, 4);
            btnManageStructure.MinimumSize = new Size(120, 36);
            btnManageStructure.Name = "btnManageStructure";
            btnManageStructure.Size = new Size(122, 36);
            btnManageStructure.TabIndex = 6;
            btnManageStructure.Text = "مدیریت ساختار";
            btnManageStructure.UseVisualStyleBackColor = true;
            // 
            // btnManageCategories
            // 
            btnManageCategories.Font = new Font("Tahoma", 10.2F);
            btnManageCategories.Location = new Point(328, 4);
            btnManageCategories.MinimumSize = new Size(107, 36);
            btnManageCategories.Name = "btnManageCategories";
            btnManageCategories.Size = new Size(114, 36);
            btnManageCategories.TabIndex = 3;
            btnManageCategories.Text = "مدیریت دسته‌ها";
            btnManageCategories.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Tahoma", 10.2F);
            btnDelete.Location = new Point(5, 4);
            btnDelete.MinimumSize = new Size(101, 36);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("Tahoma", 10.2F);
            btnEdit.Location = new Point(112, 4);
            btnEdit.MinimumSize = new Size(101, 36);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(106, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "ویرایش";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Tahoma", 10.2F);
            btnAdd.Location = new Point(219, 4);
            btnAdd.MinimumSize = new Size(101, 36);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "افزودن سوال";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // flowLayoutSearch
            // 
            flowLayoutSearch.Controls.Add(lblSearch);
            flowLayoutSearch.Controls.Add(txtSearch);
            flowLayoutSearch.Controls.Add(lblCategory);
            flowLayoutSearch.Controls.Add(cmbCategories);
            flowLayoutSearch.Dock = DockStyle.Fill;
            flowLayoutSearch.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutSearch.Location = new Point(11, 12);
            flowLayoutSearch.Name = "flowLayoutSearch";
            flowLayoutSearch.Padding = new Padding(0, 5, 0, 5);
            flowLayoutSearch.Size = new Size(879, 96);
            flowLayoutSearch.TabIndex = 0;
            flowLayoutSearch.WrapContents = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 243, 240);
            ClientSize = new Size(901, 549);
            Controls.Add(splitContainer1);
            Controls.Add(panelTop);
            Font = new Font("B Nazanin", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 178);
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            Text = "راهنمای پرستاران";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panelListContainer.ResumeLayout(false);
            panelAnswerContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picImagePreview).EndInit();
            panelTop.ResumeLayout(false);
            panelButtonsArea.ResumeLayout(false);
            flowLayoutUserButtons.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            flowLayoutSearch.ResumeLayout(false);
            flowLayoutSearch.PerformLayout();
            ResumeLayout(false);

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
