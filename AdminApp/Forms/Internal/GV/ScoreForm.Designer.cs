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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.dgvfacultyStudent = new Guna.UI2.WinForms.Guna2DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pracScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.progScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.finalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.avgScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbClassName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbClassID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbClassID = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.textSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.guna2PictureBox1);
            this.panelMain.Controls.Add(this.textSearch);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Controls.Add(this.dgvfacultyStudent);
            this.panelMain.Controls.Add(this.tbClassName);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.tbClassID);
            this.panelMain.Controls.Add(this.lbClassID);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(810, 601);
            this.panelMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Controls.Add(this.butExit);
            this.panelHeader.Controls.Add(this.logo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(808, 51);
            this.panelHeader.TabIndex = 44;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(55, 15);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(118, 27);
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
            this.butExit.Location = new System.Drawing.Point(759, -5);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(46, 47);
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
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(65, 48);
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
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvfacultyStudent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvfacultyStudent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvfacultyStudent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvfacultyStudent.ColumnHeadersHeight = 50;
            this.dgvfacultyStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvfacultyStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.studentID,
            this.fullName,
            this.pracScore,
            this.progScore,
            this.finalScore,
            this.avgScore});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvfacultyStudent.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvfacultyStudent.GridColor = System.Drawing.Color.Black;
            this.dgvfacultyStudent.Location = new System.Drawing.Point(15, 132);
            this.dgvfacultyStudent.Margin = new System.Windows.Forms.Padding(2);
            this.dgvfacultyStudent.Name = "dgvfacultyStudent";
            this.dgvfacultyStudent.ReadOnly = true;
            this.dgvfacultyStudent.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvfacultyStudent.RowHeadersVisible = false;
            this.dgvfacultyStudent.RowHeadersWidth = 51;
            this.dgvfacultyStudent.RowTemplate.Height = 24;
            this.dgvfacultyStudent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvfacultyStudent.Size = new System.Drawing.Size(776, 436);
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
            this.studentID.HeaderText = "Studen ID";
            this.studentID.MinimumWidth = 100;
            this.studentID.Name = "studentID";
            this.studentID.ReadOnly = true;
            this.studentID.Width = 125;
            // 
            // fullName
            // 
            this.fullName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.fullName.FillWeight = 170F;
            this.fullName.HeaderText = "FullName";
            this.fullName.MinimumWidth = 170;
            this.fullName.Name = "fullName";
            this.fullName.ReadOnly = true;
            // 
            // pracScore
            // 
            this.pracScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.pracScore.FillWeight = 110F;
            this.pracScore.HeaderText = "Prac. Score";
            this.pracScore.MinimumWidth = 110;
            this.pracScore.Name = "pracScore";
            this.pracScore.ReadOnly = true;
            this.pracScore.Width = 110;
            // 
            // progScore
            // 
            this.progScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.progScore.FillWeight = 110F;
            this.progScore.HeaderText = "Prog. Score";
            this.progScore.MinimumWidth = 110;
            this.progScore.Name = "progScore";
            this.progScore.ReadOnly = true;
            this.progScore.Width = 110;
            // 
            // finalScore
            // 
            this.finalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.finalScore.FillWeight = 110F;
            this.finalScore.HeaderText = "Final Score";
            this.finalScore.MinimumWidth = 110;
            this.finalScore.Name = "finalScore";
            this.finalScore.ReadOnly = true;
            this.finalScore.Width = 110;
            // 
            // avgScore
            // 
            this.avgScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.avgScore.FillWeight = 110F;
            this.avgScore.HeaderText = "Avg. Score";
            this.avgScore.MinimumWidth = 110;
            this.avgScore.Name = "avgScore";
            this.avgScore.ReadOnly = true;
            this.avgScore.Width = 110;
            // 
            // tbClassName
            // 
            this.tbClassName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbClassName.DefaultText = "";
            this.tbClassName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbClassName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbClassName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassName.Enabled = false;
            this.tbClassName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbClassName.ForeColor = System.Drawing.Color.Black;
            this.tbClassName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassName.Location = new System.Drawing.Point(331, 84);
            this.tbClassName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbClassName.Name = "tbClassName";
            this.tbClassName.PlaceholderText = "";
            this.tbClassName.SelectedText = "";
            this.tbClassName.Size = new System.Drawing.Size(189, 31);
            this.tbClassName.TabIndex = 46;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(227, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 27);
            this.label1.TabIndex = 42;
            this.label1.Text = "Class Name";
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
            this.tbClassID.Location = new System.Drawing.Point(87, 83);
            this.tbClassID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbClassID.Name = "tbClassID";
            this.tbClassID.PlaceholderText = "";
            this.tbClassID.SelectedText = "";
            this.tbClassID.Size = new System.Drawing.Size(101, 31);
            this.tbClassID.TabIndex = 47;
            // 
            // lbClassID
            // 
            this.lbClassID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbClassID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbClassID.Location = new System.Drawing.Point(11, 87);
            this.lbClassID.Name = "lbClassID";
            this.lbClassID.Size = new System.Drawing.Size(70, 27);
            this.lbClassID.TabIndex = 43;
            this.lbClassID.Text = "Class ID";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::AdminApp.Properties.Resources.search_icon;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(759, 85);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(31, 29);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 56;
            this.guna2PictureBox1.TabStop = false;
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
            this.textSearch.Location = new System.Drawing.Point(558, 84);
            this.textSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textSearch.Name = "textSearch";
            this.textSearch.PlaceholderText = "Search here";
            this.textSearch.SelectedText = "";
            this.textSearch.Size = new System.Drawing.Size(232, 31);
            this.textSearch.TabIndex = 55;
            // 
            // scoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(810, 601);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "scoreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "scoreForm";
            this.panelMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2Button butExit;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2DataGridView dgvfacultyStudent;
        private Guna.UI2.WinForms.Guna2TextBox tbClassName;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox tbClassID;
        private System.Windows.Forms.Label lbClassID;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn pracScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn progScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn finalScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn avgScore;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox textSearch;
    }
}