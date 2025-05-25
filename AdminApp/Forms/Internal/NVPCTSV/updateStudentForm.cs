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
            labelHeader.Text = "UPDATE STUDENT";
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
                            MessageBox.Show("Can not found student!", "Message",
                                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            this.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load student data: " + ex.Message, "Error",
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
                    MessageBox.Show("Failed to load faculty: " + ex.Message, "Error",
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
                MessageBox.Show("Student name cannot be empty!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFullName.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Student gender cannot be empty!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGender.Focus();
                return false;
            }

            if (cmbFaculty.SelectedIndex == -1)
            {
                MessageBox.Show("Student faculty cannot be empty!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFaculty.Focus();
                return false;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Student status cannot be empty!", "Warning",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return false;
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
            if (phone.Length < 10 || phone.Length > 11)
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
                        MessageBox.Show("Update student successfully!", "Message",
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
                    MessageBox.Show("Failed to update student information: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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