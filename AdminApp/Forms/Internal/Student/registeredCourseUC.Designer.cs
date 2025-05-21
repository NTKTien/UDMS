namespace AdminApp.Forms.Internal
{
    partial class registeredCourseUC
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
            this.dgvRegisteredCourses = new Guna.UI2.WinForms.Guna2DataGridView();
            this.labelHeader = new System.Windows.Forms.Label();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subOpenID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CourseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pracScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.progScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.finalScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.butRegister = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegisteredCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRegisteredCourses
            // 
            this.dgvRegisteredCourses.AllowUserToAddRows = false;
            this.dgvRegisteredCourses.AllowUserToDeleteRows = false;
            this.dgvRegisteredCourses.AllowUserToResizeColumns = false;
            this.dgvRegisteredCourses.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvRegisteredCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRegisteredCourses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvRegisteredCourses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRegisteredCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRegisteredCourses.ColumnHeadersHeight = 50;
            this.dgvRegisteredCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRegisteredCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.subOpenID,
            this.courseID,
            this.CourseName,
            this.pracScore,
            this.progScore,
            this.finalScore,
            this.Semester,
            this.Year,
            this.butRegister});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRegisteredCourses.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRegisteredCourses.GridColor = System.Drawing.Color.Black;
            this.dgvRegisteredCourses.Location = new System.Drawing.Point(12, 63);
            this.dgvRegisteredCourses.Margin = new System.Windows.Forms.Padding(2);
            this.dgvRegisteredCourses.Name = "dgvRegisteredCourses";
            this.dgvRegisteredCourses.ReadOnly = true;
            this.dgvRegisteredCourses.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvRegisteredCourses.RowHeadersVisible = false;
            this.dgvRegisteredCourses.RowHeadersWidth = 51;
            this.dgvRegisteredCourses.RowTemplate.Height = 24;
            this.dgvRegisteredCourses.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvRegisteredCourses.Size = new System.Drawing.Size(798, 436);
            this.dgvRegisteredCourses.TabIndex = 29;
            this.dgvRegisteredCourses.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegisteredCourses.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvRegisteredCourses.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvRegisteredCourses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvRegisteredCourses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvRegisteredCourses.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegisteredCourses.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRegisteredCourses.ThemeStyle.HeaderStyle.Height = 50;
            this.dgvRegisteredCourses.ThemeStyle.ReadOnly = true;
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.Height = 24;
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRegisteredCourses.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(268, 17);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(294, 26);
            this.labelHeader.TabIndex = 28;
            this.labelHeader.Text = "LIST OF REGISTERED COURSES";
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
            // subOpenID
            // 
            this.subOpenID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.subOpenID.FillWeight = 70F;
            this.subOpenID.HeaderText = "subOpen ID";
            this.subOpenID.MinimumWidth = 70;
            this.subOpenID.Name = "subOpenID";
            this.subOpenID.ReadOnly = true;
            this.subOpenID.Visible = false;
            this.subOpenID.Width = 70;
            // 
            // courseID
            // 
            this.courseID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.courseID.HeaderText = "Course ID";
            this.courseID.MinimumWidth = 100;
            this.courseID.Name = "courseID";
            this.courseID.ReadOnly = true;
            // 
            // CourseName
            // 
            this.CourseName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CourseName.FillWeight = 230F;
            this.CourseName.HeaderText = "Course Name";
            this.CourseName.MinimumWidth = 230;
            this.CourseName.Name = "CourseName";
            this.CourseName.ReadOnly = true;
            // 
            // pracScore
            // 
            this.pracScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.pracScore.FillWeight = 70F;
            this.pracScore.HeaderText = "Prac. Score";
            this.pracScore.MinimumWidth = 70;
            this.pracScore.Name = "pracScore";
            this.pracScore.ReadOnly = true;
            this.pracScore.Width = 70;
            // 
            // progScore
            // 
            this.progScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.progScore.FillWeight = 70F;
            this.progScore.HeaderText = "Prog. Score";
            this.progScore.MinimumWidth = 70;
            this.progScore.Name = "progScore";
            this.progScore.ReadOnly = true;
            this.progScore.Width = 70;
            // 
            // finalScore
            // 
            this.finalScore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.finalScore.FillWeight = 70F;
            this.finalScore.HeaderText = "Final Score";
            this.finalScore.MinimumWidth = 70;
            this.finalScore.Name = "finalScore";
            this.finalScore.ReadOnly = true;
            this.finalScore.Width = 70;
            // 
            // Semester
            // 
            this.Semester.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Semester.FillWeight = 70F;
            this.Semester.HeaderText = "Semester";
            this.Semester.MinimumWidth = 70;
            this.Semester.Name = "Semester";
            this.Semester.ReadOnly = true;
            this.Semester.Width = 70;
            // 
            // Year
            // 
            this.Year.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Year.FillWeight = 70F;
            this.Year.HeaderText = "Year";
            this.Year.MinimumWidth = 70;
            this.Year.Name = "Year";
            this.Year.ReadOnly = true;
            this.Year.Width = 70;
            // 
            // butRegister
            // 
            this.butRegister.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.butRegister.FillWeight = 50F;
            this.butRegister.HeaderText = "";
            this.butRegister.MinimumWidth = 50;
            this.butRegister.Name = "butRegister";
            this.butRegister.ReadOnly = true;
            this.butRegister.Width = 50;
            // 
            // registeredCourseUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.dgvRegisteredCourses);
            this.Controls.Add(this.labelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "registeredCourseUC";
            this.Size = new System.Drawing.Size(823, 516);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegisteredCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvRegisteredCourses;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn subOpenID;
        private System.Windows.Forms.DataGridViewTextBoxColumn courseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseName;
        private System.Windows.Forms.DataGridViewTextBoxColumn pracScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn progScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn finalScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn Semester;
        private System.Windows.Forms.DataGridViewTextBoxColumn Year;
        private System.Windows.Forms.DataGridViewButtonColumn butRegister;
    }
}
