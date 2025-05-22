namespace AdminApp.Forms.Internal.NVPCTSV
{
    partial class updateOpenCourseForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.butCancel = new Guna.UI2.WinForms.Guna2Button();
            this.butUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.cmbSemester = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lbYear = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbLetureID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbCourseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbOpenCourseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbSemester = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbLecturerID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCourseID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbOpenCourseID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(590, 64);
            this.panelHeader.TabIndex = 58;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(81, 19);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(304, 34);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "UPDATE COURSE OFFERING";
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.icon_addCourse;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(5, 3);
            this.logo.Margin = new System.Windows.Forms.Padding(4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(73, 56);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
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
            this.butCancel.Location = new System.Drawing.Point(310, 510);
            this.butCancel.Margin = new System.Windows.Forms.Padding(2);
            this.butCancel.Name = "butCancel";
            this.butCancel.Size = new System.Drawing.Size(120, 40);
            this.butCancel.TabIndex = 79;
            this.butCancel.Text = "Cancel";
            this.butCancel.Click += new System.EventHandler(this.butCancel_Click);
            // 
            // butUpdate
            // 
            this.butUpdate.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butUpdate.BorderRadius = 7;
            this.butUpdate.BorderThickness = 3;
            this.butUpdate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butUpdate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butUpdate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butUpdate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butUpdate.FillColor = System.Drawing.Color.LimeGreen;
            this.butUpdate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butUpdate.ForeColor = System.Drawing.Color.Black;
            this.butUpdate.Location = new System.Drawing.Point(170, 510);
            this.butUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.butUpdate.Name = "butUpdate";
            this.butUpdate.Size = new System.Drawing.Size(120, 40);
            this.butUpdate.TabIndex = 78;
            this.butUpdate.Text = "Update";
            // 
            // cmbSemester
            // 
            this.cmbSemester.BackColor = System.Drawing.Color.Transparent;
            this.cmbSemester.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSemester.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSemester.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSemester.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSemester.ItemHeight = 30;
            this.cmbSemester.Location = new System.Drawing.Point(253, 329);
            this.cmbSemester.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSemester.Name = "cmbSemester";
            this.cmbSemester.Size = new System.Drawing.Size(246, 36);
            this.cmbSemester.TabIndex = 77;
            // 
            // lbYear
            // 
            this.lbYear.AutoSize = false;
            this.lbYear.BackColor = System.Drawing.Color.Transparent;
            this.lbYear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbYear.Location = new System.Drawing.Point(89, 409);
            this.lbYear.Margin = new System.Windows.Forms.Padding(2);
            this.lbYear.Name = "lbYear";
            this.lbYear.Size = new System.Drawing.Size(125, 30);
            this.lbYear.TabIndex = 68;
            this.lbYear.Text = "Year";
            // 
            // guna2TextBox1
            // 
            this.guna2TextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.guna2TextBox1.DefaultText = "";
            this.guna2TextBox1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2TextBox1.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1.Location = new System.Drawing.Point(251, 403);
            this.guna2TextBox1.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.guna2TextBox1.Name = "guna2TextBox1";
            this.guna2TextBox1.PlaceholderText = "";
            this.guna2TextBox1.SelectedText = "";
            this.guna2TextBox1.Size = new System.Drawing.Size(248, 36);
            this.guna2TextBox1.TabIndex = 73;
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
            this.tbLetureID.Location = new System.Drawing.Point(253, 256);
            this.tbLetureID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbLetureID.Name = "tbLetureID";
            this.tbLetureID.PlaceholderText = "";
            this.tbLetureID.SelectedText = "";
            this.tbLetureID.Size = new System.Drawing.Size(248, 36);
            this.tbLetureID.TabIndex = 74;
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
            this.tbCourseID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCourseID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCourseID.Location = new System.Drawing.Point(251, 179);
            this.tbCourseID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbCourseID.Name = "tbCourseID";
            this.tbCourseID.PlaceholderText = "";
            this.tbCourseID.SelectedText = "";
            this.tbCourseID.Size = new System.Drawing.Size(248, 36);
            this.tbCourseID.TabIndex = 75;
            // 
            // tbOpenCourseID
            // 
            this.tbOpenCourseID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbOpenCourseID.DefaultText = "";
            this.tbOpenCourseID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbOpenCourseID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbOpenCourseID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbOpenCourseID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbOpenCourseID.Enabled = false;
            this.tbOpenCourseID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbOpenCourseID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbOpenCourseID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbOpenCourseID.Location = new System.Drawing.Point(253, 97);
            this.tbOpenCourseID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbOpenCourseID.Name = "tbOpenCourseID";
            this.tbOpenCourseID.PlaceholderText = "";
            this.tbOpenCourseID.SelectedText = "";
            this.tbOpenCourseID.Size = new System.Drawing.Size(248, 36);
            this.tbOpenCourseID.TabIndex = 76;
            // 
            // lbSemester
            // 
            this.lbSemester.AutoSize = false;
            this.lbSemester.BackColor = System.Drawing.Color.Transparent;
            this.lbSemester.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSemester.Location = new System.Drawing.Point(89, 335);
            this.lbSemester.Margin = new System.Windows.Forms.Padding(2);
            this.lbSemester.Name = "lbSemester";
            this.lbSemester.Size = new System.Drawing.Size(125, 30);
            this.lbSemester.TabIndex = 69;
            this.lbSemester.Text = "Semester";
            // 
            // lbLecturerID
            // 
            this.lbLecturerID.AutoSize = false;
            this.lbLecturerID.BackColor = System.Drawing.Color.Transparent;
            this.lbLecturerID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLecturerID.Location = new System.Drawing.Point(89, 262);
            this.lbLecturerID.Margin = new System.Windows.Forms.Padding(2);
            this.lbLecturerID.Name = "lbLecturerID";
            this.lbLecturerID.Size = new System.Drawing.Size(125, 30);
            this.lbLecturerID.TabIndex = 70;
            this.lbLecturerID.Text = "Leturer ID";
            // 
            // lbCourseID
            // 
            this.lbCourseID.AutoSize = false;
            this.lbCourseID.BackColor = System.Drawing.Color.Transparent;
            this.lbCourseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCourseID.Location = new System.Drawing.Point(89, 185);
            this.lbCourseID.Margin = new System.Windows.Forms.Padding(2);
            this.lbCourseID.Name = "lbCourseID";
            this.lbCourseID.Size = new System.Drawing.Size(129, 30);
            this.lbCourseID.TabIndex = 71;
            this.lbCourseID.Text = "Course ID";
            // 
            // lbOpenCourseID
            // 
            this.lbOpenCourseID.AutoSize = false;
            this.lbOpenCourseID.BackColor = System.Drawing.Color.Transparent;
            this.lbOpenCourseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOpenCourseID.Location = new System.Drawing.Point(89, 99);
            this.lbOpenCourseID.Margin = new System.Windows.Forms.Padding(2);
            this.lbOpenCourseID.Name = "lbOpenCourseID";
            this.lbOpenCourseID.Size = new System.Drawing.Size(160, 30);
            this.lbOpenCourseID.TabIndex = 72;
            this.lbOpenCourseID.Text = "Open Course ID";
            // 
            // updateOpenCourseUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(590, 581);
            this.Controls.Add(this.butCancel);
            this.Controls.Add(this.butUpdate);
            this.Controls.Add(this.cmbSemester);
            this.Controls.Add(this.lbYear);
            this.Controls.Add(this.guna2TextBox1);
            this.Controls.Add(this.tbLetureID);
            this.Controls.Add(this.tbCourseID);
            this.Controls.Add(this.tbOpenCourseID);
            this.Controls.Add(this.lbSemester);
            this.Controls.Add(this.lbLecturerID);
            this.Controls.Add(this.lbCourseID);
            this.Controls.Add(this.lbOpenCourseID);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "updateOpenCourseUC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "updateOpenCourseUC";
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2Button butCancel;
        private Guna.UI2.WinForms.Guna2Button butUpdate;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSemester;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbYear;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2TextBox tbLetureID;
        private Guna.UI2.WinForms.Guna2TextBox tbCourseID;
        private Guna.UI2.WinForms.Guna2TextBox tbOpenCourseID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbSemester;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbLecturerID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCourseID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbOpenCourseID;
    }
}