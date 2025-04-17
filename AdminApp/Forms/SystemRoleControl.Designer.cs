namespace AdminApp.Forms
{
    partial class SystemRoleControl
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
            this.panelContent = new System.Windows.Forms.Panel();
            this.butRevokeRole = new Guna.UI2.WinForms.Guna2Button();
            this.butGrantRole = new Guna.UI2.WinForms.Guna2Button();
            this.dgvRoles = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ROLE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROLE_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PASSWORD_REQUIRED = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.butDelete = new Guna.UI2.WinForms.Guna2Button();
            this.butAddRole = new Guna.UI2.WinForms.Guna2Button();
            this.textSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.butEdit = new Guna.UI2.WinForms.Guna2Button();
            this.butGrantRole = new Guna.UI2.WinForms.Guna2Button();
            this.butRevokeRole = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.butRevokeRole);
            this.panelContent.Controls.Add(this.butGrantRole);
            this.panelContent.Controls.Add(this.dgvRoles);
            this.panelContent.Controls.Add(this.butDelete);
            this.panelContent.Controls.Add(this.butAddRole);
            this.panelContent.Controls.Add(this.guna2PictureBox1);
            this.panelContent.Controls.Add(this.textSearch);
            this.panelContent.Controls.Add(this.butEdit);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1084, 519);
            this.panelContent.TabIndex = 0;
            // 
            // butRevokeRole
            // 
            this.butRevokeRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butRevokeRole.BorderRadius = 7;
            this.butRevokeRole.BorderThickness = 3;
            this.butRevokeRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butRevokeRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butRevokeRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butRevokeRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butRevokeRole.FillColor = System.Drawing.Color.Red;
            this.butRevokeRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butRevokeRole.ForeColor = System.Drawing.Color.Black;
            this.butRevokeRole.Location = new System.Drawing.Point(492, 27);
            this.butRevokeRole.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butRevokeRole.Name = "butRevokeRole";
            this.butRevokeRole.Size = new System.Drawing.Size(86, 30);
            this.butRevokeRole.TabIndex = 13;
            this.butRevokeRole.Text = "Revoke";
            // 
            // butGrantRole
            // 
            this.butGrantRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butGrantRole.BorderRadius = 7;
            this.butGrantRole.BorderThickness = 3;
            this.butGrantRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butGrantRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butGrantRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butGrantRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butGrantRole.FillColor = System.Drawing.Color.LimeGreen;
            this.butGrantRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butGrantRole.ForeColor = System.Drawing.Color.Black;
            this.butGrantRole.Location = new System.Drawing.Point(377, 27);
            this.butGrantRole.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butGrantRole.Name = "butGrantRole";
            this.butGrantRole.Size = new System.Drawing.Size(86, 30);
            this.butGrantRole.TabIndex = 12;
            this.butGrantRole.Text = "Grant";
            this.butGrantRole.Click += new System.EventHandler(this.butGrantRole_Click);
            // 
            // dgvRoles
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvRoles.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRoles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRoles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRoles.ColumnHeadersHeight = 50;
            this.dgvRoles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRoles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ROLE,
            this.ROLE_ID,
            this.PASSWORD_REQUIRED});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRoles.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRoles.GridColor = System.Drawing.Color.Black;
            this.dgvRoles.Location = new System.Drawing.Point(29, 70);
            this.dgvRoles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvRoles.Name = "dgvRoles";
            this.dgvRoles.ReadOnly = true;
            this.dgvRoles.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvRoles.RowHeadersVisible = false;
            this.dgvRoles.RowHeadersWidth = 51;
            this.dgvRoles.RowTemplate.Height = 24;
            this.dgvRoles.Size = new System.Drawing.Size(1026, 421);
            this.dgvRoles.TabIndex = 9;
            this.dgvRoles.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoles.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvRoles.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvRoles.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvRoles.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvRoles.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoles.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.dgvRoles.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvRoles.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvRoles.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRoles.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRoles.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvRoles.ThemeStyle.HeaderStyle.Height = 50;
            this.dgvRoles.ThemeStyle.ReadOnly = true;
            this.dgvRoles.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRoles.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRoles.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRoles.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRoles.ThemeStyle.RowsStyle.Height = 24;
            this.dgvRoles.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRoles.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // ROLE
            // 
            this.ROLE.FillWeight = 88.48768F;
            this.ROLE.HeaderText = "ROLE";
            this.ROLE.MinimumWidth = 6;
            this.ROLE.Name = "ROLE";
            this.ROLE.ReadOnly = true;
            this.ROLE.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ROLE_ID
            // 
            this.ROLE_ID.HeaderText = "ROLE_ID";
            this.ROLE_ID.MinimumWidth = 6;
            this.ROLE_ID.Name = "ROLE_ID";
            this.ROLE_ID.ReadOnly = true;
            // 
            // PASSWORD_REQUIRED
            // 
            this.PASSWORD_REQUIRED.HeaderText = "PASSWORD_REQUIRED";
            this.PASSWORD_REQUIRED.MinimumWidth = 6;
            this.PASSWORD_REQUIRED.Name = "PASSWORD_REQUIRED";
            this.PASSWORD_REQUIRED.ReadOnly = true;
            // 
            // butDelete
            // 
            this.butDelete.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butDelete.BorderRadius = 7;
            this.butDelete.BorderThickness = 3;
            this.butDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butDelete.FillColor = System.Drawing.Color.Red;
            this.butDelete.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butDelete.ForeColor = System.Drawing.Color.Black;
            this.butDelete.Location = new System.Drawing.Point(261, 27);
            this.butDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butDelete.Name = "butDelete";
            this.butDelete.Size = new System.Drawing.Size(86, 30);
            this.butDelete.TabIndex = 6;
            this.butDelete.Text = "Delete";
            this.butDelete.Click += new System.EventHandler(this.butDelete_Click);
            // 
            // butAddRole
            // 
            this.butAddRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butAddRole.BorderRadius = 7;
            this.butAddRole.BorderThickness = 3;
            this.butAddRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butAddRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butAddRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butAddRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butAddRole.FillColor = System.Drawing.Color.LimeGreen;
            this.butAddRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAddRole.ForeColor = System.Drawing.Color.Black;
            this.butAddRole.Location = new System.Drawing.Point(29, 27);
            this.butAddRole.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butAddRole.Name = "butAddRole";
            this.butAddRole.Size = new System.Drawing.Size(86, 30);
            this.butAddRole.TabIndex = 7;
            this.butAddRole.Text = "Add";
            this.butAddRole.Click += new System.EventHandler(this.butAddRole_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::AdminApp.Properties.Resources.search_icon;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(1024, 28);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(31, 29);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 11;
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
            this.textSearch.Location = new System.Drawing.Point(786, 27);
            this.textSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.textSearch.Name = "textSearch";
            this.textSearch.PlaceholderText = "";
            this.textSearch.SelectedText = "";
            this.textSearch.Size = new System.Drawing.Size(269, 31);
            this.textSearch.TabIndex = 10;
            this.textSearch.TextChanged += new System.EventHandler(this.textSearch_TextChanged);
            // 
            // butEdit
            // 
            this.butEdit.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butEdit.BorderRadius = 7;
            this.butEdit.BorderThickness = 3;
            this.butEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butEdit.FillColor = System.Drawing.Color.LimeGreen;
            this.butEdit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butEdit.ForeColor = System.Drawing.Color.Black;
            this.butEdit.Location = new System.Drawing.Point(146, 27);
            this.butEdit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butEdit.Name = "butEdit";
            this.butEdit.Size = new System.Drawing.Size(86, 30);
            this.butEdit.TabIndex = 8;
            this.butEdit.Text = "Edit";
            this.butEdit.Click += new System.EventHandler(this.butEdit_Click);
            // 
            // butGrantRole
            // 
            this.butGrantRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butGrantRole.BorderRadius = 7;
            this.butGrantRole.BorderThickness = 3;
            this.butGrantRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butGrantRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butGrantRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butGrantRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butGrantRole.FillColor = System.Drawing.Color.LimeGreen;
            this.butGrantRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butGrantRole.ForeColor = System.Drawing.Color.Black;
            this.butGrantRole.Location = new System.Drawing.Point(471, 34);
            this.butGrantRole.Name = "butGrantRole";
            this.butGrantRole.Size = new System.Drawing.Size(107, 37);
            this.butGrantRole.TabIndex = 12;
            this.butGrantRole.Text = "Grant";
            this.butGrantRole.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // butRevokeRole
            // 
            this.butRevokeRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butRevokeRole.BorderRadius = 7;
            this.butRevokeRole.BorderThickness = 3;
            this.butRevokeRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butRevokeRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butRevokeRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butRevokeRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butRevokeRole.FillColor = System.Drawing.Color.Red;
            this.butRevokeRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butRevokeRole.ForeColor = System.Drawing.Color.Black;
            this.butRevokeRole.Location = new System.Drawing.Point(615, 34);
            this.butRevokeRole.Name = "butRevokeRole";
            this.butRevokeRole.Size = new System.Drawing.Size(107, 37);
            this.butRevokeRole.TabIndex = 13;
            this.butRevokeRole.Text = "Revoke";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.White;
            this.guna2PictureBox1.Image = global::AdminApp.Properties.Resources.search_icon;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(1280, 35);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(39, 36);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 11;
            this.guna2PictureBox1.TabStop = false;
            // 
            // SystemRoleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.panelContent);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "SystemRoleControl";
            this.Size = new System.Drawing.Size(1084, 519);
            this.panelContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRoles;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROLE;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROLE_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PASSWORD_REQUIRED;
        private Guna.UI2.WinForms.Guna2Button butDelete;
        private Guna.UI2.WinForms.Guna2Button butAddRole;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2TextBox textSearch;
        private Guna.UI2.WinForms.Guna2Button butEdit;
        private Guna.UI2.WinForms.Guna2Button butGrantRole;
        private Guna.UI2.WinForms.Guna2Button butRevokeRole;
    }
}
