namespace AdminApp.Forms.Internal.NVPDT
{
    partial class addCoursesForm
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
            this.tbOpenCourseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbCourseOfferingID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lbCourseID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbLecturerID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbSemester = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbYear = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbYear = new Guna.UI2.WinForms.Guna2TextBox();
            this.butCancel = new Guna.UI2.WinForms.Guna2Button();
            this.butSave = new Guna.UI2.WinForms.Guna2Button();
            this.tbCourseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbLetureID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbSemester = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // tbOpenCourseID
            // 
            this.tbOpenCourseID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbOpenCourseID.DefaultText = "";
            this.tbOpenCourseID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbOpenCourseID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbOpenCourseID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbOpenCourseID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbOpenCourseID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbOpenCourseID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbOpenCourseID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbOpenCourseID.Location = new System.Drawing.Point(244, 105);
            this.tbOpenCourseID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbOpenCourseID.Name = "tbOpenCourseID";
            this.tbOpenCourseID.PlaceholderText = "";
            this.tbOpenCourseID.SelectedText = "";
            this.tbOpenCourseID.Size = new System.Drawing.Size(248, 36);
            this.tbOpenCourseID.TabIndex = 56;
            // 
            // lbCourseOfferingID
            // 
            this.lbCourseOfferingID.AutoSize = false;
            this.lbCourseOfferingID.BackColor = System.Drawing.Color.Transparent;
            this.lbCourseOfferingID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCourseOfferingID.Location = new System.Drawing.Point(45, 108);
            this.lbCourseOfferingID.Margin = new System.Windows.Forms.Padding(2);
            this.lbCourseOfferingID.Name = "lbCourseOfferingID";
            this.lbCourseOfferingID.Size = new System.Drawing.Size(182, 33);
            this.lbCourseOfferingID.TabIndex = 55;
            this.lbCourseOfferingID.Text = "Course Offering ID";
            this.lbCourseOfferingID.TextAlignment = System.Drawing.ContentAlignment.TopRight;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Controls.Add(this.logo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(584, 64);
            this.panelHeader.TabIndex = 57;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(81, 19);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(304, 34);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "ADD NEW COURSE OFFERING";
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.icon_addCourse;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(5, 2);
            this.logo.Margin = new System.Windows.Forms.Padding(4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(72, 56);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
            // 
            // lbCourseID
            // 
            this.lbCourseID.AutoSize = false;
            this.lbCourseID.BackColor = System.Drawing.Color.Transparent;
            this.lbCourseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCourseID.Location = new System.Drawing.Point(104, 185);
            this.lbCourseID.Margin = new System.Windows.Forms.Padding(2);
            this.lbCourseID.Name = "lbCourseID";
            this.lbCourseID.Size = new System.Drawing.Size(123, 30);
            this.lbCourseID.TabIndex = 55;
            this.lbCourseID.Text = "Course ID";
            this.lbCourseID.TextAlignment = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbLecturerID
            // 
            this.lbLecturerID.AutoSize = false;
            this.lbLecturerID.BackColor = System.Drawing.Color.Transparent;
            this.lbLecturerID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLecturerID.Location = new System.Drawing.Point(123, 262);
            this.lbLecturerID.Margin = new System.Windows.Forms.Padding(2);
            this.lbLecturerID.Name = "lbLecturerID";
            this.lbLecturerID.Size = new System.Drawing.Size(104, 30);
            this.lbLecturerID.TabIndex = 55;
            this.lbLecturerID.Text = "Leturer ID";
            this.lbLecturerID.TextAlignment = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbSemester
            // 
            this.lbSemester.AutoSize = false;
            this.lbSemester.BackColor = System.Drawing.Color.Transparent;
            this.lbSemester.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSemester.Location = new System.Drawing.Point(102, 341);
            this.lbSemester.Margin = new System.Windows.Forms.Padding(2);
            this.lbSemester.Name = "lbSemester";
            this.lbSemester.Size = new System.Drawing.Size(125, 30);
            this.lbSemester.TabIndex = 55;
            this.lbSemester.Text = "Semester";
            this.lbSemester.TextAlignment = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbYear
            // 
            this.lbYear.AutoSize = false;
            this.lbYear.BackColor = System.Drawing.Color.Transparent;
            this.lbYear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbYear.Location = new System.Drawing.Point(102, 408);
            this.lbYear.Margin = new System.Windows.Forms.Padding(2);
            this.lbYear.Name = "lbYear";
            this.lbYear.Size = new System.Drawing.Size(125, 30);
            this.lbYear.TabIndex = 55;
            this.lbYear.Text = "Year";
            this.lbYear.TextAlignment = System.Drawing.ContentAlignment.TopRight;
            // 
            // tbYear
            // 
            this.tbYear.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbYear.DefaultText = "";
            this.tbYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbYear.Enabled = false;
            this.tbYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbYear.Location = new System.Drawing.Point(242, 402);
            this.tbYear.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbYear.Name = "tbYear";
            this.tbYear.PlaceholderText = "";
            this.tbYear.SelectedText = "";
            this.tbYear.Size = new System.Drawing.Size(248, 36);
            this.tbYear.TabIndex = 56;
            // 
            // butCancel
            // 
            this.butCancel.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butCancel.BorderRadius = 7;
            this.butCancel.BorderThickness = 3;
            this.butCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butCancel.FillColor = System.Drawing.Color.Red;
            this.butCancel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancel.ForeColor = System.Drawing.Color.Black;
            this.butCancel.Location = new System.Drawing.Point(301, 510);
            this.butCancel.Margin = new System.Windows.Forms.Padding(2);
            this.butCancel.Name = "butCancel";
            this.butCancel.Size = new System.Drawing.Size(120, 40);
            this.butCancel.TabIndex = 67;
            this.butCancel.Text = "Cancel";
            this.butCancel.Click += new System.EventHandler(this.butCancel_Click);
            // 
            // butSave
            // 
            this.butSave.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butSave.BorderRadius = 7;
            this.butSave.BorderThickness = 3;
            this.butSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butSave.FillColor = System.Drawing.Color.LimeGreen;
            this.butSave.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butSave.ForeColor = System.Drawing.Color.Black;
            this.butSave.Location = new System.Drawing.Point(161, 510);
            this.butSave.Margin = new System.Windows.Forms.Padding(2);
            this.butSave.Name = "butSave";
            this.butSave.Size = new System.Drawing.Size(120, 40);
            this.butSave.TabIndex = 66;
            this.butSave.Text = "Add";
            this.butSave.Click += new System.EventHandler(this.butSave_Click);
            // 
            // tbCourseID
            // 
            this.tbCourseID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbCourseID.DefaultText = "";
            this.tbCourseID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbCourseID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbCourseID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCourseID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCourseID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCourseID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCourseID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCourseID.Location = new System.Drawing.Point(242, 179);
            this.tbCourseID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbCourseID.Name = "tbCourseID";
            this.tbCourseID.PlaceholderText = "";
            this.tbCourseID.SelectedText = "";
            this.tbCourseID.Size = new System.Drawing.Size(248, 36);
            this.tbCourseID.TabIndex = 56;
            // 
            // tbLetureID
            // 
            this.tbLetureID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbLetureID.DefaultText = "";
            this.tbLetureID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbLetureID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbLetureID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbLetureID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbLetureID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbLetureID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbLetureID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbLetureID.Location = new System.Drawing.Point(244, 256);
            this.tbLetureID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbLetureID.Name = "tbLetureID";
            this.tbLetureID.PlaceholderText = "";
            this.tbLetureID.SelectedText = "";
            this.tbLetureID.Size = new System.Drawing.Size(248, 36);
            this.tbLetureID.TabIndex = 56;
            // 
            // tbSemester
            // 
            this.tbSemester.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbSemester.DefaultText = "";
            this.tbSemester.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbSemester.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbSemester.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbSemester.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbSemester.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSemester.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbSemester.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSemester.Location = new System.Drawing.Point(242, 335);
            this.tbSemester.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbSemester.Name = "tbSemester";
            this.tbSemester.PlaceholderText = "";
            this.tbSemester.SelectedText = "";
            this.tbSemester.Size = new System.Drawing.Size(248, 36);
            this.tbSemester.TabIndex = 68;
            // 
            // addCoursesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(584, 598);
            this.Controls.Add(this.tbSemester);
            this.Controls.Add(this.butCancel);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lbYear);
            this.Controls.Add(this.tbYear);
            this.Controls.Add(this.tbLetureID);
            this.Controls.Add(this.tbCourseID);
            this.Controls.Add(this.tbOpenCourseID);
            this.Controls.Add(this.lbSemester);
            this.Controls.Add(this.lbLecturerID);
            this.Controls.Add(this.lbCourseID);
            this.Controls.Add(this.lbCourseOfferingID);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.Name = "addCoursesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "addCoursesForm";
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox tbOpenCourseID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCourseOfferingID;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCourseID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbLecturerID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbSemester;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbYear;
        private Guna.UI2.WinForms.Guna2TextBox tbYear;
        private Guna.UI2.WinForms.Guna2Button butCancel;
        private Guna.UI2.WinForms.Guna2Button butSave;
        private Guna.UI2.WinForms.Guna2TextBox tbCourseID;
        private Guna.UI2.WinForms.Guna2TextBox tbLetureID;
        private Guna.UI2.WinForms.Guna2TextBox tbSemester;
    }
}