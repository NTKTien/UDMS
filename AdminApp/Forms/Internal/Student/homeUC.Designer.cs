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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelRole = new System.Windows.Forms.Label();
            this.textLoginDate = new Guna.UI2.WinForms.Guna2TextBox();
            this.textRole = new Guna.UI2.WinForms.Guna2TextBox();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.labelLoginDate = new System.Windows.Forms.Label();
            this.textFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.butNotify = new Guna.UI2.WinForms.Guna2Button();
            this.homeImg = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.homeImg)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.4088F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.39623F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.490566F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.36478F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.19497F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.83019F));
            this.tableLayoutPanel1.Controls.Add(this.labelRole, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.textLoginDate, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.textRole, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelWelcome, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelLoginDate, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.textFullName, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(154, 15);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(795, 46);
            this.tableLayoutPanel1.TabIndex = 37;
            // 
            // labelRole
            // 
            this.labelRole.BackColor = System.Drawing.Color.Transparent;
            this.labelRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRole.Location = new System.Drawing.Point(272, 0);
            this.labelRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(59, 46);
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
            this.textLoginDate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textLoginDate.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textLoginDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textLoginDate.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textLoginDate.Location = new System.Drawing.Point(574, 5);
            this.textLoginDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textLoginDate.Name = "textLoginDate";
            this.textLoginDate.PlaceholderText = "";
            this.textLoginDate.ReadOnly = true;
            this.textLoginDate.SelectedText = "";
            this.textLoginDate.Size = new System.Drawing.Size(217, 36);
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
            this.textRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textRole.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textRole.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textRole.Location = new System.Drawing.Point(339, 5);
            this.textRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textRole.Name = "textRole";
            this.textRole.PlaceholderText = "";
            this.textRole.ReadOnly = true;
            this.textRole.SelectedText = "";
            this.textRole.Size = new System.Drawing.Size(98, 36);
            this.textRole.TabIndex = 34;
            this.textRole.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelWelcome
            // 
            this.labelWelcome.BackColor = System.Drawing.Color.Transparent;
            this.labelWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWelcome.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelWelcome.Location = new System.Drawing.Point(4, 0);
            this.labelWelcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(114, 46);
            this.labelWelcome.TabIndex = 32;
            this.labelWelcome.Text = "Wellcome: ";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelLoginDate
            // 
            this.labelLoginDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLoginDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoginDate.Location = new System.Drawing.Point(445, 0);
            this.labelLoginDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelLoginDate.Name = "labelLoginDate";
            this.labelLoginDate.Size = new System.Drawing.Size(121, 46);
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
            this.textFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textFullName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textFullName.Location = new System.Drawing.Point(126, 5);
            this.textFullName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textFullName.Name = "textFullName";
            this.textFullName.PlaceholderText = "";
            this.textFullName.ReadOnly = true;
            this.textFullName.SelectedText = "";
            this.textFullName.Size = new System.Drawing.Size(138, 36);
            this.textFullName.TabIndex = 35;
            this.textFullName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // butNotify
            // 
            this.butNotify.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butNotify.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butNotify.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butNotify.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butNotify.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butNotify.FillColor = System.Drawing.Color.MediumBlue;
            this.butNotify.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.butNotify.ForeColor = System.Drawing.Color.Black;
            this.butNotify.Image = global::AdminApp.Properties.Resources.icon_notify;
            this.butNotify.ImageSize = new System.Drawing.Size(40, 40);
            this.butNotify.Location = new System.Drawing.Point(1031, 19);
            this.butNotify.Margin = new System.Windows.Forms.Padding(2);
            this.butNotify.Name = "butNotify";
            this.butNotify.Size = new System.Drawing.Size(60, 40);
            this.butNotify.TabIndex = 117;
            this.butNotify.Click += new System.EventHandler(this.butNotify_Click);
            // 
            // homeImg
            // 
            this.homeImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homeImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.homeImg.Image = global::AdminApp.Properties.Resources.HomePagePH2;
            this.homeImg.Location = new System.Drawing.Point(0, 0);
            this.homeImg.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.homeImg.Name = "homeImg";
            this.homeImg.Size = new System.Drawing.Size(1119, 680);
            this.homeImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.homeImg.TabIndex = 1;
            this.homeImg.TabStop = false;
            // 
            // homeUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.Controls.Add(this.butNotify);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.homeImg);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "homeUC";
            this.Size = new System.Drawing.Size(1119, 680);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.homeImg)).EndInit();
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
        private Guna.UI2.WinForms.Guna2Button butNotify;
    }
}
