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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.textSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgvOpenCourse = new Guna.UI2.WinForms.Guna2DataGridView();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subOpenID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CourseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.credits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theoryHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.practiceHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelHeader = new System.Windows.Forms.Label();
            this.butAddUser = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenCourse)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::AdminApp.Properties.Resources.search_icon;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(834, 61);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(31, 29);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 55;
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
            this.textSearch.Location = new System.Drawing.Point(634, 59);
            this.textSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textSearch.Name = "textSearch";
            this.textSearch.PlaceholderText = "Search here";
            this.textSearch.SelectedText = "";
            this.textSearch.Size = new System.Drawing.Size(232, 31);
            this.textSearch.TabIndex = 54;
            // 
            // dgvOpenCourse
            // 
            this.dgvOpenCourse.AllowUserToAddRows = false;
            this.dgvOpenCourse.AllowUserToDeleteRows = false;
            this.dgvOpenCourse.AllowUserToResizeColumns = false;
            this.dgvOpenCourse.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvOpenCourse.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOpenCourse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvOpenCourse.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpenCourse.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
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
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOpenCourse.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOpenCourse.GridColor = System.Drawing.Color.Black;
            this.dgvOpenCourse.Location = new System.Drawing.Point(23, 98);
            this.dgvOpenCourse.Margin = new System.Windows.Forms.Padding(2);
            this.dgvOpenCourse.Name = "dgvOpenCourse";
            this.dgvOpenCourse.ReadOnly = true;
            this.dgvOpenCourse.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvOpenCourse.RowHeadersVisible = false;
            this.dgvOpenCourse.RowHeadersWidth = 51;
            this.dgvOpenCourse.RowTemplate.Height = 24;
            this.dgvOpenCourse.Size = new System.Drawing.Size(843, 384);
            this.dgvOpenCourse.TabIndex = 52;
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
            // No
            // 
            this.No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.No.FillWeight = 70F;
            this.No.HeaderText = "No";
            this.No.MinimumWidth = 70;
            this.No.Name = "No";
            this.No.ReadOnly = true;
            this.No.Width = 70;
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
            this.courseID.FillWeight = 120F;
            this.courseID.HeaderText = "Course ID";
            this.courseID.MinimumWidth = 120;
            this.courseID.Name = "courseID";
            this.courseID.ReadOnly = true;
            this.courseID.Width = 120;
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
            this.credits.HeaderText = "Credits";
            this.credits.MinimumWidth = 100;
            this.credits.Name = "credits";
            this.credits.ReadOnly = true;
            // 
            // theoryHours
            // 
            this.theoryHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.theoryHours.FillWeight = 130F;
            this.theoryHours.HeaderText = "Theory Hours";
            this.theoryHours.MinimumWidth = 130;
            this.theoryHours.Name = "theoryHours";
            this.theoryHours.ReadOnly = true;
            this.theoryHours.Width = 130;
            // 
            // practiceHours
            // 
            this.practiceHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.practiceHours.FillWeight = 130F;
            this.practiceHours.HeaderText = "Practice Hours";
            this.practiceHours.MinimumWidth = 130;
            this.practiceHours.Name = "practiceHours";
            this.practiceHours.ReadOnly = true;
            this.practiceHours.Width = 130;
            // 
            // Semester
            // 
            this.Semester.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Semester.FillWeight = 90F;
            this.Semester.HeaderText = "Semester";
            this.Semester.MinimumWidth = 90;
            this.Semester.Name = "Semester";
            this.Semester.ReadOnly = true;
            this.Semester.Width = 90;
            // 
            // Year
            // 
            this.Year.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Year.FillWeight = 90F;
            this.Year.HeaderText = "Year";
            this.Year.MinimumWidth = 90;
            this.Year.Name = "Year";
            this.Year.ReadOnly = true;
            this.Year.Width = 90;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(327, 11);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(257, 37);
            this.labelHeader.TabIndex = 51;
            this.labelHeader.Text = "LIST OF OPEN COURSES";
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
            this.butAddUser.Location = new System.Drawing.Point(769, 496);
            this.butAddUser.Margin = new System.Windows.Forms.Padding(2);
            this.butAddUser.Name = "butAddUser";
            this.butAddUser.Size = new System.Drawing.Size(96, 32);
            this.butAddUser.TabIndex = 53;
            this.butAddUser.Text = "Register";
            this.butAddUser.Click += new System.EventHandler(this.butAddUser_Click);
            // 
            // openCoursesUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.textSearch);
            this.Controls.Add(this.dgvOpenCourse);
            this.Controls.Add(this.labelHeader);
            this.Controls.Add(this.butAddUser);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "openCoursesUC";
            this.Size = new System.Drawing.Size(895, 544);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenCourse)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox textSearch;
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
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2Button butAddUser;
    }
}
