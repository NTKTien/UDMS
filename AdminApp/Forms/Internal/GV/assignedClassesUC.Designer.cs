namespace AdminApp.Forms.Internal.GV
{
    partial class assignedClassesUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(assignedClassesUC));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.textSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.butViewScore = new Guna.UI2.WinForms.Guna2Button();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.labelHeader = new System.Windows.Forms.Label();
            this.Year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.practiceHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.theoryHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.credits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClassName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.classesID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subOpenID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAssignedClasses = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignedClasses)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::AdminApp.Properties.Resources.search_icon;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(828, 59);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(31, 29);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 60;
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
            this.textSearch.Location = new System.Drawing.Point(628, 57);
            this.textSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textSearch.Name = "textSearch";
            this.textSearch.PlaceholderText = "Search here";
            this.textSearch.SelectedText = "";
            this.textSearch.Size = new System.Drawing.Size(232, 31);
            this.textSearch.TabIndex = 59;
            // 
            // butViewScore
            // 
            this.butViewScore.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butViewScore.BorderRadius = 7;
            this.butViewScore.BorderThickness = 3;
            this.butViewScore.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butViewScore.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butViewScore.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butViewScore.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butViewScore.FillColor = System.Drawing.Color.LimeGreen;
            this.butViewScore.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butViewScore.ForeColor = System.Drawing.Color.Black;
            this.butViewScore.Location = new System.Drawing.Point(751, 501);
            this.butViewScore.Margin = new System.Windows.Forms.Padding(2);
            this.butViewScore.Name = "butViewScore";
            this.butViewScore.Size = new System.Drawing.Size(109, 32);
            this.butViewScore.TabIndex = 58;
            this.butViewScore.Text = "View Score";
            this.butViewScore.Click += new System.EventHandler(this.butViewScore_Click_1);
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.NullValue = ((object)(resources.GetObject("dataGridViewCellStyle9.NullValue")));
            this.dataGridViewImageColumn1.DefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridViewImageColumn1.FillWeight = 50F;
            this.dataGridViewImageColumn1.HeaderText = "";
            this.dataGridViewImageColumn1.Image = global::AdminApp.Properties.Resources.icon_viewScore;
            this.dataGridViewImageColumn1.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dataGridViewImageColumn1.MinimumWidth = 50;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.Width = 50;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(308, 14);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(302, 32);
            this.labelHeader.TabIndex = 56;
            this.labelHeader.Text = "LIST OF ASSIGNED CLASSES";
            // 
            // Year
            // 
            this.Year.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Year.HeaderText = "Year";
            this.Year.MinimumWidth = 100;
            this.Year.Name = "Year";
            this.Year.ReadOnly = true;
            // 
            // Semester
            // 
            this.Semester.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Semester.HeaderText = "Semester";
            this.Semester.MinimumWidth = 100;
            this.Semester.Name = "Semester";
            this.Semester.ReadOnly = true;
            // 
            // practiceHours
            // 
            this.practiceHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.practiceHours.FillWeight = 150F;
            this.practiceHours.HeaderText = "Practice Hours";
            this.practiceHours.MinimumWidth = 150;
            this.practiceHours.Name = "practiceHours";
            this.practiceHours.ReadOnly = true;
            this.practiceHours.Width = 150;
            // 
            // theoryHours
            // 
            this.theoryHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.theoryHours.FillWeight = 150F;
            this.theoryHours.HeaderText = "Theory Hours";
            this.theoryHours.MinimumWidth = 150;
            this.theoryHours.Name = "theoryHours";
            this.theoryHours.ReadOnly = true;
            this.theoryHours.Width = 150;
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
            // ClassName
            // 
            this.ClassName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ClassName.FillWeight = 180F;
            this.ClassName.HeaderText = "Class Name";
            this.ClassName.MinimumWidth = 180;
            this.ClassName.Name = "ClassName";
            this.ClassName.ReadOnly = true;
            // 
            // classesID
            // 
            this.classesID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.classesID.FillWeight = 120F;
            this.classesID.HeaderText = "Class ID";
            this.classesID.MinimumWidth = 120;
            this.classesID.Name = "classesID";
            this.classesID.ReadOnly = true;
            this.classesID.Width = 120;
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
            // dgvAssignedClasses
            // 
            this.dgvAssignedClasses.AllowUserToAddRows = false;
            this.dgvAssignedClasses.AllowUserToDeleteRows = false;
            this.dgvAssignedClasses.AllowUserToResizeColumns = false;
            this.dgvAssignedClasses.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            this.dgvAssignedClasses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvAssignedClasses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvAssignedClasses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAssignedClasses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvAssignedClasses.ColumnHeadersHeight = 50;
            this.dgvAssignedClasses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAssignedClasses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.No,
            this.subOpenID,
            this.classesID,
            this.ClassName,
            this.credits,
            this.theoryHours,
            this.practiceHours,
            this.Semester,
            this.Year});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAssignedClasses.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvAssignedClasses.GridColor = System.Drawing.Color.Black;
            this.dgvAssignedClasses.Location = new System.Drawing.Point(26, 99);
            this.dgvAssignedClasses.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAssignedClasses.Name = "dgvAssignedClasses";
            this.dgvAssignedClasses.ReadOnly = true;
            this.dgvAssignedClasses.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvAssignedClasses.RowHeadersVisible = false;
            this.dgvAssignedClasses.RowHeadersWidth = 51;
            this.dgvAssignedClasses.RowTemplate.Height = 24;
            this.dgvAssignedClasses.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvAssignedClasses.Size = new System.Drawing.Size(833, 390);
            this.dgvAssignedClasses.TabIndex = 57;
            this.dgvAssignedClasses.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssignedClasses.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvAssignedClasses.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvAssignedClasses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvAssignedClasses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvAssignedClasses.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssignedClasses.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAssignedClasses.ThemeStyle.HeaderStyle.Height = 50;
            this.dgvAssignedClasses.ThemeStyle.ReadOnly = true;
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.Height = 24;
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssignedClasses.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // assignedClassesUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.textSearch);
            this.Controls.Add(this.butViewScore);
            this.Controls.Add(this.labelHeader);
            this.Controls.Add(this.dgvAssignedClasses);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "assignedClassesUC";
            this.Size = new System.Drawing.Size(895, 544);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignedClasses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox textSearch;
        private Guna.UI2.WinForms.Guna2Button butViewScore;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.DataGridViewTextBoxColumn Year;
        private System.Windows.Forms.DataGridViewTextBoxColumn Semester;
        private System.Windows.Forms.DataGridViewTextBoxColumn practiceHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn theoryHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn credits;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClassName;
        private System.Windows.Forms.DataGridViewTextBoxColumn classesID;
        private System.Windows.Forms.DataGridViewTextBoxColumn subOpenID;
        private System.Windows.Forms.DataGridViewTextBoxColumn No;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAssignedClasses;
    }
}
