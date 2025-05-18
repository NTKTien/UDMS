namespace AdminApp.Forms
{
    partial class EditRole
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
            this.butEdit = new Guna.UI2.WinForms.Guna2Button();
            this.tbPass = new Guna.UI2.WinForms.Guna2TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.tbRole = new Guna.UI2.WinForms.Guna2TextBox();
            this.labelRole = new System.Windows.Forms.Label();
            this.lableEditRole = new System.Windows.Forms.Label();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContent.Controls.Add(this.butExit);
            this.panelContent.Controls.Add(this.butEdit);
            this.panelContent.Controls.Add(this.tbPass);
            this.panelContent.Controls.Add(this.labelPass);
            this.panelContent.Controls.Add(this.tbRole);
            this.panelContent.Controls.Add(this.labelRole);
            this.panelContent.Controls.Add(this.lableEditRole);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(375, 367);
            this.panelContent.TabIndex = 1;
            // 
            // butEdit
            // 
            this.butEdit.AutoRoundedCorners = true;
            this.butEdit.BorderColor = System.Drawing.Color.White;
            this.butEdit.BorderThickness = 2;
            this.butEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butEdit.FillColor = System.Drawing.Color.LimeGreen;
            this.butEdit.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butEdit.ForeColor = System.Drawing.Color.Black;
            this.butEdit.Location = new System.Drawing.Point(123, 303);
            this.butEdit.Name = "butEdit";
            this.butEdit.Size = new System.Drawing.Size(116, 45);
            this.butEdit.TabIndex = 9;
            this.butEdit.Text = "Update";
            this.butEdit.Click += new System.EventHandler(this.butEdit_Click);
            // 
            // tbPass
            // 
            this.tbPass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPass.DefaultText = "";
            this.tbPass.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPass.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPass.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPass.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPass.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPass.ForeColor = System.Drawing.Color.Black;
            this.tbPass.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPass.Location = new System.Drawing.Point(50, 210);
            this.tbPass.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbPass.Name = "tbPass";
            this.tbPass.PlaceholderText = "";
            this.tbPass.SelectedText = "";
            this.tbPass.Size = new System.Drawing.Size(276, 60);
            this.tbPass.TabIndex = 7;
            this.tbPass.UseSystemPasswordChar = true;
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPass.Location = new System.Drawing.Point(45, 177);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(93, 28);
            this.labelPass.TabIndex = 5;
            this.labelPass.Text = "Password";
            // 
            // tbRole
            // 
            this.tbRole.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbRole.DefaultText = "";
            this.tbRole.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbRole.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbRole.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRole.ForeColor = System.Drawing.Color.Black;
            this.tbRole.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbRole.Location = new System.Drawing.Point(50, 100);
            this.tbRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbRole.Name = "tbRole";
            this.tbRole.PlaceholderText = "";
            this.tbRole.SelectedText = "";
            this.tbRole.Size = new System.Drawing.Size(276, 60);
            this.tbRole.TabIndex = 8;
            // 
            // labelRole
            // 
            this.labelRole.AutoSize = true;
            this.labelRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRole.Location = new System.Drawing.Point(45, 67);
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(50, 28);
            this.labelRole.TabIndex = 6;
            this.labelRole.Text = "Role";
            // 
            // lableEditRole
            // 
            this.lableEditRole.AutoSize = true;
            this.lableEditRole.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lableEditRole.Location = new System.Drawing.Point(4, 4);
            this.lableEditRole.Name = "lableEditRole";
            this.lableEditRole.Size = new System.Drawing.Size(104, 31);
            this.lableEditRole.TabIndex = 4;
            this.lableEditRole.Text = "Edit role";
            // 
            // butExit
            // 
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
            this.butExit.Location = new System.Drawing.Point(328, -1);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(46, 36);
            this.butExit.TabIndex = 10;
            this.butExit.Click += new System.EventHandler(this.butExit_Click);
            // 
            // EditRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(375, 367);
            this.Controls.Add(this.panelContent);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "EditRole";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EditRole";
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private Guna.UI2.WinForms.Guna2Button butExit;
        private Guna.UI2.WinForms.Guna2Button butEdit;
        private Guna.UI2.WinForms.Guna2TextBox tbPass;
        private System.Windows.Forms.Label labelPass;
        private Guna.UI2.WinForms.Guna2TextBox tbRole;
        private System.Windows.Forms.Label labelRole;
        private System.Windows.Forms.Label lableEditRole;
    }
}