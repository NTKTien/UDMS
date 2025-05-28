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
    public partial class addStudentForm : Form
    {
        public addStudentForm()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Nam");
            cmbGender.Items.Add("Nữ");

            LoadFacultyData();

            cmbStatus.Enabled = false;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("");
            cmbStatus.SelectedIndex = 0;

            GenerateStudentID();

            DateTimePickerBirth.Value = DateTime.Now.AddYears(-18);

            butSave.Click += butSave_Click;
        }

        private void LoadFacultyData()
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
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load faculty data: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GenerateStudentID()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = @"SELECT NVL(MAX(TO_NUMBER(SUBSTR(masv, 3))), 0) + 1 AS next_id 
                                     FROM admin.SINHVIEN 
                                     WHERE REGEXP_LIKE(masv, '^SV[0-9]{8}$')";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        int nextId = Convert.ToInt32(result);
                        tbStudentID.Text = $"SV{nextId:D8}";
                    }
                }
            }
            catch (Exception ex)
            {
                string timeId = DateTime.Now.ToString("yyyyMMddHHmmss").Substring(2, 8);
                tbStudentID.Text = $"SV{timeId}";

                MessageBox.Show($"Temporary ID generated: {tbStudentID.Text}\nUnable to auto-generate student ID: {ex.Message}",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (phone.Length < 10 || phone.Length > 11) return false;
            if (!phone.StartsWith("0")) return false;
            foreach (char c in phone) if (!char.IsDigit(c)) return false;
            return true;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(tbStudentID.Text))
            {
                MessageBox.Show("Student ID must not be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbStudentID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Full name must not be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbFullName.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select gender.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGender.Focus();
                return false;
            }

            if (cmbFaculty.SelectedIndex == -1)
            {
                MessageBox.Show("Please select faculty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFaculty.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tbPhoneNumber.Text))
            {
                string phone = tbPhoneNumber.Text.Trim();
                if (!IsValidPhoneNumber(phone))
                {
                    MessageBox.Show("Invalid phone number format.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPhoneNumber.Focus();
                    return false;
                }
            }

            if (DateTimePickerBirth.Value > DateTime.Now.AddYears(-18))
            {
                MessageBox.Show("Student must be at least 18 years old.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DateTimePickerBirth.Focus();
                return false;
            }

            return true;
        }

        private bool IsStudentIDExists(string studentId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM admin.SINHVIEN WHERE masv = :masv";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":masv", OracleDbType.Varchar2).Value = studentId;
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to check student ID: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private bool AddStudent()
        {
            try
            {
                if (IsStudentIDExists(tbStudentID.Text.Trim()))
                {
                    MessageBox.Show("Student ID already exists.", "Duplicate Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO admin.sinhvien (masv, hoten, phai, ngsinh, dchi, dt, khoa, tinhtrang) 
                                     VALUES (:masv, :hoten, :phai, :ngsinh, :dchi, :dt, :khoa, :tinhtrang)";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":masv", OracleDbType.Varchar2).Value = tbStudentID.Text.Trim();
                        cmd.Parameters.Add(":hoten", OracleDbType.Varchar2).Value = tbFullName.Text.Trim();
                        cmd.Parameters.Add(":phai", OracleDbType.Varchar2).Value = cmbGender.SelectedItem.ToString();
                        cmd.Parameters.Add(":ngsinh", OracleDbType.Date).Value = DateTimePickerBirth.Value.Date;

                        cmd.Parameters.Add(":dchi", OracleDbType.Varchar2).Value = string.IsNullOrWhiteSpace(tbAddress.Text)
                            ? DBNull.Value
                            : (object)tbAddress.Text.Trim();

                        cmd.Parameters.Add(":dt", OracleDbType.Varchar2).Value = string.IsNullOrWhiteSpace(tbPhoneNumber.Text)
                            ? DBNull.Value
                            : (object)tbPhoneNumber.Text.Trim();

                        cmd.Parameters.Add(":khoa", OracleDbType.Varchar2).Value = cmbFaculty.SelectedValue.ToString();
                        cmd.Parameters.Add(":tinhtrang", OracleDbType.Varchar2).Value = DBNull.Value;

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Student added successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Failed to add student.", "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                string errorMsg = "Database error: ";
                switch (ex.Number)
                {
                    case 1:
                        errorMsg += "Student ID already exists.";
                        break;
                    case 1400:
                        errorMsg += "Missing required information.";
                        break;
                    case 12899:
                        errorMsg += "Input exceeds maximum allowed length.";
                        break;
                    default:
                        errorMsg += ex.Message;
                        break;
                }

                MessageBox.Show(errorMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearForm()
        {
            tbFullName.Clear();
            tbAddress.Clear();
            tbPhoneNumber.Clear();
            cmbGender.SelectedIndex = -1;
            cmbFaculty.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            DateTimePickerBirth.Value = DateTime.Now.AddYears(-18);
            GenerateStudentID();
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (AddStudent())
                {
                    DialogResult result = MessageBox.Show(
                        "Would you like to add another student?",
                        "Continue",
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
                "Confirmation",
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
