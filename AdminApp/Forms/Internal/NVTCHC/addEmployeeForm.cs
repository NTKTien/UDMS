using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms.Internal.NVTCHC
{
    public partial class addEmployeeForm : Form
    {
        public addEmployeeForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Nam");
            cmbGender.Items.Add("Nữ");

            InitializeRoleComboBox();
            LoadDepartmentData();

            DateTimePickerBirth.Value = DateTime.Now.AddYears(-18);

            GenerateEmployeeID();
            tbEmpID.Enabled = false;
        }

        private void InitializeRoleComboBox()
        {
            List<KeyValuePair<string, string>> roles = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("NVCB", "Nhân viên cơ bản"),
                new KeyValuePair<string, string>("GV", "Giảng viên"),
                new KeyValuePair<string, string>("NV PĐT", "Nhân viên Phòng Đào tạo"),
                new KeyValuePair<string, string>("NV PKT", "Nhân viên Phòng Khảo thí"),
                new KeyValuePair<string, string>("NV TCHC", "Nhân viên Phòng Tổ chức hành chính"),
                new KeyValuePair<string, string>("NV CTSV", "Nhân viên Phòng Công tác sinh viên"),
                new KeyValuePair<string, string>("TRGĐV", "Trưởng đơn vị")
            };

            cmbRole.DataSource = roles;
            cmbRole.DisplayMember = "Value";
            cmbRole.ValueMember = "Key";
        }
        private void LoadDepartmentData()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MADV, TENDV FROM admin.v_ds_donvi ORDER BY TENDV";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cmbDepartment.DataSource = dt;
                        cmbDepartment.DisplayMember = "TENDV";
                        cmbDepartment.ValueMember = "MADV";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Load department error: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GenerateEmployeeID()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = @"SELECT NVL(MAX(TO_NUMBER(SUBSTR(manv, 3))), 0) + 1 as next_id 
                                   FROM admin.NHANVIEN
                                   WHERE REGEXP_LIKE(manv, '^NV[0-9]{8}$')";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        int nextId = Convert.ToInt32(result);

                        tbEmpID.Text = $"NV{nextId:D8}";
                    }
                }
            }
            catch (Exception ex)
            {
                string timeId = DateTime.Now.ToString("yyyyMMddHHmmss").Substring(2, 8);
                tbEmpID.Text = $"NV{timeId}";

                MessageBox.Show($"Warning: Using fallback ID: {tbEmpID.Text}\nFailed to generate employee ID: " + ex.Message,
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (phone.Length != 10)
                return false;

            if (!phone.StartsWith("0"))
                return false;

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Employee full name cannot be empty!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFullName.Focus();
                return false;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Role!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGender.Focus();
                return false;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Department!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDepartment.Focus();
                return false;
            }

            if (DateTimePickerBirth.Value > DateTime.Now.AddYears(-18))
            {
                MessageBox.Show("Employee must be at least 18 years old!", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DateTimePickerBirth.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbSalary.Text))
            {
                MessageBox.Show("Employee salary cannot be empty!", "Warning",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbSalary.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tbSalary.Text))
            {
                if (!decimal.TryParse(tbSalary.Text, out decimal salary) || salary < 0)
                {
                    MessageBox.Show("Employee salary cannot be negative!", "Warning",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbSalary.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(tbAllowance.Text))
            {
                MessageBox.Show("Employee allowance cannot be empty!", "Warning",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbAllowance.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tbAllowance.Text))
            {
                if (!decimal.TryParse(tbAllowance.Text, out decimal allowance) || allowance < 0)
                {
                    MessageBox.Show("Employee allowance cannot be negative!", "Warning",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbAllowance.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(tbPhoneNumber.Text))
            {
                string phone = tbPhoneNumber.Text.Trim();
                if (!IsValidPhoneNumber(phone))
                {
                    MessageBox.Show("Invalid phone number!", "Warning",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPhoneNumber.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsEmployeeIDExists(string employeeId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM admin.NHANVIEN WHERE manv = :manv";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":manv", OracleDbType.Varchar2).Value = employeeId;
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking Employee ID: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private bool AddEmployee()
        {
            try
            {
                if (IsEmployeeIDExists(tbEmpID.Text.Trim()))
                {
                    MessageBox.Show("Employee ID already exists!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO admin.nhanvien (manv, hoten, phai, ngsinh, luong, phucap, dt, vaitro, madv) 
                                   VALUES (:manv, :hoTen, :phai, :ngSinh, :luong, :phuCap, :dienThoai, :vaiTro, :maDV)";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":manv", OracleDbType.Varchar2).Value = tbEmpID.Text.Trim();
                        cmd.Parameters.Add(new OracleParameter(":hoTen", tbFullName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":phai", cmbGender.Text));
                        cmd.Parameters.Add(new OracleParameter(":ngSinh", DateTimePickerBirth.Value.Date));
                        cmd.Parameters.Add(new OracleParameter(":luong", string.IsNullOrEmpty(tbSalary.Text) ? (object)DBNull.Value :
                                Convert.ToDecimal(tbSalary.Text)));
                        cmd.Parameters.Add(new OracleParameter(":phuCap", string.IsNullOrEmpty(tbAllowance.Text) ? (object)DBNull.Value :
                                Convert.ToDecimal(tbAllowance.Text)));
                        cmd.Parameters.Add(new OracleParameter(":dienThoai", string.IsNullOrWhiteSpace(tbPhoneNumber.Text) ? (object)DBNull.Value :
                                tbPhoneNumber.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":vaiTro", cmbRole.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter(":maDV", cmbDepartment.SelectedValue));

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Employee added successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to add employee!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (OracleException ex)
            {

                MessageBox.Show($"Insert data error from Oracle DB: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Add employee error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearForm()
        {
            tbFullName.Clear();
            tbPhoneNumber.Clear();
            tbSalary.Clear();
            tbAllowance.Clear();
            cmbGender.SelectedIndex = -1;
            cmbRole.SelectedIndex = -1;
            cmbDepartment.SelectedIndex = -1;
            DateTimePickerBirth.Value = DateTime.Now.AddYears(-18);
            GenerateEmployeeID();
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (AddEmployee())
                {
                    DialogResult result = MessageBox.Show(
                        "Do you want to add another employee?",
                        "Success",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        ClearForm();
                        tbFullName.Focus();
                    }
                    else
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this operation?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}