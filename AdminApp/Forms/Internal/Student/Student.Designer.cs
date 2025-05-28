using System.Drawing;

namespace AdminApp.Forms.Internal
{
    partial class StudentForm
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
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ButHome = new Guna.UI2.WinForms.Guna2Button();
            this.menuContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.menu = new Guna.UI2.WinForms.Guna2Button();
            this.butProfile = new Guna.UI2.WinForms.Guna2Button();
            this.butOpenCourses = new Guna.UI2.WinForms.Guna2Button();
            this.butRegisteredCourse = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.butLogout = new Guna.UI2.WinForms.Guna2Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.menuTransaction = new System.Windows.Forms.Timer(this.components);
            this.sidebarTransaction = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.sidebar.SuspendLayout();
            this.panel2.SuspendLayout();
            this.menuContainer.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(1298, 64);
            this.panelHeader.TabIndex = 32;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(92, 11);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(456, 41);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "INTERNAL DATA MANAGEMENT SYSTEM";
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
            this.butExit.Location = new System.Drawing.Point(1236, -6);
            this.butExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(58, 59);
            this.butExit.TabIndex = 17;
            this.butExit.Click += new System.EventHandler(this.butExit_Click);
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.iconPH2;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(4, 5);
            this.logo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(81, 56);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
            this.logo.Click += new System.EventHandler(this.logo_Click);
            this.logo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.logo_MouseDown);
            this.logo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.logo_MouseUp);
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.SteelBlue;
            this.sidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sidebar.Controls.Add(this.panel2);
            this.sidebar.Controls.Add(this.menuContainer);
            this.sidebar.Controls.Add(this.panel1);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 64);
            this.sidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(178, 680);
            this.sidebar.TabIndex = 33;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightSeaGreen;
            this.panel2.Controls.Add(this.ButHome);
            this.panel2.Location = new System.Drawing.Point(4, 4);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(175, 54);
            this.panel2.TabIndex = 18;
            // 
            // ButHome
            // 
            this.ButHome.BackColor = System.Drawing.Color.Transparent;
            this.ButHome.BorderThickness = 1;
            this.ButHome.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.ButHome.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ButHome.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ButHome.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ButHome.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ButHome.FillColor = System.Drawing.Color.LightSeaGreen;
            this.ButHome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButHome.ForeColor = System.Drawing.Color.Black;
            this.ButHome.Location = new System.Drawing.Point(0, 1);
            this.ButHome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ButHome.Name = "ButHome";
            this.ButHome.Size = new System.Drawing.Size(171, 50);
            this.ButHome.TabIndex = 6;
            this.ButHome.Text = "Home";
            this.ButHome.Click += new System.EventHandler(this.ButHome_Click);
            // 
            // menuContainer
            // 
            this.menuContainer.BackColor = System.Drawing.Color.LightSeaGreen;
            this.menuContainer.Controls.Add(this.menu);
            this.menuContainer.Controls.Add(this.butProfile);
            this.menuContainer.Controls.Add(this.butOpenCourses);
            this.menuContainer.Controls.Add(this.butRegisteredCourse);
            this.menuContainer.Location = new System.Drawing.Point(4, 66);
            this.menuContainer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.menuContainer.Name = "menuContainer";
            this.menuContainer.Size = new System.Drawing.Size(175, 56);
            this.menuContainer.TabIndex = 16;
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.Transparent;
            this.menu.BorderThickness = 1;
            this.menu.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.menu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.menu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.menu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.menu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.menu.FillColor = System.Drawing.Color.LightSeaGreen;
            this.menu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.menu.ForeColor = System.Drawing.Color.Black;
            this.menu.Location = new System.Drawing.Point(4, 4);
            this.menu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(168, 50);
            this.menu.TabIndex = 4;
            this.menu.Text = "Menu";
            this.menu.Click += new System.EventHandler(this.menu_Click);
            // 
            // butProfile
            // 
            this.butProfile.BackColor = System.Drawing.Color.Transparent;
            this.butProfile.BorderThickness = 1;
            this.butProfile.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.butProfile.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butProfile.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butProfile.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butProfile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butProfile.FillColor = System.Drawing.Color.LightSeaGreen;
            this.butProfile.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butProfile.ForeColor = System.Drawing.Color.Black;
            this.butProfile.Location = new System.Drawing.Point(4, 62);
            this.butProfile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butProfile.Name = "butProfile";
            this.butProfile.Size = new System.Drawing.Size(168, 50);
            this.butProfile.TabIndex = 4;
            this.butProfile.Text = "Profile";
            this.butProfile.Click += new System.EventHandler(this.butProfile_Click);
            // 
            // butOpenCourses
            // 
            this.butOpenCourses.BackColor = System.Drawing.Color.Transparent;
            this.butOpenCourses.BorderThickness = 1;
            this.butOpenCourses.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.butOpenCourses.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butOpenCourses.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butOpenCourses.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butOpenCourses.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butOpenCourses.FillColor = System.Drawing.Color.LightSeaGreen;
            this.butOpenCourses.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butOpenCourses.ForeColor = System.Drawing.Color.Black;
            this.butOpenCourses.Location = new System.Drawing.Point(4, 120);
            this.butOpenCourses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butOpenCourses.Name = "butOpenCourses";
            this.butOpenCourses.Size = new System.Drawing.Size(168, 50);
            this.butOpenCourses.TabIndex = 4;
            this.butOpenCourses.Text = "Open courses";
            this.butOpenCourses.Click += new System.EventHandler(this.butOpenCourses_Click);
            // 
            // butRegisteredCourse
            // 
            this.butRegisteredCourse.BackColor = System.Drawing.Color.Transparent;
            this.butRegisteredCourse.BorderThickness = 1;
            this.butRegisteredCourse.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.butRegisteredCourse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butRegisteredCourse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butRegisteredCourse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butRegisteredCourse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butRegisteredCourse.FillColor = System.Drawing.Color.LightSeaGreen;
            this.butRegisteredCourse.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butRegisteredCourse.ForeColor = System.Drawing.Color.Black;
            this.butRegisteredCourse.Location = new System.Drawing.Point(4, 178);
            this.butRegisteredCourse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butRegisteredCourse.Name = "butRegisteredCourse";
            this.butRegisteredCourse.Size = new System.Drawing.Size(168, 50);
            this.butRegisteredCourse.TabIndex = 4;
            this.butRegisteredCourse.Text = "Registered Course";
            this.butRegisteredCourse.Click += new System.EventHandler(this.butRegisteredCourse_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.panel1.Controls.Add(this.butLogout);
            this.panel1.Location = new System.Drawing.Point(4, 130);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(175, 54);
            this.panel1.TabIndex = 17;
            // 
            // butLogout
            // 
            this.butLogout.BackColor = System.Drawing.Color.Transparent;
            this.butLogout.BorderThickness = 1;
            this.butLogout.CheckedState.FillColor = System.Drawing.Color.Gainsboro;
            this.butLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butLogout.FillColor = System.Drawing.Color.LightSeaGreen;
            this.butLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butLogout.ForeColor = System.Drawing.Color.Black;
            this.butLogout.Location = new System.Drawing.Point(4, 1);
            this.butLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.butLogout.Name = "butLogout";
            this.butLogout.Size = new System.Drawing.Size(168, 50);
            this.butLogout.TabIndex = 6;
            this.butLogout.Text = "Logout";
            this.butLogout.Click += new System.EventHandler(this.butLogout_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.LightBlue;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(178, 64);
            this.panelContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1120, 680);
            this.panelContent.TabIndex = 34;
            // 
            // menuTransaction
            // 
            this.menuTransaction.Interval = 10;
            this.menuTransaction.Tick += new System.EventHandler(this.menuTransaction_Tick);
            // 
            // sidebarTransaction
            // 
            this.sidebarTransaction.Interval = 10;
            this.sidebarTransaction.Tick += new System.EventHandler(this.sidebarTransaction_Tick);
            // 
            // Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1298, 744);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Student";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.sidebar.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.menuContainer.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Button butExit;
        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2Button ButHome;
        private System.Windows.Forms.FlowLayoutPanel menuContainer;
        private Guna.UI2.WinForms.Guna2Button menu;
        private Guna.UI2.WinForms.Guna2Button butProfile;
        private Guna.UI2.WinForms.Guna2Button butRegisteredCourse;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button butLogout;
        public System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Timer menuTransaction;
        private System.Windows.Forms.Timer sidebarTransaction;
        private Guna.UI2.WinForms.Guna2Button butOpenCourses;
    }
}