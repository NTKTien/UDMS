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

namespace AdminApp.Forms.Internal.NVPCTSV
{
    public partial class updateStudentForm : Form
    {
        private string selectedStudentID;

        public updateStudentForm(string studentID)
        {
            InitializeComponent();
            selectedStudentID = studentID;
            InitializeFormSettings();
            LoadComboBoxData();
            LoadStudentData();
        }

        private void InitializeFormSettings()
        {
            tbStudentID.Text = selectedStudentID;
            tbStudentID.Enabled = false;
            butSave.Click += butSave_Click;
        }

        private void LoadStudentData()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA, TINHTRANG 
                                     FROM admin.SINHVIEN WHERE MASV = :studentId";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":studentId", OracleDbType.Varchar2).Value = selectedStudentID;

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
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

                            tbAddress.Text = reader["DCHI"]?.ToString() ?? "";
                            tbPhoneNumber.Text = reader["DT"]?.ToString() ?? "";

                            string khoa = reader["KHOA"]?.ToString();
                            if (!string.IsNullOrEmpty(khoa))
                            {
                                cmbFaculty.SelectedValue = khoa;
                            }

                            string tinhTrang = reader["TINHTRANG"]?.ToString();
                            if (!string.IsNullOrEmpty(tinhTrang))
                            {
                                cmbStatus.Text = tinhTrang;
                            }
                            cmbStatus.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("Student not found in the system.", "Warning",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            this.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading student data: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadComboBoxData()
        {
            LoadGenderComboBox();
            LoadFacultyComboBox();
            LoadStatusComboBox();
        }

        private void LoadGenderComboBox()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Nam");
            cmbGender.Items.Add("Nữ");
        }

        private void LoadFacultyComboBox()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MADV, TENDV FROM admin.v_ds_khoa ORDER BY TENDV";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cmbFaculty.DataSource = dt;
                        cmbFaculty.DisplayMember = "TENDV";
                        cmbFaculty.ValueMember = "MADV";
                        cmbFaculty.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load faculty data: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadStatusComboBox()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Đang học");
            cmbStatus.Items.Add("Nghỉ học");
            cmbStatus.Items.Add("Bảo lưu");
            cmbStatus.Items.Add("Đã tốt nghiệp");
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            UpdateStudentData();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Full name must not be empty.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFullName.Focus();
                return false;
            }

            if (DateTimePickerBirth.Value > DateTime.Now.AddYears(-18))
            {
                MessageBox.Show("The student must be at least 18 years old.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DateTimePickerBirth.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tbPhoneNumber.Text))
            {
                string phone = tbPhoneNumber.Text.Trim();
                if (!IsValidPhoneNumber(phone))
                {
                    MessageBox.Show("Please enter a valid phone number (10–11 digits, starting with 0).", "Validation Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPhoneNumber.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (phone.Length < 10 || phone.Length > 11)
                return false;

            if (!phone.StartsWith("0"))
                return false;

            return phone.All(char.IsDigit);
        }

        private void UpdateStudentData()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"UPDATE admin.SINHVIEN SET 
                                     HOTEN = :hoTen,
                                     PHAI = :phai,
                                     NGSINH = :ngaySinh,
                                     DCHI = :diaChi,
                                     DT = :dienThoai,
                                     KHOA = :khoa
                                     WHERE MASV = :maSV";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":hoTen", OracleDbType.NVarchar2).Value = tbFullName.Text.Trim();
                    cmd.Parameters.Add(":phai", OracleDbType.NVarchar2).Value = cmbGender.Text;
                    cmd.Parameters.Add(":ngaySinh", OracleDbType.Date).Value = DateTimePickerBirth.Value.Date;
                    cmd.Parameters.Add(":diaChi", OracleDbType.NVarchar2).Value =
                        string.IsNullOrWhiteSpace(tbAddress.Text) ? (object)DBNull.Value : tbAddress.Text.Trim();
                    cmd.Parameters.Add(":dienThoai", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(tbPhoneNumber.Text) ? (object)DBNull.Value : tbPhoneNumber.Text.Trim();
                    cmd.Parameters.Add(":khoa", OracleDbType.Varchar2).Value = cmbFaculty.SelectedValue;
                    cmd.Parameters.Add(":maSV", OracleDbType.Varchar2).Value = selectedStudentID;

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Student information updated successfully.", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No changes were made to the student data.", "Information",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while updating student data: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel? All unsaved changes will be lost.",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}
