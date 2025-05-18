namespace AdminApp.Forms
{
    partial class Revoke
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
            this.guna2ColorTransition1 = new Guna.UI2.WinForms.Guna2ColorTransition(this.components);
            this.guna2ColorTransition2 = new Guna.UI2.WinForms.Guna2ColorTransition(this.components);
            this.typeShow = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.currentUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.privilegesType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.butExit = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // guna2ColorTransition1
            // 
            this.guna2ColorTransition1.ColorArray = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Blue,
        System.Drawing.Color.Orange};
            // 
            // guna2ColorTransition2
            // 
            this.guna2ColorTransition2.ColorArray = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Blue,
        System.Drawing.Color.Orange};
            this.guna2ColorTransition2.EndColor = System.Drawing.SystemColors.ButtonFace;
            // 
            // typeShow
            // 
            this.typeShow.BackColor = System.Drawing.Color.Transparent;
            this.typeShow.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.typeShow.Location = new System.Drawing.Point(42, 24);
            this.typeShow.Name = "typeShow";
            this.typeShow.Size = new System.Drawing.Size(95, 23);
            this.typeShow.TabIndex = 0;
            this.typeShow.Text = "USERNAME:";
            // 
            // currentUsername
            // 
            this.currentUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.currentUsername.DefaultText = "";
            this.currentUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.currentUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.currentUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.currentUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.currentUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.currentUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.currentUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.currentUsername.Location = new System.Drawing.Point(143, 16);
            this.currentUsername.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.currentUsername.Name = "currentUsername";
            this.currentUsername.PlaceholderText = "";
            this.currentUsername.SelectedText = "";
            this.currentUsername.Size = new System.Drawing.Size(163, 36);
            this.currentUsername.TabIndex = 1;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(75, 39);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(3, 2);
            this.guna2HtmlLabel2.TabIndex = 3;
            this.guna2HtmlLabel2.Text = null;
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(396, 29);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(127, 23);
            this.guna2HtmlLabel3.TabIndex = 4;
            this.guna2HtmlLabel3.Text = "PRIVILEGE TYPE:";
            // 
            // privilegesType
            // 
            this.privilegesType.BackColor = System.Drawing.Color.Transparent;
            this.privilegesType.BorderRadius = 1;
            this.privilegesType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.privilegesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.privilegesType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.privilegesType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.privilegesType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.privilegesType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.privilegesType.ItemHeight = 30;
            this.privilegesType.Location = new System.Drawing.Point(529, 16);
            this.privilegesType.Name = "privilegesType";
            this.privilegesType.Size = new System.Drawing.Size(168, 36);
            this.privilegesType.TabIndex = 5;
            this.privilegesType.SelectedIndexChanged += new System.EventHandler(this.privilegesType_SelectedIndexChanged);
            // 
            // panelContent
            // 
            this.panelContent.Location = new System.Drawing.Point(11, 75);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(825, 342);
            this.panelContent.TabIndex = 6;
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
            this.butExit.Location = new System.Drawing.Point(801, 7);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(46, 36);
            this.butExit.TabIndex = 11;
            this.butExit.Click += new System.EventHandler(this.butExit_Click_1);
            // 
            // Revoke
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(847, 429);
            this.Controls.Add(this.butExit);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.privilegesType);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.currentUsername);
            this.Controls.Add(this.typeShow);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Revoke";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ColorTransition guna2ColorTransition1;
        private Guna.UI2.WinForms.Guna2ColorTransition guna2ColorTransition2;
        private Guna.UI2.WinForms.Guna2HtmlLabel typeShow;
        private Guna.UI2.WinForms.Guna2TextBox currentUsername;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2ComboBox privilegesType;
        private System.Windows.Forms.Panel panelContent;
        private Guna.UI2.WinForms.Guna2Button butExit;
    }
}