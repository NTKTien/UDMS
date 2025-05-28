namespace AdminApp.Forms.Internal.NVPKT
{
    partial class scoreManagementUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.butUpdateScore = new Guna.UI2.WinForms.Guna2Button();
            this.dgvfacultyStudent = new Guna.UI2.WinForms.Guna2DataGridView();
            this.butSearch = new Guna.UI2.WinForms.Guna2Button();
            this.tbClassID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbStudentID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbClassID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbStudentID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.classID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pracScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.progScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.finalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // butUpdateScore
            // 
            this.butUpdateScore.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butUpdateScore.BorderRadius = 7;
            this.butUpdateScore.BorderThickness = 3;
            this.butUpdateScore.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butUpdateScore.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butUpdateScore.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butUpdateScore.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butUpdateScore.FillColor = System.Drawing.Color.LimeGreen;
            this.butUpdateScore.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butUpdateScore.ForeColor = System.Drawing.Color.Black;
            this.butUpdateScore.Location = new System.Drawing.Point(935, 616);
            this.butUpdateScore.Margin = new System.Windows.Forms.Padding(2);
            this.butUpdateScore.Name = "butUpdateScore";
            this.butUpdateScore.Size = new System.Drawing.Size(140, 40);
            this.butUpdateScore.TabIndex = 79;
            this.butUpdateScore.Text = "Update Score";
            this.butUpdateScore.Click += new System.EventHandler(this.butUpdateScore_Click);
            // 
            // dgvfacultyStudent
            // 
            this.dgvfacultyStudent.AllowUserToAddRows = false;
            this.dgvfacultyStudent.AllowUserToDeleteRows = false;
            this.dgvfacultyStudent.AllowUserToResizeColumns = false;
            this.dgvfacultyStudent.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvfacultyStudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvfacultyStudent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvfacultyStudent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvfacultyStudent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvfacultyStudent.ColumnHeadersHeight = 50;
            this.dgvfacultyStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvfacultyStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.classID,
            this.SID,
            this.pracScore,
            this.progScore,
            this.finalScore,
            this.totalScore});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvfacultyStudent.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvfacultyStudent.GridColor = System.Drawing.Color.Black;
            this.dgvfacultyStudent.Location = new System.Drawing.Point(55, 150);
            this.dgvfacultyStudent.Margin = new System.Windows.Forms.Padding(2);
            this.dgvfacultyStudent.Name = "dgvfacultyStudent";
            this.dgvfacultyStudent.ReadOnly = true;
            this.dgvfacultyStudent.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvfacultyStudent.RowHeadersVisible = false;
            this.dgvfacultyStudent.RowHeadersWidth = 51;
            this.dgvfacultyStudent.RowTemplate.Height = 24;
            this.dgvfacultyStudent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvfacultyStudent.Size = new System.Drawing.Size(1009, 400);
            this.dgvfacultyStudent.TabIndex = 78;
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
            // butSearch
            // 
            this.butSearch.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butSearch.BorderRadius = 7;
            this.butSearch.BorderThickness = 3;
            this.butSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butSearch.FillColor = System.Drawing.Color.LimeGreen;
            this.butSearch.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.butSearch.ForeColor = System.Drawing.Color.Black;
            this.butSearch.Image = global::AdminApp.Properties.Resources.search_icon;
            this.butSearch.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.butSearch.ImageSize = new System.Drawing.Size(30, 30);
            this.butSearch.Location = new System.Drawing.Point(878, 91);
            this.butSearch.Margin = new System.Windows.Forms.Padding(2);
            this.butSearch.Name = "butSearch";
            this.butSearch.Size = new System.Drawing.Size(129, 38);
            this.butSearch.TabIndex = 77;
            this.butSearch.Text = "Search";
            this.butSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.butSearch.Click += new System.EventHandler(this.butSearch_Click);
            // 
            // tbClassID
            // 
            this.tbClassID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbClassID.DefaultText = "";
            this.tbClassID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbClassID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbClassID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbClassID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbClassID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbClassID.Location = new System.Drawing.Point(650, 90);
            this.tbClassID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbClassID.Name = "tbClassID";
            this.tbClassID.PlaceholderText = "";
            this.tbClassID.SelectedText = "";
            this.tbClassID.Size = new System.Drawing.Size(200, 36);
            this.tbClassID.TabIndex = 75;
            this.tbClassID.TextChanged += new System.EventHandler(this.tbClassID_TextChanged);
            // 
            // tbStudentID
            // 
            this.tbStudentID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbStudentID.DefaultText = "";
            this.tbStudentID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbStudentID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbStudentID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbStudentID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbStudentID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbStudentID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbStudentID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbStudentID.Location = new System.Drawing.Point(300, 90);
            this.tbStudentID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbStudentID.Name = "tbStudentID";
            this.tbStudentID.PlaceholderText = "";
            this.tbStudentID.SelectedText = "";
            this.tbStudentID.Size = new System.Drawing.Size(200, 36);
            this.tbStudentID.TabIndex = 76;
            this.tbStudentID.TextChanged += new System.EventHandler(this.tbStudentID_TextChanged);
            // 
            // lbClassID
            // 
            this.lbClassID.AutoSize = false;
            this.lbClassID.BackColor = System.Drawing.Color.Transparent;
            this.lbClassID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbClassID.Location = new System.Drawing.Point(550, 90);
            this.lbClassID.Margin = new System.Windows.Forms.Padding(2);
            this.lbClassID.Name = "lbClassID";
            this.lbClassID.Size = new System.Drawing.Size(90, 30);
            this.lbClassID.TabIndex = 72;
            this.lbClassID.Text = "Class ID";
            // 
            // lbStudentID
            // 
            this.lbStudentID.AutoSize = false;
            this.lbStudentID.BackColor = System.Drawing.Color.Transparent;
            this.lbStudentID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStudentID.Location = new System.Drawing.Point(180, 90);
            this.lbStudentID.Margin = new System.Windows.Forms.Padding(2);
            this.lbStudentID.Name = "lbStudentID";
            this.lbStudentID.Size = new System.Drawing.Size(106, 30);
            this.lbStudentID.TabIndex = 73;
            this.lbStudentID.Text = "Student ID";
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.labelHeader.Location = new System.Drawing.Point(0, 5);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(1119, 64);
            this.labelHeader.TabIndex = 70;
            this.labelHeader.Text = "Score Management";
            this.labelHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // No
            // 
            this.No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.No.FillWeight = 50F;
            this.No.HeaderText = "No";
            this.No.MinimumWidth = 50;
            this.No.Name = "No";
            this.No.ReadOnly = true;
            this.No.Width = 60;
            // 
            // classID
            // 
            this.classID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.classID.HeaderText = "Class ID";
            this.classID.MinimumWidth = 80;
            this.classID.Name = "classID";
            this.classID.ReadOnly = true;
            // 
            // SID
            // 
            this.SID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SID.HeaderText = "Student ID";
            this.SID.MinimumWidth = 120;
            this.SID.Name = "SID";
            this.SID.ReadOnly = true;
            this.SID.Width = 150;
            // 
            // pracScore
            // 
            this.pracScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.pracScore.FillWeight = 80F;
            this.pracScore.HeaderText = "Prac. Score";
            this.pracScore.MinimumWidth = 80;
            this.pracScore.Name = "pracScore";
            this.pracScore.ReadOnly = true;
            // 
            // progScore
            // 
            this.progScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.progScore.FillWeight = 80F;
            this.progScore.HeaderText = "Prog. Score";
            this.progScore.MinimumWidth = 80;
            this.progScore.Name = "progScore";
            this.progScore.ReadOnly = true;
            // 
            // finalScore
            // 
            this.finalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.finalScore.FillWeight = 80F;
            this.finalScore.HeaderText = "Final Score";
            this.finalScore.MinimumWidth = 80;
            this.finalScore.Name = "finalScore";
            this.finalScore.ReadOnly = true;
            // 
            // totalScore
            // 
            this.totalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.totalScore.FillWeight = 80F;
            this.totalScore.HeaderText = "Total Score";
            this.totalScore.MinimumWidth = 80;
            this.totalScore.Name = "totalScore";
            this.totalScore.ReadOnly = true;
            // 
            // scoreManagementUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.butUpdateScore);
            this.Controls.Add(this.dgvfacultyStudent);
            this.Controls.Add(this.butSearch);
            this.Controls.Add(this.tbClassID);
            this.Controls.Add(this.tbStudentID);
            this.Controls.Add(this.lbClassID);
            this.Controls.Add(this.lbStudentID);
            this.Controls.Add(this.labelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.Name = "scoreManagementUC";
            this.Size = new System.Drawing.Size(1119, 680);
            ((System.ComponentModel.ISupportInitialize)(this.dgvfacultyStudent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button butUpdateScore;
        private Guna.UI2.WinForms.Guna2DataGridView dgvfacultyStudent;
        private Guna.UI2.WinForms.Guna2Button butSearch;
        private Guna.UI2.WinForms.Guna2TextBox tbClassID;
        private Guna.UI2.WinForms.Guna2TextBox tbStudentID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbClassID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbStudentID;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn classID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SID;
        private System.Windows.Forms.DataGridViewTextBoxColumn pracScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn progScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn finalScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalScore;
    }
}
