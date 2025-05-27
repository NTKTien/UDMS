namespace AdminApp.Forms.Internal.NVPDT
{
    partial class addRegistrationForm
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
            this.tbStudentID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbStdudentID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.butCancel = new Guna.UI2.WinForms.Guna2Button();
            this.butSave = new Guna.UI2.WinForms.Guna2Button();
            this.lbOpenCourseID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbOpenCourseID = new Guna.UI2.WinForms.Guna2TextBox();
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
            this.panelHeader.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(688, 77);
            this.panelHeader.TabIndex = 75;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(97, 23);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(256, 41);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "ADD REGISTRATION";
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.icon_addRegistration;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(7, 7);
            this.logo.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(82, 59);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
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
            this.tbStudentID.Location = new System.Drawing.Point(293, 124);
            this.tbStudentID.Margin = new System.Windows.Forms.Padding(2, 5, 2, 5);
            this.tbStudentID.Name = "tbStudentID";
            this.tbStudentID.PlaceholderText = "";
            this.tbStudentID.SelectedText = "";
            this.tbStudentID.Size = new System.Drawing.Size(298, 43);
            this.tbStudentID.TabIndex = 73;
            // 
            // lbStdudentID
            // 
            this.lbStdudentID.AutoSize = false;
            this.lbStdudentID.BackColor = System.Drawing.Color.Transparent;
            this.lbStdudentID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStdudentID.Location = new System.Drawing.Point(85, 131);
            this.lbStdudentID.Margin = new System.Windows.Forms.Padding(2);
            this.lbStdudentID.Name = "lbStdudentID";
            this.lbStdudentID.Size = new System.Drawing.Size(192, 36);
            this.lbStdudentID.TabIndex = 68;
            this.lbStdudentID.Text = "Student ID";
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
            this.butCancel.Location = new System.Drawing.Point(358, 326);
            this.butCancel.Margin = new System.Windows.Forms.Padding(2);
            this.butCancel.Name = "butCancel";
            this.butCancel.Size = new System.Drawing.Size(144, 48);
            this.butCancel.TabIndex = 80;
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
            this.butSave.Location = new System.Drawing.Point(198, 326);
            this.butSave.Margin = new System.Windows.Forms.Padding(2);
            this.butSave.Name = "butSave";
            this.butSave.Size = new System.Drawing.Size(144, 48);
            this.butSave.TabIndex = 79;
            this.butSave.Text = "Add";
            this.butSave.Click += new System.EventHandler(this.butSave_Click_1);
            // 
            // lbOpenCourseID
            // 
            this.lbOpenCourseID.AutoSize = false;
            this.lbOpenCourseID.BackColor = System.Drawing.Color.Transparent;
            this.lbOpenCourseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOpenCourseID.Location = new System.Drawing.Point(85, 229);
            this.lbOpenCourseID.Margin = new System.Windows.Forms.Padding(2);
            this.lbOpenCourseID.Name = "lbOpenCourseID";
            this.lbOpenCourseID.Size = new System.Drawing.Size(188, 36);
            this.lbOpenCourseID.TabIndex = 72;
            this.lbOpenCourseID.Text = "Open Course ID";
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
            this.tbOpenCourseID.Location = new System.Drawing.Point(293, 226);
            this.tbOpenCourseID.Margin = new System.Windows.Forms.Padding(2, 5, 2, 5);
            this.tbOpenCourseID.Name = "tbOpenCourseID";
            this.tbOpenCourseID.PlaceholderText = "";
            this.tbOpenCourseID.SelectedText = "";
            this.tbOpenCourseID.Size = new System.Drawing.Size(298, 43);
            this.tbOpenCourseID.TabIndex = 73;
            // 
            // addRegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(688, 407);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.tbOpenCourseID);
            this.Controls.Add(this.tbStudentID);
            this.Controls.Add(this.lbStdudentID);
            this.Controls.Add(this.butCancel);
            this.Controls.Add(this.butSave);
            this.Controls.Add(this.lbOpenCourseID);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "addRegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "addRegistrationForm";
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2TextBox tbStudentID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbStdudentID;
        private Guna.UI2.WinForms.Guna2Button butCancel;
        private Guna.UI2.WinForms.Guna2Button butSave;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbOpenCourseID;
        private Guna.UI2.WinForms.Guna2TextBox tbOpenCourseID;
    }
}