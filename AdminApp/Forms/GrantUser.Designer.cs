namespace AdminApp.Forms
{
    partial class GrantUser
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
            this.panelContentGrantUser = new System.Windows.Forms.Panel();
            this.butConfirmGrantUser = new Guna.UI2.WinForms.Guna2Button();
            this.butCancelGrantUser = new Guna.UI2.WinForms.Guna2Button();
            this.cbWithGrantOptionUser = new System.Windows.Forms.CheckBox();
            this.cmbColumnsGrantUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelColumnsGrantUser = new System.Windows.Forms.Label();
            this.cmbPrivilegesGrantUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelPrivilegesGrantUser = new System.Windows.Forms.Label();
            this.cmbObjectGrantUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelObjectGrantUser = new System.Windows.Forms.Label();
            this.cmbObjectTypeGrantUser = new Guna.UI2.WinForms.Guna2ComboBox();
            this.labelObjectTypeUser = new System.Windows.Forms.Label();
            this.lableUsernameGrant = new System.Windows.Forms.Label();
            this.tbUsernameGrant = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelContentGrantUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContentGrantUser
            // 
            this.panelContentGrantUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContentGrantUser.Controls.Add(this.butConfirmGrantUser);
            this.panelContentGrantUser.Controls.Add(this.butCancelGrantUser);
            this.panelContentGrantUser.Controls.Add(this.cbWithGrantOptionUser);
            this.panelContentGrantUser.Controls.Add(this.cmbColumnsGrantUser);
            this.panelContentGrantUser.Controls.Add(this.labelColumnsGrantUser);
            this.panelContentGrantUser.Controls.Add(this.cmbPrivilegesGrantUser);
            this.panelContentGrantUser.Controls.Add(this.labelPrivilegesGrantUser);
            this.panelContentGrantUser.Controls.Add(this.cmbObjectGrantUser);
            this.panelContentGrantUser.Controls.Add(this.labelObjectGrantUser);
            this.panelContentGrantUser.Controls.Add(this.cmbObjectTypeGrantUser);
            this.panelContentGrantUser.Controls.Add(this.labelObjectTypeUser);
            this.panelContentGrantUser.Controls.Add(this.lableUsernameGrant);
            this.panelContentGrantUser.Controls.Add(this.tbUsernameGrant);
            this.panelContentGrantUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentGrantUser.Location = new System.Drawing.Point(0, 0);
            this.panelContentGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelContentGrantUser.Name = "panelContentGrantUser";
            this.panelContentGrantUser.Size = new System.Drawing.Size(308, 308);
            this.panelContentGrantUser.TabIndex = 0;
            // 
            // butConfirmGrantUser
            // 
            this.butConfirmGrantUser.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butConfirmGrantUser.BorderRadius = 7;
            this.butConfirmGrantUser.BorderThickness = 3;
            this.butConfirmGrantUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butConfirmGrantUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butConfirmGrantUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butConfirmGrantUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butConfirmGrantUser.FillColor = System.Drawing.Color.LimeGreen;
            this.butConfirmGrantUser.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butConfirmGrantUser.ForeColor = System.Drawing.Color.Black;
            this.butConfirmGrantUser.Location = new System.Drawing.Point(176, 262);
            this.butConfirmGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butConfirmGrantUser.Name = "butConfirmGrantUser";
            this.butConfirmGrantUser.Size = new System.Drawing.Size(86, 30);
            this.butConfirmGrantUser.TabIndex = 40;
            this.butConfirmGrantUser.Text = "Confirm";
            // 
            // butCancelGrantUser
            // 
            this.butCancelGrantUser.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butCancelGrantUser.BorderRadius = 7;
            this.butCancelGrantUser.BorderThickness = 3;
            this.butCancelGrantUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butCancelGrantUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butCancelGrantUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butCancelGrantUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butCancelGrantUser.FillColor = System.Drawing.Color.Red;
            this.butCancelGrantUser.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancelGrantUser.ForeColor = System.Drawing.Color.Black;
            this.butCancelGrantUser.Location = new System.Drawing.Point(54, 262);
            this.butCancelGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butCancelGrantUser.Name = "butCancelGrantUser";
            this.butCancelGrantUser.Size = new System.Drawing.Size(86, 30);
            this.butCancelGrantUser.TabIndex = 39;
            this.butCancelGrantUser.Text = "Cancel";
            this.butCancelGrantUser.Click += new System.EventHandler(this.butCancelGrantUser_Click);
            // 
            // cbWithGrantOptionUser
            // 
            this.cbWithGrantOptionUser.AutoSize = true;
            this.cbWithGrantOptionUser.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbWithGrantOptionUser.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbWithGrantOptionUser.Location = new System.Drawing.Point(90, 231);
            this.cbWithGrantOptionUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbWithGrantOptionUser.Name = "cbWithGrantOptionUser";
            this.cbWithGrantOptionUser.Size = new System.Drawing.Size(134, 17);
            this.cbWithGrantOptionUser.TabIndex = 38;
            this.cbWithGrantOptionUser.Text = "WITH GRANT OPTION";
            this.cbWithGrantOptionUser.UseVisualStyleBackColor = true;
            // 
            // cmbColumnsGrantUser
            // 
            this.cmbColumnsGrantUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbColumnsGrantUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbColumnsGrantUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColumnsGrantUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColumnsGrantUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbColumnsGrantUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbColumnsGrantUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbColumnsGrantUser.ItemHeight = 30;
            this.cmbColumnsGrantUser.Location = new System.Drawing.Point(141, 186);
            this.cmbColumnsGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbColumnsGrantUser.Name = "cmbColumnsGrantUser";
            this.cmbColumnsGrantUser.Size = new System.Drawing.Size(148, 36);
            this.cmbColumnsGrantUser.TabIndex = 37;
            // 
            // labelColumnsGrantUser
            // 
            this.labelColumnsGrantUser.AutoSize = true;
            this.labelColumnsGrantUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColumnsGrantUser.Location = new System.Drawing.Point(21, 189);
            this.labelColumnsGrantUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelColumnsGrantUser.Name = "labelColumnsGrantUser";
            this.labelColumnsGrantUser.Size = new System.Drawing.Size(89, 21);
            this.labelColumnsGrantUser.TabIndex = 36;
            this.labelColumnsGrantUser.Text = "COLUMNS";
            // 
            // cmbPrivilegesGrantUser
            // 
            this.cmbPrivilegesGrantUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbPrivilegesGrantUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPrivilegesGrantUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrivilegesGrantUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPrivilegesGrantUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPrivilegesGrantUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPrivilegesGrantUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPrivilegesGrantUser.ItemHeight = 30;
            this.cmbPrivilegesGrantUser.Location = new System.Drawing.Point(141, 146);
            this.cmbPrivilegesGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPrivilegesGrantUser.Name = "cmbPrivilegesGrantUser";
            this.cmbPrivilegesGrantUser.Size = new System.Drawing.Size(148, 36);
            this.cmbPrivilegesGrantUser.TabIndex = 35;
            // 
            // labelPrivilegesGrantUser
            // 
            this.labelPrivilegesGrantUser.AutoSize = true;
            this.labelPrivilegesGrantUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrivilegesGrantUser.Location = new System.Drawing.Point(20, 150);
            this.labelPrivilegesGrantUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrivilegesGrantUser.Name = "labelPrivilegesGrantUser";
            this.labelPrivilegesGrantUser.Size = new System.Drawing.Size(97, 21);
            this.labelPrivilegesGrantUser.TabIndex = 34;
            this.labelPrivilegesGrantUser.Text = "PRIVILEGES";
            // 
            // cmbObjectGrantUser
            // 
            this.cmbObjectGrantUser.AllowDrop = true;
            this.cmbObjectGrantUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbObjectGrantUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbObjectGrantUser.DropDownHeight = 150;
            this.cmbObjectGrantUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObjectGrantUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectGrantUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectGrantUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbObjectGrantUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbObjectGrantUser.IntegralHeight = false;
            this.cmbObjectGrantUser.ItemHeight = 30;
            this.cmbObjectGrantUser.Location = new System.Drawing.Point(141, 103);
            this.cmbObjectGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbObjectGrantUser.Name = "cmbObjectGrantUser";
            this.cmbObjectGrantUser.Size = new System.Drawing.Size(148, 36);
            this.cmbObjectGrantUser.Sorted = true;
            this.cmbObjectGrantUser.TabIndex = 33;
            // 
            // labelObjectGrantUser
            // 
            this.labelObjectGrantUser.AutoSize = true;
            this.labelObjectGrantUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelObjectGrantUser.Location = new System.Drawing.Point(21, 104);
            this.labelObjectGrantUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelObjectGrantUser.Name = "labelObjectGrantUser";
            this.labelObjectGrantUser.Size = new System.Drawing.Size(67, 21);
            this.labelObjectGrantUser.TabIndex = 32;
            this.labelObjectGrantUser.Text = "OBJECT";
            // 
            // cmbObjectTypeGrantUser
            // 
            this.cmbObjectTypeGrantUser.BackColor = System.Drawing.Color.Transparent;
            this.cmbObjectTypeGrantUser.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbObjectTypeGrantUser.DropDownHeight = 150;
            this.cmbObjectTypeGrantUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObjectTypeGrantUser.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectTypeGrantUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObjectTypeGrantUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbObjectTypeGrantUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbObjectTypeGrantUser.IntegralHeight = false;
            this.cmbObjectTypeGrantUser.ItemHeight = 30;
            this.cmbObjectTypeGrantUser.Location = new System.Drawing.Point(141, 61);
            this.cmbObjectTypeGrantUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbObjectTypeGrantUser.Name = "cmbObjectTypeGrantUser";
            this.cmbObjectTypeGrantUser.Size = new System.Drawing.Size(148, 36);
            this.cmbObjectTypeGrantUser.Sorted = true;
            this.cmbObjectTypeGrantUser.TabIndex = 33;
            this.cmbObjectTypeGrantUser.SelectedIndexChanged += new System.EventHandler(this.cmbObjectTypeGrantUser_SelectedIndexChanged);
            // 
            // labelObjectTypeUser
            // 
            this.labelObjectTypeUser.AutoSize = true;
            this.labelObjectTypeUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelObjectTypeUser.Location = new System.Drawing.Point(20, 61);
            this.labelObjectTypeUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelObjectTypeUser.Name = "labelObjectTypeUser";
            this.labelObjectTypeUser.Size = new System.Drawing.Size(109, 21);
            this.labelObjectTypeUser.TabIndex = 30;
            this.labelObjectTypeUser.Text = "OBJECT TYPE";
            // 
            // lableUsernameGrant
            // 
            this.lableUsernameGrant.AutoSize = true;
            this.lableUsernameGrant.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lableUsernameGrant.Location = new System.Drawing.Point(21, 22);
            this.lableUsernameGrant.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lableUsernameGrant.Name = "lableUsernameGrant";
            this.lableUsernameGrant.Size = new System.Drawing.Size(98, 21);
            this.lableUsernameGrant.TabIndex = 29;
            this.lableUsernameGrant.Text = "USERNAME";
            // 
            // tbUsernameGrant
            // 
            this.tbUsernameGrant.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbUsernameGrant.DefaultText = "";
            this.tbUsernameGrant.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbUsernameGrant.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbUsernameGrant.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbUsernameGrant.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbUsernameGrant.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbUsernameGrant.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUsernameGrant.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbUsernameGrant.Location = new System.Drawing.Point(141, 16);
            this.tbUsernameGrant.Margin = new System.Windows.Forms.Padding(2, 5, 2, 5);
            this.tbUsernameGrant.Name = "tbUsernameGrant";
            this.tbUsernameGrant.PlaceholderText = "";
            this.tbUsernameGrant.ReadOnly = true;
            this.tbUsernameGrant.SelectedText = "";
            this.tbUsernameGrant.Size = new System.Drawing.Size(147, 29);
            this.tbUsernameGrant.TabIndex = 28;
            // 
            // GrantUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(308, 308);
            this.Controls.Add(this.panelContentGrantUser);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "GrantUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GrantUser";
            this.panelContentGrantUser.ResumeLayout(false);
            this.panelContentGrantUser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContentGrantUser;
        private Guna.UI2.WinForms.Guna2Button butConfirmGrantUser;
        private Guna.UI2.WinForms.Guna2Button butCancelGrantUser;
        private System.Windows.Forms.CheckBox cbWithGrantOptionUser;
        private Guna.UI2.WinForms.Guna2ComboBox cmbColumnsGrantUser;
        private System.Windows.Forms.Label labelColumnsGrantUser;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPrivilegesGrantUser;
        private System.Windows.Forms.Label labelPrivilegesGrantUser;
        private Guna.UI2.WinForms.Guna2ComboBox cmbObjectGrantUser;
        private System.Windows.Forms.Label labelObjectGrantUser;
        private Guna.UI2.WinForms.Guna2ComboBox cmbObjectTypeGrantUser;
        private System.Windows.Forms.Label labelObjectTypeUser;
        private System.Windows.Forms.Label lableUsernameGrant;
        private Guna.UI2.WinForms.Guna2TextBox tbUsernameGrant;
    }
}