namespace AdminApp.Forms.Internal.GV
{
    partial class scoreForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelMain = new System.Windows.Forms.Panel();
            this.picSearch = new Guna.UI2.WinForms.Guna2PictureBox();
            this.textSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.dgvfacultyStudent = new Guna.UI2.WinForms.Guna2DataGridView();
            this.tbCourseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbClassID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbClassID = new System.Windows.Forms.Label();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pracScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.progScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.finalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.picSearch);
            this.panelMain.Controls.Add(this.textSearch);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Controls.Add(this.dgvfacultyStudent);
            this.panelMain.Controls.Add(this.tbCourseID);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.tbClassID);
            this.panelMain.Controls.Add(this.lbClassID);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1012, 751);
            this.panelMain.TabIndex = 0;
            // 
            // picSearch
            // 
            this.picSearch.BackColor = System.Drawing.Color.White;
            this.picSearch.Image = global::AdminApp.Properties.Resources.search_icon;
            this.picSearch.ImageRotate = 0F;
            this.picSearch.Location = new System.Drawing.Point(949, 106);
            this.picSearch.Margin = new System.Windows.Forms.Padding(2);
            this.picSearch.Name = "picSearch";
            this.picSearch.Size = new System.Drawing.Size(39, 36);
            this.picSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearch.TabIndex = 56;
            this.picSearch.TabStop = false;
            // 
            // textSearch
            // 
            this.textSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textSearch.DefaultText = "";
            this.textSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textSearch.Location = new System.Drawing.Point(698, 105);
            this.textSearch.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.textSearch.Name = "textSearch";
            this.textSearch.PlaceholderText = "Search here";
            this.textSearch.SelectedText = "";
            this.textSearch.Size = new System.Drawing.Size(290, 39);
            this.textSearch.TabIndex = 55;
            this.textSearch.TextChanged += new System.EventHandler(this.textSearch_TextChanged);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Controls.Add(this.butExit);
            this.panelHeader.Controls.Add(this.logo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1010, 64);
            this.panelHeader.TabIndex = 44;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(69, 19);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(148, 34);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "SCOREBOARD";
            // 
            // butExit
            // 
            this.butExit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.butExit.AutoRoundedCorners = true;
            this.butExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butExit.FillColor = System.Drawing.Color.Transparent;
            this.butExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.butExit.ForeColor = System.Drawing.Color.White;
            this.butExit.Image = global::AdminApp.Properties.Resources.ButExit;
            this.butExit.ImageSize = new System.Drawing.Size(50, 50);
            this.butExit.Location = new System.Drawing.Point(949, -6);
            this.butExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(58, 59);
            this.butExit.TabIndex = 17;
            this.butExit.Click += new System.EventHandler(this.butExit_Click_1);
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.icon_Scoreboard;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(0, 0);
            this.logo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(81, 60);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
            // 
            // dgvfacultyStudent
            // 
            this.dgvfacultyStudent.AllowUserToAddRows = false;
            this.dgvfacultyStudent.AllowUserToDeleteRows = false;
            this.dgvfacultyStudent.AllowUserToResizeColumns = false;
            this.dgvfacultyStudent.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvfacultyStudent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvfacultyStudent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvfacultyStudent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvfacultyStudent.ColumnHeadersHeight = 50;
            this.dgvfacultyStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvfacultyStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.studentID,
            this.pracScore,
            this.progScore,
            this.finalScore,
            this.totalScore});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvfacultyStudent.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvfacultyStudent.GridColor = System.Drawing.Color.Black;
            this.dgvfacultyStudent.Location = new System.Drawing.Point(19, 165);
            this.dgvfacultyStudent.Margin = new System.Windows.Forms.Padding(2);
            this.dgvfacultyStudent.Name = "dgvfacultyStudent";
            this.dgvfacultyStudent.ReadOnly = true;
            this.dgvfacultyStudent.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvfacultyStudent.RowHeadersVisible = false;
            this.dgvfacultyStudent.RowHeadersWidth = 51;
            this.dgvfacultyStudent.RowTemplate.Height = 24;
            this.dgvfacultyStudent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvfacultyStudent.Size = new System.Drawing.Size(970, 545);
            this.dgvfacultyStudent.TabIndex = 45;
            this.dgvfacultyStudent.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvfacultyStudent.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvfacultyStudent.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvfacultyStudent.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvfacultyStudent.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvfacultyStudent.ThemeStyle.HeaderStyle.Height = 50;
            this.dgvfacultyStudent.ThemeStyle.ReadOnly = true;
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.Height = 24;
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvfacultyStudent.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // tbCourseID
            // 
            this.tbCourseID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbCourseID.DefaultText = "";
            this.tbCourseID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbCourseID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbCourseID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCourseID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCourseID.Enabled = false;
            this.tbCourseID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCourseID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCourseID.ForeColor = System.Drawing.Color.Black;
            this.tbCourseID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCourseID.Location = new System.Drawing.Point(414, 105);
            this.tbCourseID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbCourseID.Name = "tbCourseID";
            this.tbCourseID.PlaceholderText = "";
            this.tbCourseID.SelectedText = "";
            this.tbCourseID.Size = new System.Drawing.Size(236, 39);
            this.tbCourseID.TabIndex = 46;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(284, 109);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 34);
            this.label1.TabIndex = 42;
            this.label1.Text = "Course ID";
            // 
            // tbClassID
            // 
            this.tbClassID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbClassID.DefaultText = "";
            this.tbClassID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbClassID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbClassID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassID.Enabled = false;
            this.tbClassID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbClassID.ForeColor = System.Drawing.Color.Black;
            this.tbClassID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassID.Location = new System.Drawing.Point(109, 104);
            this.tbClassID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbClassID.Name = "tbClassID";
            this.tbClassID.PlaceholderText = "";
            this.tbClassID.SelectedText = "";
            this.tbClassID.Size = new System.Drawing.Size(126, 39);
            this.tbClassID.TabIndex = 47;
            // 
            // lbClassID
            // 
            this.lbClassID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbClassID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbClassID.Location = new System.Drawing.Point(14, 109);
            this.lbClassID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbClassID.Name = "lbClassID";
            this.lbClassID.Size = new System.Drawing.Size(88, 34);
            this.lbClassID.TabIndex = 43;
            this.lbClassID.Text = "Class ID";
            // 
            // No
            // 
            this.No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.No.FillWeight = 40F;
            this.No.HeaderText = "No";
            this.No.MinimumWidth = 40;
            this.No.Name = "No";
            this.No.ReadOnly = true;
            this.No.Width = 40;
            // 
            // studentID
            // 
            this.studentID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.studentID.HeaderText = "Student ID";
            this.studentID.MinimumWidth = 100;
            this.studentID.Name = "studentID";
            this.studentID.ReadOnly = true;
            this.studentID.Width = 125;
            // 
            // pracScore
            // 
            this.pracScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.pracScore.FillWeight = 110F;
            this.pracScore.HeaderText = "Prac. Score";
            this.pracScore.MinimumWidth = 110;
            this.pracScore.Name = "pracScore";
            this.pracScore.ReadOnly = true;
            // 
            // progScore
            // 
            this.progScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.progScore.FillWeight = 110F;
            this.progScore.HeaderText = "Prog. Score";
            this.progScore.MinimumWidth = 110;
            this.progScore.Name = "progScore";
            this.progScore.ReadOnly = true;
            // 
            // finalScore
            // 
            this.finalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.finalScore.FillWeight = 110F;
            this.finalScore.HeaderText = "Final Score";
            this.finalScore.MinimumWidth = 110;
            this.finalScore.Name = "finalScore";
            this.finalScore.ReadOnly = true;
            // 
            // totalScore
            // 
            this.totalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.totalScore.FillWeight = 110F;
            this.totalScore.HeaderText = "Total Score";
            this.totalScore.MinimumWidth = 110;
            this.totalScore.Name = "totalScore";
            this.totalScore.ReadOnly = true;
            // 
            // scoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1012, 751);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "scoreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "scoreForm";
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2Button butExit;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2DataGridView dgvfacultyStudent;
        private Guna.UI2.WinForms.Guna2TextBox tbCourseID;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox tbClassID;
        private System.Windows.Forms.Label lbClassID;
        private Guna.UI2.WinForms.Guna2PictureBox picSearch;
        private Guna.UI2.WinForms.Guna2TextBox textSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn pracScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn progScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn finalScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalScore;
    }
}