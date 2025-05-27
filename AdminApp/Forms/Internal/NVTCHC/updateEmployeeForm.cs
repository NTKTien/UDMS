using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms.Internal.NVTCHC
{
    public partial class updateEmployeeForm : Form
    {
        private string selectedEmployeeID;
        public updateEmployeeForm(string ID)
        {
            InitializeComponent();
            this.selectedEmployeeID = ID;
            tbEmpID.Text = selectedEmployeeID;
            tbEmpID.Enabled = false;
            LoadComboBoxData();
            loadEmployeeData();
        }

        private void loadEmployeeData()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT MANV, HOTEN, PHAI, NGSINH, LUONG, PHUCAP, DT, VAITRO, MADV
                                    FROM admin.NHANVIEN
                                    WHERE MANV = :maNV";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":maNV", selectedEmployeeID));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                tbFullName.Text = reader["HOTEN"]?.ToString() ?? "";

                                string phai = reader["PHAI"]?.ToString();
                                if (!string.IsNullOrEmpty(phai))
                                {
                                    cmbGender.Text = phai;
                                }

                                if (reader["NGSINH"] != DBNull.Value)
                                {
                                    DateTimePickerBirth.Value = Convert.ToDateTime(reader["NGSINH"]);
                                }

                                tbSalary.Text = reader["LUONG"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["LUONG"]).ToString("0.0") : "";

                                tbAllowance.Text = reader["PHUCAP"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["PHUCAP"]).ToString("0.0") : "";

                                tbPhoneNumber.Text = reader["DT"]?.ToString() ?? "";

                                string vaitro = reader["VAITRO"]?.ToString();
                                if (!string.IsNullOrEmpty(vaitro))
                                {
                                    cmbRole.SelectedValue = vaitro;
                                }

                                string donvi = reader["MADV"]?.ToString();
                                if (!string.IsNullOrEmpty(donvi))
                                {
                                    cmbDepartment.SelectedValue = donvi;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Can not found employee!", "Warning",
                                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update employee error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxData()
        {
            LoadGenderComboBox();
            InitializeRoleComBox();
            LoadDepartmentComboBox();
        }

        private void LoadGenderComboBox()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Nam");
            cmbGender.Items.Add("Nữ");
        }

        private void LoadDepartmentComboBox()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MADV, TENDV FROM admin.v_ds_donvi";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cmbDepartment.DataSource = dt;
                        cmbDepartment.DisplayMember = "TENDV";
                        cmbDepartment.ValueMember = "MADV";
                        cmbDepartment.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Load department error: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void InitializeRoleComBox()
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
            cmbRole.SelectedIndex = -1;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Employee name cannot be empty!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFullName.Focus();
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

        private void updateEmployeeData()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"UPDATE admin.NHANVIEN SET 
                                   HOTEN = :hoTen,
                                   PHAI = :phai,
                                   NGSINH = :ngSinh,
                                   LUONG = :luong,
                                   PHUCAP = :phuCap,
                                   DT = :dienThoai,
                                   VAITRO = :vaiTro,
                                   MADV = :maDV
                                   WHERE MANV = :maNV";

                    OracleCommand cmd = new OracleCommand(query, conn);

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
                    cmd.Parameters.Add(new OracleParameter(":maNV", selectedEmployeeID));

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Update employee successfully!", "Information",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No data update!", "Warning",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update employee error: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void butSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }
            updateEmployeeData();
        }
        private void butCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure to cancel? Changed information will not be saved.",
                                                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

    }
}
