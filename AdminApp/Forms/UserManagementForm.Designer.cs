namespace AdminApp.Forms
{
    partial class UserManagementForm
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
            this.panelContent = new System.Windows.Forms.Panel();
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.btnSystemUsers = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrivileges = new Guna.UI2.WinForms.Guna2Button();
            this.btnUsersAndRoles = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.PanelHeader = new System.Windows.Forms.Panel();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.L_Header = new System.Windows.Forms.Label();
            this.tableLayoutPanel.SuspendLayout();
            this.PanelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelContent.Location = new System.Drawing.Point(0, 109);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1355, 655);
            this.panelContent.TabIndex = 0;
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.BackColor = System.Drawing.Color.LightBlue;
            this.tableLayoutPanel.ColumnCount = 5;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.Controls.Add(this.btnSystemUsers, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.btnPrivileges, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.btnUsersAndRoles, 2, 0);
            this.tableLayoutPanel.Controls.Add(this.btnRefresh, 3, 0);
            this.tableLayoutPanel.Controls.Add(this.btnLogout, 4, 0);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 47);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.Padding = new System.Windows.Forms.Padding(29, 10, 38, 0);
            this.tableLayoutPanel.RowCount = 1;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(1355, 65);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // btnSystemUsers
            // 
            this.btnSystemUsers.BorderThickness = 2;
            this.btnSystemUsers.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSystemUsers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSystemUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSystemUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSystemUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSystemUsers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSystemUsers.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSystemUsers.ForeColor = System.Drawing.Color.Black;
            this.btnSystemUsers.Image = global::AdminApp.Properties.Resources.systemUser_icon;
            this.btnSystemUsers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSystemUsers.ImageSize = new System.Drawing.Size(60, 50);
            this.btnSystemUsers.Location = new System.Drawing.Point(32, 13);
            this.btnSystemUsers.Name = "btnSystemUsers";
            this.btnSystemUsers.Size = new System.Drawing.Size(251, 49);
            this.btnSystemUsers.TabIndex = 0;
            this.btnSystemUsers.Text = "System Users";
            this.btnSystemUsers.TextOffset = new System.Drawing.Point(15, 0);
            this.btnSystemUsers.Click += new System.EventHandler(this.btnSystemUsers_Click);
            // 
            // btnPrivileges
            // 
            this.btnPrivileges.BorderThickness = 2;
            this.btnPrivileges.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrivileges.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrivileges.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrivileges.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrivileges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrivileges.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnPrivileges.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrivileges.ForeColor = System.Drawing.Color.Black;
            this.btnPrivileges.Image = global::AdminApp.Properties.Resources.Privileges_icon;
            this.btnPrivileges.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPrivileges.ImageOffset = new System.Drawing.Point(10, 0);
            this.btnPrivileges.ImageSize = new System.Drawing.Size(45, 50);
            this.btnPrivileges.Location = new System.Drawing.Point(289, 13);
            this.btnPrivileges.Name = "btnPrivileges";
            this.btnPrivileges.Size = new System.Drawing.Size(251, 49);
            this.btnPrivileges.TabIndex = 1;
            this.btnPrivileges.Text = "Privileges";
            this.btnPrivileges.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnUsersAndRoles
            // 
            this.btnUsersAndRoles.BorderThickness = 2;
            this.btnUsersAndRoles.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUsersAndRoles.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUsersAndRoles.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUsersAndRoles.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUsersAndRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUsersAndRoles.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnUsersAndRoles.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsersAndRoles.ForeColor = System.Drawing.Color.Black;
            this.btnUsersAndRoles.Image = global::AdminApp.Properties.Resources.userRole_icon;
            this.btnUsersAndRoles.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUsersAndRoles.ImageOffset = new System.Drawing.Point(10, 0);
            this.btnUsersAndRoles.ImageSize = new System.Drawing.Size(45, 50);
            this.btnUsersAndRoles.Location = new System.Drawing.Point(546, 13);
            this.btnUsersAndRoles.Name = "btnUsersAndRoles";
            this.btnUsersAndRoles.Size = new System.Drawing.Size(251, 49);
            this.btnUsersAndRoles.TabIndex = 2;
            this.btnUsersAndRoles.Text = "Users And Roles";
            this.btnUsersAndRoles.TextOffset = new System.Drawing.Point(20, 0);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BorderThickness = 2;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.Image = global::AdminApp.Properties.Resources.Refresh_icon1;
            this.btnRefresh.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRefresh.ImageOffset = new System.Drawing.Point(10, 0);
            this.btnRefresh.ImageSize = new System.Drawing.Size(45, 45);
            this.btnRefresh.Location = new System.Drawing.Point(803, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(251, 49);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.TextOffset = new System.Drawing.Point(10, 0);
            // 
            // btnLogout
            // 
            this.btnLogout.BorderThickness = 2;
            this.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Black;
            this.btnLogout.Image = global::AdminApp.Properties.Resources.logout_icon;
            this.btnLogout.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLogout.ImageOffset = new System.Drawing.Point(-10, 0);
            this.btnLogout.ImageSize = new System.Drawing.Size(80, 60);
            this.btnLogout.Location = new System.Drawing.Point(1060, 13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(254, 49);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextOffset = new System.Drawing.Point(5, 0);
            // 
            // PanelHeader
            // 
            this.PanelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.PanelHeader.Controls.Add(this.butExit);
            this.PanelHeader.Controls.Add(this.L_Header);
            this.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelHeader.Location = new System.Drawing.Point(0, 0);
            this.PanelHeader.Name = "PanelHeader";
            this.PanelHeader.Size = new System.Drawing.Size(1355, 47);
            this.PanelHeader.TabIndex = 1;
            // 
            // butExit
            // 
            this.butExit.AutoRoundedCorners = true;
            this.butExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.butExit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.butExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.butExit.ForeColor = System.Drawing.Color.White;
            this.butExit.Image = global::AdminApp.Properties.Resources.ButExit;
            this.butExit.ImageSize = new System.Drawing.Size(50, 50);
            this.butExit.Location = new System.Drawing.Point(1309, 0);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(46, 47);
            this.butExit.TabIndex = 0;
            this.butExit.Click += new System.EventHandler(this.butExit_Click);
            // 
            // L_Header
            // 
            this.L_Header.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Header.ForeColor = System.Drawing.Color.White;
            this.L_Header.Location = new System.Drawing.Point(3, 9);
            this.L_Header.Name = "L_Header";
            this.L_Header.Size = new System.Drawing.Size(255, 29);
            this.L_Header.TabIndex = 0;
            this.L_Header.Text = "Oracle DB Server Manager";
            // 
            // UserManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1355, 764);
            this.Controls.Add(this.tableLayoutPanel);
            this.Controls.Add(this.PanelHeader);
            this.Controls.Add(this.panelContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UserManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserManagementForm";
            this.Load += new System.EventHandler(this.UserManagementForm_Load);
            this.tableLayoutPanel.ResumeLayout(false);
            this.PanelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel PanelHeader;
        private System.Windows.Forms.Label L_Header;
        private Guna.UI2.WinForms.Guna2Button butExit;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private Guna.UI2.WinForms.Guna2Button btnSystemUsers;
        private Guna.UI2.WinForms.Guna2Button btnPrivileges;
        private Guna.UI2.WinForms.Guna2Button btnUsersAndRoles;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
    }
}