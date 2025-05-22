namespace AdminApp.Forms.Internal.NVTCHC
{
    partial class updateEmployeeForm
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
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.butCancel = new Guna.UI2.WinForms.Guna2Button();
            this.butSave = new Guna.UI2.WinForms.Guna2Button();
            this.cmbUnit = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbGender = new Guna.UI2.WinForms.Guna2ComboBox();
            this.DateTimePickerBirth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.tbPhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbAllowance = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbSalary = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbEmployeeID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbPhone = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbUnit = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.butAllowance = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbSalary = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbGender = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbFullName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbEmployeeID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbBirth = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.logo.FillColor = System.Drawing.Color.Transparent;
            this.logo.Image = global::AdminApp.Properties.Resources.systemUser_icon;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(4, 2);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(39, 45);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 16;
            this.logo.TabStop = false;
            // 
            // butCancel
            // 
            this.butCancel.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butCancel.BorderRadius = 7;
            this.butCancel.BorderThickness = 3;
            this.butCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butCancel.FillColor = System.Drawing.Color.Red;
            this.butCancel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancel.ForeColor = System.Drawing.Color.Black;
            this.butCancel.Location = new System.Drawing.Point(367, 342);
            this.butCancel.Margin = new System.Windows.Forms.Padding(2);
            this.butCancel.Name = "butCancel";
            this.butCancel.Size = new System.Drawing.Size(96, 32);
            this.butCancel.TabIndex = 117;
            this.butCancel.Text = "Cancel";
            this.butCancel.Click += new System.EventHandler(this.butCancel_Click);
            // 
            // butSave
            // 
            this.butSave.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.butSave.BorderRadius = 7;
            this.butSave.BorderThickness = 3;
            this.butSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.butSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.butSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.butSave.FillColor = System.Drawing.Color.LimeGreen;
            this.butSave.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butSave.ForeColor = System.Drawing.Color.Black;
            this.butSave.Location = new System.Drawing.Point(255, 342);
            this.butSave.Margin = new System.Windows.Forms.Padding(2);
            this.butSave.Name = "butSave";
            this.butSave.Size = new System.Drawing.Size(96, 32);
            this.butSave.TabIndex = 116;
            this.butSave.Text = "Add";
            // 
            // cmbUnit
            // 
            this.cmbUnit.BackColor = System.Drawing.Color.Transparent;
            this.cmbUnit.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbUnit.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbUnit.ItemHeight = 30;
            this.cmbUnit.Location = new System.Drawing.Point(520, 206);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(161, 36);
            this.cmbUnit.TabIndex = 115;
            // 
            // cmbGender
            // 
            this.cmbGender.BackColor = System.Drawing.Color.Transparent;
            this.cmbGender.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbGender.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbGender.ItemHeight = 30;
            this.cmbGender.Location = new System.Drawing.Point(150, 203);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(178, 36);
            this.cmbGender.TabIndex = 114;
            // 
            // DateTimePickerBirth
            // 
            this.DateTimePickerBirth.Checked = true;
            this.DateTimePickerBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateTimePickerBirth.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.DateTimePickerBirth.Location = new System.Drawing.Point(150, 265);
            this.DateTimePickerBirth.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateTimePickerBirth.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateTimePickerBirth.Name = "DateTimePickerBirth";
            this.DateTimePickerBirth.Size = new System.Drawing.Size(178, 30);
            this.DateTimePickerBirth.TabIndex = 113;
            this.DateTimePickerBirth.Value = new System.DateTime(2025, 5, 21, 22, 20, 27, 234);
            // 
            // tbPhoneNumber
            // 
            this.tbPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPhoneNumber.DefaultText = "";
            this.tbPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPhoneNumber.Location = new System.Drawing.Point(520, 265);
            this.tbPhoneNumber.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbPhoneNumber.Name = "tbPhoneNumber";
            this.tbPhoneNumber.PlaceholderText = "";
            this.tbPhoneNumber.SelectedText = "";
            this.tbPhoneNumber.Size = new System.Drawing.Size(160, 30);
            this.tbPhoneNumber.TabIndex = 112;
            // 
            // tbAllowance
            // 
            this.tbAllowance.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbAllowance.DefaultText = "";
            this.tbAllowance.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbAllowance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbAllowance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbAllowance.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbAllowance.Enabled = false;
            this.tbAllowance.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAllowance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAllowance.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAllowance.Location = new System.Drawing.Point(520, 145);
            this.tbAllowance.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbAllowance.Name = "tbAllowance";
            this.tbAllowance.PlaceholderText = "";
            this.tbAllowance.SelectedText = "";
            this.tbAllowance.Size = new System.Drawing.Size(160, 30);
            this.tbAllowance.TabIndex = 111;
            // 
            // tbSalary
            // 
            this.tbSalary.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbSalary.DefaultText = "";
            this.tbSalary.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbSalary.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbSalary.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbSalary.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbSalary.Enabled = false;
            this.tbSalary.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSalary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbSalary.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSalary.Location = new System.Drawing.Point(520, 86);
            this.tbSalary.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbSalary.Name = "tbSalary";
            this.tbSalary.PlaceholderText = "";
            this.tbSalary.SelectedText = "";
            this.tbSalary.Size = new System.Drawing.Size(160, 30);
            this.tbSalary.TabIndex = 110;
            // 
            // tbFullName
            // 
            this.tbFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbFullName.DefaultText = "";
            this.tbFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbFullName.Enabled = false;
            this.tbFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFullName.Location = new System.Drawing.Point(150, 145);
            this.tbFullName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbFullName.Name = "tbFullName";
            this.tbFullName.PlaceholderText = "";
            this.tbFullName.SelectedText = "";
            this.tbFullName.Size = new System.Drawing.Size(178, 30);
            this.tbFullName.TabIndex = 109;
            // 
            // tbEmployeeID
            // 
            this.tbEmployeeID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbEmployeeID.DefaultText = "";
            this.tbEmployeeID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbEmployeeID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbEmployeeID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbEmployeeID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbEmployeeID.Enabled = false;
            this.tbEmployeeID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbEmployeeID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbEmployeeID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbEmployeeID.Location = new System.Drawing.Point(150, 86);
            this.tbEmployeeID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbEmployeeID.Name = "tbEmployeeID";
            this.tbEmployeeID.PlaceholderText = "";
            this.tbEmployeeID.SelectedText = "";
            this.tbEmployeeID.Size = new System.Drawing.Size(178, 30);
            this.tbEmployeeID.TabIndex = 108;
            // 
            // lbPhone
            // 
            this.lbPhone.AutoSize = false;
            this.lbPhone.BackColor = System.Drawing.Color.Transparent;
            this.lbPhone.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPhone.Location = new System.Drawing.Point(394, 270);
            this.lbPhone.Margin = new System.Windows.Forms.Padding(2);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(119, 24);
            this.lbPhone.TabIndex = 106;
            this.lbPhone.Text = "Phone Number";
            // 
            // lbUnit
            // 
            this.lbUnit.AutoSize = false;
            this.lbUnit.BackColor = System.Drawing.Color.Transparent;
            this.lbUnit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUnit.Location = new System.Drawing.Point(394, 206);
            this.lbUnit.Margin = new System.Windows.Forms.Padding(2);
            this.lbUnit.Name = "lbUnit";
            this.lbUnit.Size = new System.Drawing.Size(62, 24);
            this.lbUnit.TabIndex = 105;
            this.lbUnit.Text = "Unit";
            // 
            // butAllowance
            // 
            this.butAllowance.AutoSize = false;
            this.butAllowance.BackColor = System.Drawing.Color.Transparent;
            this.butAllowance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAllowance.Location = new System.Drawing.Point(394, 147);
            this.butAllowance.Margin = new System.Windows.Forms.Padding(2);
            this.butAllowance.Name = "butAllowance";
            this.butAllowance.Size = new System.Drawing.Size(101, 24);
            this.butAllowance.TabIndex = 104;
            this.butAllowance.Text = "Allowance";
            // 
            // lbSalary
            // 
            this.lbSalary.AutoSize = false;
            this.lbSalary.BackColor = System.Drawing.Color.Transparent;
            this.lbSalary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSalary.Location = new System.Drawing.Point(394, 88);
            this.lbSalary.Margin = new System.Windows.Forms.Padding(2);
            this.lbSalary.Name = "lbSalary";
            this.lbSalary.Size = new System.Drawing.Size(57, 24);
            this.lbSalary.TabIndex = 103;
            this.lbSalary.Text = "Salary";
            // 
            // lbGender
            // 
            this.lbGender.AutoSize = false;
            this.lbGender.BackColor = System.Drawing.Color.Transparent;
            this.lbGender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGender.Location = new System.Drawing.Point(35, 206);
            this.lbGender.Margin = new System.Windows.Forms.Padding(2);
            this.lbGender.Name = "lbGender";
            this.lbGender.Size = new System.Drawing.Size(57, 24);
            this.lbGender.TabIndex = 101;
            this.lbGender.Text = "Gender";
            // 
            // lbFullName
            // 
            this.lbFullName.AutoSize = false;
            this.lbFullName.BackColor = System.Drawing.Color.Transparent;
            this.lbFullName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFullName.Location = new System.Drawing.Point(35, 147);
            this.lbFullName.Margin = new System.Windows.Forms.Padding(2);
            this.lbFullName.Name = "lbFullName";
            this.lbFullName.Size = new System.Drawing.Size(102, 24);
            this.lbFullName.TabIndex = 107;
            this.lbFullName.Text = "Full Name";
            // 
            // lbEmployeeID
            // 
            this.lbEmployeeID.AutoSize = false;
            this.lbEmployeeID.BackColor = System.Drawing.Color.Transparent;
            this.lbEmployeeID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEmployeeID.Location = new System.Drawing.Point(35, 88);
            this.lbEmployeeID.Margin = new System.Windows.Forms.Padding(2);
            this.lbEmployeeID.Name = "lbEmployeeID";
            this.lbEmployeeID.Size = new System.Drawing.Size(102, 24);
            this.lbEmployeeID.TabIndex = 100;
            this.lbEmployeeID.Text = "EmployeeID";
            // 
            // lbBirth
            // 
            this.lbBirth.AutoSize = false;
            this.lbBirth.BackColor = System.Drawing.Color.Transparent;
            this.lbBirth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBirth.Location = new System.Drawing.Point(35, 270);
            this.lbBirth.Margin = new System.Windows.Forms.Padding(2);
            this.lbBirth.Name = "lbBirth";
            this.lbBirth.Size = new System.Drawing.Size(102, 24);
            this.lbBirth.TabIndex = 102;
            this.lbBirth.Text = "Date of Birth";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Controls.Add(this.logo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(718, 51);
            this.panelHeader.TabIndex = 99;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(50, 13);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(170, 27);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "UPDATE EMPLOYEE";
            // 
            // panelMain
            // 
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.butCancel);
            this.panelMain.Controls.Add(this.butSave);
            this.panelMain.Controls.Add(this.cmbUnit);
            this.panelMain.Controls.Add(this.cmbGender);
            this.panelMain.Controls.Add(this.DateTimePickerBirth);
            this.panelMain.Controls.Add(this.tbPhoneNumber);
            this.panelMain.Controls.Add(this.tbAllowance);
            this.panelMain.Controls.Add(this.tbSalary);
            this.panelMain.Controls.Add(this.tbFullName);
            this.panelMain.Controls.Add(this.tbEmployeeID);
            this.panelMain.Controls.Add(this.lbPhone);
            this.panelMain.Controls.Add(this.lbUnit);
            this.panelMain.Controls.Add(this.butAllowance);
            this.panelMain.Controls.Add(this.lbSalary);
            this.panelMain.Controls.Add(this.lbGender);
            this.panelMain.Controls.Add(this.lbFullName);
            this.panelMain.Controls.Add(this.lbEmployeeID);
            this.panelMain.Controls.Add(this.lbBirth);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(720, 386);
            this.panelMain.TabIndex = 1;
            // 
            // updateEmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(720, 386);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "updateEmployeeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "addEmployeeForm";
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2Button butCancel;
        private Guna.UI2.WinForms.Guna2Button butSave;
        private Guna.UI2.WinForms.Guna2ComboBox cmbUnit;
        private Guna.UI2.WinForms.Guna2ComboBox cmbGender;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePickerBirth;
        private Guna.UI2.WinForms.Guna2TextBox tbPhoneNumber;
        private Guna.UI2.WinForms.Guna2TextBox tbAllowance;
        private Guna.UI2.WinForms.Guna2TextBox tbSalary;
        private Guna.UI2.WinForms.Guna2TextBox tbFullName;
        private Guna.UI2.WinForms.Guna2TextBox tbEmployeeID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbPhone;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbUnit;
        private Guna.UI2.WinForms.Guna2HtmlLabel butAllowance;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbSalary;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbGender;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbFullName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbEmployeeID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbBirth;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Panel panelMain;
    }
}