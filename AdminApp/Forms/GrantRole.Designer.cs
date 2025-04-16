namespace AdminApp.Forms
{
    partial class GrantRole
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
            this.butConfirmGrantRole = new Guna.UI2.WinForms.Guna2Button();
            this.butCancelGrantRole = new Guna.UI2.WinForms.Guna2Button();
            this.cbWithGrantOptionRole = new System.Windows.Forms.CheckBox();
            this.cmbColumnsRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelColumnsGrantRole = new System.Windows.Forms.Label();
            this.cmbPrivilegesGrantRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelPrivilegesGrantRole = new System.Windows.Forms.Label();
            this.cmbObjectGrantRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelObjectGrantRole = new System.Windows.Forms.Label();
            this.cmbObjectTypeGrantRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelObjectTypeGrantRole = new System.Windows.Forms.Label();
            this.lableRolenameGrant = new System.Windows.Forms.Label();
            this.tbRolenameGrant = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // butConfirmGrantRole
            // 
            this.butConfirmGrantRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butConfirmGrantRole.BorderRadius = 7;
            this.butConfirmGrantRole.BorderThickness = 3;
            this.butConfirmGrantRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butConfirmGrantRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butConfirmGrantRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butConfirmGrantRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butConfirmGrantRole.FillColor = System.Drawing.Color.LimeGreen;
            this.butConfirmGrantRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butConfirmGrantRole.ForeColor = System.Drawing.Color.Black;
            this.butConfirmGrantRole.Location = new System.Drawing.Point(220, 327);
            this.butConfirmGrantRole.Name = "butConfirmGrantRole";
            this.butConfirmGrantRole.Size = new System.Drawing.Size(107, 37);
            this.butConfirmGrantRole.TabIndex = 27;
            this.butConfirmGrantRole.Text = "Confirm";
            this.butConfirmGrantRole.Click += new System.EventHandler(this.butConfirmGrantUser_Click);
            // 
            // butCancelGrantRole
            // 
            this.butCancelGrantRole.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butCancelGrantRole.BorderRadius = 7;
            this.butCancelGrantRole.BorderThickness = 3;
            this.butCancelGrantRole.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butCancelGrantRole.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butCancelGrantRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butCancelGrantRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butCancelGrantRole.FillColor = System.Drawing.Color.Red;
            this.butCancelGrantRole.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancelGrantRole.ForeColor = System.Drawing.Color.Black;
            this.butCancelGrantRole.Location = new System.Drawing.Point(68, 327);
            this.butCancelGrantRole.Name = "butCancelGrantRole";
            this.butCancelGrantRole.Size = new System.Drawing.Size(107, 37);
            this.butCancelGrantRole.TabIndex = 26;
            this.butCancelGrantRole.Text = "Cancel";
            this.butCancelGrantRole.Click += new System.EventHandler(this.butCancelGrantUser_Click);
            // 
            // cbWithGrantOptionRole
            // 
            this.cbWithGrantOptionRole.AutoSize = true;
            this.cbWithGrantOptionRole.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbWithGrantOptionRole.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbWithGrantOptionRole.Location = new System.Drawing.Point(113, 289);
            this.cbWithGrantOptionRole.Name = "cbWithGrantOptionRole";
            this.cbWithGrantOptionRole.Size = new System.Drawing.Size(158, 21);
            this.cbWithGrantOptionRole.TabIndex = 25;
            this.cbWithGrantOptionRole.Text = "WITH GRANT OPTION";
            this.cbWithGrantOptionRole.UseVisualStyleBackColor = true;
            this.cbWithGrantOptionRole.CheckedChanged += new System.EventHandler(this.cbWithGrantOptionUser_CheckedChanged);
            // 
            // cmbColumnsRole
            // 
            this.cmbColumnsRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbColumnsRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbColumnsRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColumnsRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColumnsRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColumnsRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbColumnsRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbColumnsRole.ItemHeight = 30;
            this.cmbColumnsRole.Location = new System.Drawing.Point(176, 233);
            this.cmbColumnsRole.Name = "cmbColumnsRole";
            this.cmbColumnsRole.Size = new System.Drawing.Size(184, 36);
            this.cmbColumnsRole.TabIndex = 24;
            this.cmbColumnsRole.SelectedIndexChanged += new System.EventHandler(this.guna2ComboBox1_SelectedIndexChanged);
            // 
            // labelColumnsGrantRole
            // 
            this.labelColumnsGrantRole.AutoSize = true;
            this.labelColumnsGrantRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColumnsGrantRole.Location = new System.Drawing.Point(26, 236);
            this.labelColumnsGrantRole.Name = "labelColumnsGrantRole";
            this.labelColumnsGrantRole.Size = new System.Drawing.Size(109, 28);
            this.labelColumnsGrantRole.TabIndex = 23;
            this.labelColumnsGrantRole.Text = "COLUMNS";
            this.labelColumnsGrantRole.Click += new System.EventHandler(this.labelColumnsGrant_Click);
            // 
            // cmbPrivilegesGrantRole
            // 
            this.cmbPrivilegesGrantRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbPrivilegesGrantRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPrivilegesGrantRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrivilegesGrantRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPrivilegesGrantRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPrivilegesGrantRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPrivilegesGrantRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPrivilegesGrantRole.ItemHeight = 30;
            this.cmbPrivilegesGrantRole.Location = new System.Drawing.Point(176, 183);
            this.cmbPrivilegesGrantRole.Name = "cmbPrivilegesGrantRole";
            this.cmbPrivilegesGrantRole.Size = new System.Drawing.Size(184, 36);
            this.cmbPrivilegesGrantRole.TabIndex = 22;
            this.cmbPrivilegesGrantRole.SelectedIndexChanged += new System.EventHandler(this.cmbPrivilegesGrant_SelectedIndexChanged);
            // 
            // labelPrivilegesGrantRole
            // 
            this.labelPrivilegesGrantRole.AutoSize = true;
            this.labelPrivilegesGrantRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrivilegesGrantRole.Location = new System.Drawing.Point(25, 187);
            this.labelPrivilegesGrantRole.Name = "labelPrivilegesGrantRole";
            this.labelPrivilegesGrantRole.Size = new System.Drawing.Size(119, 28);
            this.labelPrivilegesGrantRole.TabIndex = 21;
            this.labelPrivilegesGrantRole.Text = "PRIVILEGES";
            this.labelPrivilegesGrantRole.Click += new System.EventHandler(this.labelPrivilegesGrant_Click);
            // 
            // cmbObjectGrantRole
            // 
            this.cmbObjectGrantRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbObjectGrantRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbObjectGrantRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObjectGrantRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectGrantRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectGrantRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbObjectGrantRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbObjectGrantRole.ItemHeight = 30;
            this.cmbObjectGrantRole.Location = new System.Drawing.Point(176, 129);
            this.cmbObjectGrantRole.Name = "cmbObjectGrantRole";
            this.cmbObjectGrantRole.Size = new System.Drawing.Size(184, 36);
            this.cmbObjectGrantRole.TabIndex = 20;
            this.cmbObjectGrantRole.SelectedIndexChanged += new System.EventHandler(this.cmbObjectGrant_SelectedIndexChanged);
            // 
            // labelObjectGrantRole
            // 
            this.labelObjectGrantRole.AutoSize = true;
            this.labelObjectGrantRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelObjectGrantRole.Location = new System.Drawing.Point(26, 130);
            this.labelObjectGrantRole.Name = "labelObjectGrantRole";
            this.labelObjectGrantRole.Size = new System.Drawing.Size(84, 28);
            this.labelObjectGrantRole.TabIndex = 19;
            this.labelObjectGrantRole.Text = "OBJECT";
            this.labelObjectGrantRole.Click += new System.EventHandler(this.labelObjectGrant_Click);
            // 
            // cmbObjectTypeGrantRole
            // 
            this.cmbObjectTypeGrantRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbObjectTypeGrantRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbObjectTypeGrantRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObjectTypeGrantRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectTypeGrantRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectTypeGrantRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbObjectTypeGrantRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbObjectTypeGrantRole.ItemHeight = 30;
            this.cmbObjectTypeGrantRole.Location = new System.Drawing.Point(176, 76);
            this.cmbObjectTypeGrantRole.Name = "cmbObjectTypeGrantRole";
            this.cmbObjectTypeGrantRole.Size = new System.Drawing.Size(184, 36);
            this.cmbObjectTypeGrantRole.TabIndex = 18;
            this.cmbObjectTypeGrantRole.SelectedIndexChanged += new System.EventHandler(this.cmbObjectTypeGrant_SelectedIndexChanged);
            // 
            // labelObjectTypeGrantRole
            // 
            this.labelObjectTypeGrantRole.AutoSize = true;
            this.labelObjectTypeGrantRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelObjectTypeGrantRole.Location = new System.Drawing.Point(25, 76);
            this.labelObjectTypeGrantRole.Name = "labelObjectTypeGrantRole";
            this.labelObjectTypeGrantRole.Size = new System.Drawing.Size(137, 28);
            this.labelObjectTypeGrantRole.TabIndex = 17;
            this.labelObjectTypeGrantRole.Text = "OBJECT TYPE";
            this.labelObjectTypeGrantRole.Click += new System.EventHandler(this.label1_Click);
            // 
            // lableRolenameGrant
            // 
            this.lableRolenameGrant.AutoSize = true;
            this.lableRolenameGrant.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lableRolenameGrant.Location = new System.Drawing.Point(26, 28);
            this.lableRolenameGrant.Name = "lableRolenameGrant";
            this.lableRolenameGrant.Size = new System.Drawing.Size(121, 28);
            this.lableRolenameGrant.TabIndex = 16;
            this.lableRolenameGrant.Text = "ROLENAME";
            this.lableRolenameGrant.Click += new System.EventHandler(this.lableUsernameGrant_Click);
            // 
            // tbRolenameGrant
            // 
            this.tbRolenameGrant.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbRolenameGrant.DefaultText = "";
            this.tbRolenameGrant.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbRolenameGrant.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbRolenameGrant.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbRolenameGrant.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbRolenameGrant.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbRolenameGrant.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRolenameGrant.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbRolenameGrant.Location = new System.Drawing.Point(176, 20);
            this.tbRolenameGrant.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.tbRolenameGrant.Name = "tbRolenameGrant";
            this.tbRolenameGrant.PlaceholderText = "";
            this.tbRolenameGrant.SelectedText = "";
            this.tbRolenameGrant.Size = new System.Drawing.Size(184, 36);
            this.tbRolenameGrant.TabIndex = 15;
            this.tbRolenameGrant.TextChanged += new System.EventHandler(this.tbUsernameGrant_TextChanged);
            // 
            // GrantRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(385, 385);
            this.Controls.Add(this.butConfirmGrantRole);
            this.Controls.Add(this.butCancelGrantRole);
            this.Controls.Add(this.cbWithGrantOptionRole);
            this.Controls.Add(this.cmbColumnsRole);
            this.Controls.Add(this.labelColumnsGrantRole);
            this.Controls.Add(this.cmbPrivilegesGrantRole);
            this.Controls.Add(this.labelPrivilegesGrantRole);
            this.Controls.Add(this.cmbObjectGrantRole);
            this.Controls.Add(this.labelObjectGrantRole);
            this.Controls.Add(this.cmbObjectTypeGrantRole);
            this.Controls.Add(this.labelObjectTypeGrantRole);
            this.Controls.Add(this.lableRolenameGrant);
            this.Controls.Add(this.tbRolenameGrant);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "GrantRole";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GrantRole";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button butConfirmGrantRole;
        private Guna.UI2.WinForms.Guna2Button butCancelGrantRole;
        private System.Windows.Forms.CheckBox cbWithGrantOptionRole;
        private Guna.UI2.WinForms.Guna2ComboBox cmbColumnsRole;
        private System.Windows.Forms.Label labelColumnsGrantRole;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPrivilegesGrantRole;
        private System.Windows.Forms.Label labelPrivilegesGrantRole;
        private Guna.UI2.WinForms.Guna2ComboBox cmbObjectGrantRole;
        private System.Windows.Forms.Label labelObjectGrantRole;
        private Guna.UI2.WinForms.Guna2ComboBox cmbObjectTypeGrantRole;
        private System.Windows.Forms.Label labelObjectTypeGrantRole;
        private System.Windows.Forms.Label lableRolenameGrant;
        private Guna.UI2.WinForms.Guna2TextBox tbRolenameGrant;
    }
}