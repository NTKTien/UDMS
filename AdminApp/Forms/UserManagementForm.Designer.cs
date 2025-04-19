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
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.PrivilegesBtn = new Guna.UI2.WinForms.Guna2Button();
            this.btnSystemUsers = new Guna.UI2.WinForms.Guna2Button();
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
            this.tableLayoutPanel.ColumnCount = 4;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel.Controls.Add(this.guna2Button1, 3, 0);
            this.tableLayoutPanel.Controls.Add(this.guna2Button3, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.PrivilegesBtn, 2, 0);
            this.tableLayoutPanel.Controls.Add(this.btnSystemUsers, 0, 0);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 47);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.Padding = new System.Windows.Forms.Padding(29, 10, 38, 0);
            this.tableLayoutPanel.RowCount = 1;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(1355, 65);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderThickness = 2;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.Black;
            this.guna2Button1.Image = global::AdminApp.Properties.Resources.logout_icon;
            this.guna2Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button1.ImageOffset = new System.Drawing.Point(-10, 0);
            this.guna2Button1.ImageSize = new System.Drawing.Size(80, 60);
            this.guna2Button1.Location = new System.Drawing.Point(998, 13);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(316, 49);
            this.guna2Button1.TabIndex = 10;
            this.guna2Button1.Text = "Logout";
            this.guna2Button1.TextOffset = new System.Drawing.Point(5, 0);
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // guna2Button3
            // 
            this.guna2Button3.BorderThickness = 2;
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.guna2Button3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button3.ForeColor = System.Drawing.Color.Black;
            this.guna2Button3.Image = global::AdminApp.Properties.Resources.userRole_icon;
            this.guna2Button3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button3.ImageOffset = new System.Drawing.Point(10, 0);
            this.guna2Button3.ImageSize = new System.Drawing.Size(45, 50);
            this.guna2Button3.Location = new System.Drawing.Point(354, 13);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(316, 49);
            this.guna2Button3.TabIndex = 9;
            this.guna2Button3.Text = "Roles";
            this.guna2Button3.TextOffset = new System.Drawing.Point(20, 0);
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // PrivilegesBtn
            // 
            this.PrivilegesBtn.BackColor = System.Drawing.Color.LavenderBlush;
            this.PrivilegesBtn.BorderThickness = 2;
            this.PrivilegesBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.PrivilegesBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.PrivilegesBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.PrivilegesBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.PrivilegesBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PrivilegesBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.PrivilegesBtn.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PrivilegesBtn.ForeColor = System.Drawing.Color.Black;
            this.PrivilegesBtn.Image = global::AdminApp.Properties.Resources.Privileges_icon;
            this.PrivilegesBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.PrivilegesBtn.ImageOffset = new System.Drawing.Point(10, 0);
            this.PrivilegesBtn.ImageSize = new System.Drawing.Size(45, 50);
            this.PrivilegesBtn.Location = new System.Drawing.Point(676, 13);
            this.PrivilegesBtn.Name = "PrivilegesBtn";
            this.PrivilegesBtn.Size = new System.Drawing.Size(316, 49);
            this.PrivilegesBtn.TabIndex = 8;
            this.PrivilegesBtn.Text = "Privileges";
            this.PrivilegesBtn.TextOffset = new System.Drawing.Point(10, 0);
            this.PrivilegesBtn.Click += new System.EventHandler(this.guna2Button2_Click_1);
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
            this.btnSystemUsers.Size = new System.Drawing.Size(316, 49);
            this.btnSystemUsers.TabIndex = 0;
            this.btnSystemUsers.Text = "Users";
            this.btnSystemUsers.TextOffset = new System.Drawing.Point(15, 0);
            this.btnSystemUsers.Click += new System.EventHandler(this.btnSystemUsers_Click);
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
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private Guna.UI2.WinForms.Guna2Button PrivilegesBtn;
    }
}