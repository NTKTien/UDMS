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
            this.cmbDepartment = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbGender = new Guna.UI2.WinForms.Guna2ComboBox();
            this.DateTimePickerBirth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.tbPhoneNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbAllowance = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbSalary = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbEmpID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbPhone = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbDepartment = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.butAllowance = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbSalary = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbGender = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbFullName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbRole = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbBirth = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.cmbRole = new Guna.UI2.WinForms.Guna2ComboBox();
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
            this.logo.Location = new System.Drawing.Point(5, 2);
            this.logo.Margin = new System.Windows.Forms.Padding(4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(49, 56);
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
            this.butCancel.Location = new System.Drawing.Point(459, 428);
            this.butCancel.Margin = new System.Windows.Forms.Padding(2);
            this.butCancel.Name = "butCancel";
            this.butCancel.Size = new System.Drawing.Size(120, 40);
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
            this.butSave.Location = new System.Drawing.Point(319, 428);
            this.butSave.Margin = new System.Windows.Forms.Padding(2);
            this.butSave.Name = "butSave";
            this.butSave.Size = new System.Drawing.Size(120, 40);
            this.butSave.TabIndex = 116;
            this.butSave.Text = "Save";
            this.butSave.Click += new System.EventHandler(this.butSave_Click);
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.BackColor = System.Drawing.Color.Transparent;
            this.cmbDepartment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDepartment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbDepartment.ItemHeight = 30;
            this.cmbDepartment.Location = new System.Drawing.Point(650, 258);
            this.cmbDepartment.Margin = new System.Windows.Forms.Padding(4);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(200, 36);
            this.cmbDepartment.TabIndex = 115;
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
            this.cmbGender.Location = new System.Drawing.Point(188, 254);
            this.cmbGender.Margin = new System.Windows.Forms.Padding(4);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(222, 36);
            this.cmbGender.TabIndex = 114;
            // 
            // DateTimePickerBirth
            // 
            this.DateTimePickerBirth.Checked = true;
            this.DateTimePickerBirth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateTimePickerBirth.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.DateTimePickerBirth.Location = new System.Drawing.Point(188, 331);
            this.DateTimePickerBirth.Margin = new System.Windows.Forms.Padding(4);
            this.DateTimePickerBirth.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateTimePickerBirth.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateTimePickerBirth.Name = "DateTimePickerBirth";
            this.DateTimePickerBirth.Size = new System.Drawing.Size(222, 38);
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
            this.tbPhoneNumber.Location = new System.Drawing.Point(650, 331);
            this.tbPhoneNumber.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbPhoneNumber.Name = "tbPhoneNumber";
            this.tbPhoneNumber.PlaceholderText = "";
            this.tbPhoneNumber.SelectedText = "";
            this.tbPhoneNumber.Size = new System.Drawing.Size(200, 38);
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
            //this.tbAllowance.Enabled = false;
            this.tbAllowance.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAllowance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAllowance.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAllowance.Location = new System.Drawing.Point(650, 181);
            this.tbAllowance.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbAllowance.Name = "tbAllowance";
            this.tbAllowance.PlaceholderText = "";
            this.tbAllowance.SelectedText = "";
            this.tbAllowance.Size = new System.Drawing.Size(200, 38);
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
            this.tbSalary.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSalary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbSalary.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbSalary.Location = new System.Drawing.Point(650, 108);
            this.tbSalary.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbSalary.Name = "tbSalary";
            this.tbSalary.PlaceholderText = "";
            this.tbSalary.SelectedText = "";
            this.tbSalary.Size = new System.Drawing.Size(200, 38);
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
            this.tbFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFullName.Location = new System.Drawing.Point(188, 181);
            this.tbFullName.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbFullName.Name = "tbFullName";
            this.tbFullName.PlaceholderText = "";
            this.tbFullName.SelectedText = "";
            this.tbFullName.Size = new System.Drawing.Size(222, 38);
            this.tbFullName.TabIndex = 109;
            // 
            // tbEmpID
            // 
            this.tbEmpID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbEmpID.DefaultText = "";
            this.tbEmpID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbEmpID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbEmpID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbEmpID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbEmpID.Enabled = false;
            this.tbEmpID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbEmpID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbEmpID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbEmpID.Location = new System.Drawing.Point(280, 13);
            this.tbEmpID.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.tbEmpID.Name = "tbEmpID";
            this.tbEmpID.PlaceholderText = "";
            this.tbEmpID.ReadOnly = true;
            this.tbEmpID.SelectedText = "";
            this.tbEmpID.Size = new System.Drawing.Size(222, 38);
            this.tbEmpID.TabIndex = 108;
            // 
            // lbPhone
            // 
            this.lbPhone.AutoSize = false;
            this.lbPhone.BackColor = System.Drawing.Color.Transparent;
            this.lbPhone.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPhone.Location = new System.Drawing.Point(492, 338);
            this.lbPhone.Margin = new System.Windows.Forms.Padding(2);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(149, 30);
            this.lbPhone.TabIndex = 106;
            this.lbPhone.Text = "Phone Number";
            // 
            // lbDepartment
            // 
            this.lbDepartment.AutoSize = false;
            this.lbDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lbDepartment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDepartment.Location = new System.Drawing.Point(492, 258);
            this.lbDepartment.Margin = new System.Windows.Forms.Padding(2);
            this.lbDepartment.Name = "lbDepartment";
            this.lbDepartment.Size = new System.Drawing.Size(126, 30);
            this.lbDepartment.TabIndex = 105;
            this.lbDepartment.Text = "Department";
            // 
            // butAllowance
            // 
            this.butAllowance.AutoSize = false;
            this.butAllowance.BackColor = System.Drawing.Color.Transparent;
            this.butAllowance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAllowance.Location = new System.Drawing.Point(492, 184);
            this.butAllowance.Margin = new System.Windows.Forms.Padding(2);
            this.butAllowance.Name = "butAllowance";
            this.butAllowance.Size = new System.Drawing.Size(126, 30);
            this.butAllowance.TabIndex = 104;
            this.butAllowance.Text = "Allowance";
            // 
            // lbSalary
            // 
            this.lbSalary.AutoSize = false;
            this.lbSalary.BackColor = System.Drawing.Color.Transparent;
            this.lbSalary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSalary.Location = new System.Drawing.Point(492, 110);
            this.lbSalary.Margin = new System.Windows.Forms.Padding(2);
            this.lbSalary.Name = "lbSalary";
            this.lbSalary.Size = new System.Drawing.Size(71, 30);
            this.lbSalary.TabIndex = 103;
            this.lbSalary.Text = "Salary";
            // 
            // lbGender
            // 
            this.lbGender.AutoSize = false;
            this.lbGender.BackColor = System.Drawing.Color.Transparent;
            this.lbGender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGender.Location = new System.Drawing.Point(44, 258);
            this.lbGender.Margin = new System.Windows.Forms.Padding(2);
            this.lbGender.Name = "lbGender";
            this.lbGender.Size = new System.Drawing.Size(71, 30);
            this.lbGender.TabIndex = 101;
            this.lbGender.Text = "Gender";
            // 
            // lbFullName
            // 
            this.lbFullName.AutoSize = false;
            this.lbFullName.BackColor = System.Drawing.Color.Transparent;
            this.lbFullName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFullName.Location = new System.Drawing.Point(44, 184);
            this.lbFullName.Margin = new System.Windows.Forms.Padding(2);
            this.lbFullName.Name = "lbFullName";
            this.lbFullName.Size = new System.Drawing.Size(128, 30);
            this.lbFullName.TabIndex = 107;
            this.lbFullName.Text = "Full Name";
            // 
            // lbRole
            // 
            this.lbRole.AutoSize = false;
            this.lbRole.BackColor = System.Drawing.Color.Transparent;
            this.lbRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRole.Location = new System.Drawing.Point(44, 110);
            this.lbRole.Margin = new System.Windows.Forms.Padding(2);
            this.lbRole.Name = "lbRole";
            this.lbRole.Size = new System.Drawing.Size(128, 30);
            this.lbRole.TabIndex = 100;
            this.lbRole.Text = "Role";
            // 
            // lbBirth
            // 
            this.lbBirth.AutoSize = false;
            this.lbBirth.BackColor = System.Drawing.Color.Transparent;
            this.lbBirth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBirth.Location = new System.Drawing.Point(44, 338);
            this.lbBirth.Margin = new System.Windows.Forms.Padding(2);
            this.lbBirth.Name = "lbBirth";
            this.lbBirth.Size = new System.Drawing.Size(128, 30);
            this.lbBirth.TabIndex = 102;
            this.lbBirth.Text = "Date of Birth";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Controls.Add(this.logo);
            this.panelHeader.Controls.Add(this.tbEmpID);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(898, 64);
            this.panelHeader.TabIndex = 99;
            // 
            // labelHeader
            // 
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeader.Location = new System.Drawing.Point(62, 16);
            this.labelHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(212, 34);
            this.labelHeader.TabIndex = 24;
            this.labelHeader.Text = "UPDATE EMPLOYEE";
            // 
            // panelMain
            // 
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.cmbRole);
            this.panelMain.Controls.Add(this.butCancel);
            this.panelMain.Controls.Add(this.butSave);
            this.panelMain.Controls.Add(this.cmbDepartment);
            this.panelMain.Controls.Add(this.cmbGender);
            this.panelMain.Controls.Add(this.DateTimePickerBirth);
            this.panelMain.Controls.Add(this.tbPhoneNumber);
            this.panelMain.Controls.Add(this.tbAllowance);
            this.panelMain.Controls.Add(this.tbSalary);
            this.panelMain.Controls.Add(this.tbFullName);
            this.panelMain.Controls.Add(this.lbPhone);
            this.panelMain.Controls.Add(this.lbDepartment);
            this.panelMain.Controls.Add(this.butAllowance);
            this.panelMain.Controls.Add(this.lbSalary);
            this.panelMain.Controls.Add(this.lbGender);
            this.panelMain.Controls.Add(this.lbFullName);
            this.panelMain.Controls.Add(this.lbRole);
            this.panelMain.Controls.Add(this.lbBirth);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Margin = new System.Windows.Forms.Padding(2);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 482);
            this.panelMain.TabIndex = 1;
            // 
            // cmbRole
            // 
            this.cmbRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbRole.ItemHeight = 30;
            this.cmbRole.Location = new System.Drawing.Point(188, 108);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(4);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(222, 36);
            this.cmbRole.TabIndex = 119;
            // 
            // updateEmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(900, 482);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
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
        private Guna.UI2.WinForms.Guna2ComboBox cmbDepartment;
        private Guna.UI2.WinForms.Guna2ComboBox cmbGender;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePickerBirth;
        private Guna.UI2.WinForms.Guna2TextBox tbPhoneNumber;
        private Guna.UI2.WinForms.Guna2TextBox tbAllowance;
        private Guna.UI2.WinForms.Guna2TextBox tbSalary;
        private Guna.UI2.WinForms.Guna2TextBox tbFullName;
        private Guna.UI2.WinForms.Guna2TextBox tbEmpID;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbPhone;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbDepartment;
        private Guna.UI2.WinForms.Guna2HtmlLabel butAllowance;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbSalary;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbGender;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbFullName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbRole;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbBirth;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Panel panelMain;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRole;
    }
}