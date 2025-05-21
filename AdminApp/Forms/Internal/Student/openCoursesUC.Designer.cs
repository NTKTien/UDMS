namespace AdminApp.Forms.Internal
{
    partial class openCoursesUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.labelHeader = new System.Windows.Forms.Label();
            this.dgvOpenCourse = new Guna.UI2.WinForms.Guna2DataGridView();
            this.butAddUser = new Guna.UI2.WinForms.Guna2Button();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subOpenID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CourseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.credits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theoryHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.practiceHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenCourse)).BeginInit();
            this.SuspendLayout();
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(305, 11);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(232, 26);
            this.labelHeader.TabIndex = 26;
            this.labelHeader.Text = "LIST OF OPEN COURSES";
            // 
            // dgvOpenCourse
            // 
            this.dgvOpenCourse.AllowUserToAddRows = false;
            this.dgvOpenCourse.AllowUserToDeleteRows = false;
            this.dgvOpenCourse.AllowUserToResizeColumns = false;
            this.dgvOpenCourse.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvOpenCourse.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOpenCourse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvOpenCourse.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpenCourse.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvOpenCourse.ColumnHeadersHeight = 50;
            this.dgvOpenCourse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvOpenCourse.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.subOpenID,
            this.courseID,
            this.CourseName,
            this.credits,
            this.theoryHours,
            this.practiceHours,
            this.Semester,
            this.Year});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOpenCourse.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvOpenCourse.GridColor = System.Drawing.Color.Black;
            this.dgvOpenCourse.Location = new System.Drawing.Point(12, 47);
            this.dgvOpenCourse.Margin = new System.Windows.Forms.Padding(2);
            this.dgvOpenCourse.Name = "dgvOpenCourse";
            this.dgvOpenCourse.ReadOnly = true;
            this.dgvOpenCourse.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvOpenCourse.RowHeadersVisible = false;
            this.dgvOpenCourse.RowHeadersWidth = 51;
            this.dgvOpenCourse.RowTemplate.Height = 24;
            this.dgvOpenCourse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvOpenCourse.Size = new System.Drawing.Size(798, 416);
            this.dgvOpenCourse.TabIndex = 27;
            this.dgvOpenCourse.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvOpenCourse.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvOpenCourse.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvOpenCourse.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvOpenCourse.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvOpenCourse.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvOpenCourse.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvOpenCourse.ThemeStyle.HeaderStyle.Height = 50;
            this.dgvOpenCourse.ThemeStyle.ReadOnly = true;
            this.dgvOpenCourse.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvOpenCourse.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOpenCourse.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOpenCourse.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvOpenCourse.ThemeStyle.RowsStyle.Height = 24;
            this.dgvOpenCourse.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvOpenCourse.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // butAddUser
            // 
            this.butAddUser.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butAddUser.BorderRadius = 7;
            this.butAddUser.BorderThickness = 3;
            this.butAddUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butAddUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butAddUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butAddUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butAddUser.FillColor = System.Drawing.Color.LimeGreen;
            this.butAddUser.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAddUser.ForeColor = System.Drawing.Color.Black;
            this.butAddUser.Location = new System.Drawing.Point(714, 471);
            this.butAddUser.Margin = new System.Windows.Forms.Padding(2);
            this.butAddUser.Name = "butAddUser";
            this.butAddUser.Size = new System.Drawing.Size(96, 32);
            this.butAddUser.TabIndex = 28;
            this.butAddUser.Text = "Register";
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
            // credits
            // 
            this.credits.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.credits.FillWeight = 70F;
            this.credits.HeaderText = "Credits";
            this.credits.MinimumWidth = 70;
            this.credits.Name = "credits";
            this.credits.ReadOnly = true;
            this.credits.Width = 70;
            // 
            // theoryHours
            // 
            this.theoryHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.theoryHours.HeaderText = "Theory Hours";
            this.theoryHours.MinimumWidth = 100;
            this.theoryHours.Name = "theoryHours";
            this.theoryHours.ReadOnly = true;
            // 
            // practiceHours
            // 
            this.practiceHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.practiceHours.HeaderText = "Practice Hours";
            this.practiceHours.MinimumWidth = 100;
            this.practiceHours.Name = "practiceHours";
            this.practiceHours.ReadOnly = true;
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
            // openCoursesUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.butAddUser);
            this.Controls.Add(this.dgvOpenCourse);
            this.Controls.Add(this.labelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "openCoursesUC";
            this.Size = new System.Drawing.Size(823, 516);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenCourse)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOpenCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private System.Windows.Forms.DataGridViewTextBoxColumn subOpenID;
        private System.Windows.Forms.DataGridViewTextBoxColumn courseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseName;
        private System.Windows.Forms.DataGridViewTextBoxColumn credits;
        private System.Windows.Forms.DataGridViewTextBoxColumn theoryHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn practiceHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn Semester;
        private System.Windows.Forms.DataGridViewTextBoxColumn Year;
        private Guna.UI2.WinForms.Guna2Button butAddUser;
    }
}
