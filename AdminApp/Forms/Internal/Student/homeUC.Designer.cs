namespace AdminApp.Forms.Internal
{
    partial class homeUC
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
            this.homeImg = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelRole = new System.Windows.Forms.Label();
            this.textLoginDate = new Guna.UI2.WinForms.Guna2TextBox();
            this.textRole = new Guna.UI2.WinForms.Guna2TextBox();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.labelLoginDate = new System.Windows.Forms.Label();
            this.textFullName = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.homeImg)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // homeImg
            // 
            this.homeImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homeImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.homeImg.Image = global::AdminApp.Properties.Resources.HomePagePH2;
            this.homeImg.Location = new System.Drawing.Point(0, 0);
            this.homeImg.Name = "homeImg";
            this.homeImg.Size = new System.Drawing.Size(895, 544);
            this.homeImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.homeImg.TabIndex = 1;
            this.homeImg.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.53291F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.33547F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.11236F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.42138F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.50943F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.83019F));
            this.tableLayoutPanel1.Controls.Add(this.labelRole, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.textLoginDate, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.textRole, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelWelcome, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelLoginDate, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.textFullName, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(123, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(636, 37);
            this.tableLayoutPanel1.TabIndex = 37;
            // 
            // labelRole
            // 
            this.labelRole.BackColor = System.Drawing.Color.Transparent;
            this.labelRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRole.Location = new System.Drawing.Point(216, 0);
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(57, 37);
            this.labelRole.TabIndex = 31;
            this.labelRole.Text = "Role: ";
            this.labelRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textLoginDate
            // 
            this.textLoginDate.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textLoginDate.DefaultText = "";
            this.textLoginDate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textLoginDate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textLoginDate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textLoginDate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textLoginDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLoginDate.Enabled = false;
            this.textLoginDate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textLoginDate.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textLoginDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textLoginDate.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textLoginDate.Location = new System.Drawing.Point(461, 4);
            this.textLoginDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textLoginDate.Name = "textLoginDate";
            this.textLoginDate.PlaceholderText = "";
            this.textLoginDate.ReadOnly = true;
            this.textLoginDate.SelectedText = "";
            this.textLoginDate.Size = new System.Drawing.Size(172, 29);
            this.textLoginDate.TabIndex = 33;
            this.textLoginDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textRole
            // 
            this.textRole.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textRole.DefaultText = "";
            this.textRole.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textRole.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textRole.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textRole.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textRole.Enabled = false;
            this.textRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textRole.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textRole.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textRole.Location = new System.Drawing.Point(279, 4);
            this.textRole.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textRole.Name = "textRole";
            this.textRole.PlaceholderText = "";
            this.textRole.ReadOnly = true;
            this.textRole.SelectedText = "";
            this.textRole.Size = new System.Drawing.Size(72, 29);
            this.textRole.TabIndex = 34;
            this.textRole.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.Transparent;
            this.labelWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWelcome.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelWelcome.Location = new System.Drawing.Point(3, 0);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(98, 37);
            this.labelWelcome.TabIndex = 32;
            this.labelWelcome.Text = "Wellcome: ";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelLoginDate
            // 
            this.labelLoginDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLoginDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoginDate.Location = new System.Drawing.Point(357, 0);
            this.labelLoginDate.Name = "labelLoginDate";
            this.labelLoginDate.Size = new System.Drawing.Size(98, 37);
            this.labelLoginDate.TabIndex = 30;
            this.labelLoginDate.Text = "Login Date: ";
            this.labelLoginDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textFullName
            // 
            this.textFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textFullName.DefaultText = "";
            this.textFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textFullName.Enabled = false;
            this.textFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textFullName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textFullName.Location = new System.Drawing.Point(107, 4);
            this.textFullName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textFullName.Name = "textFullName";
            this.textFullName.PlaceholderText = "";
            this.textFullName.ReadOnly = true;
            this.textFullName.SelectedText = "";
            this.textFullName.Size = new System.Drawing.Size(103, 29);
            this.textFullName.TabIndex = 35;
            this.textFullName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // homeUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.homeImg);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "homeUC";
            this.Size = new System.Drawing.Size(895, 544);
            ((System.ComponentModel.ISupportInitialize)(this.homeImg)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox homeImg;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelRole;
        private Guna.UI2.WinForms.Guna2TextBox textLoginDate;
        private Guna.UI2.WinForms.Guna2TextBox textRole;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Label labelLoginDate;
        private Guna.UI2.WinForms.Guna2TextBox textFullName;
    }
}
