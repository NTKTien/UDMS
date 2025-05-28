using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class updateRegistrationForm : Form
    {
        private string originalStudentID;
        private string originalMAMM;

        public updateRegistrationForm(string studentID, string originalMamm)
        {
            InitializeComponent();
            this.originalStudentID = studentID;
            this.originalMAMM = originalMamm;

            // Gắn sự kiện Load để điền dữ liệu vào form
            this.Load += updateRegistrationForm_Load;
        }

        private void updateRegistrationForm_Load(object sender, EventArgs e)
        {
            tbStudentID.Text = originalStudentID;
            tbStudentID.ReadOnly = true;

            tbOpenCourseID.Text = originalMAMM;
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            string newMamm = tbOpenCourseID.Text.Trim();

            if (string.IsNullOrWhiteSpace(newMamm))
            {
                MessageBox.Show("Please enter the new course offering ID!", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newMamm == originalMAMM)
            {
                MessageBox.Show("No changes detected to update.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra sinh viên đã đăng ký môn mới chưa
                    string checkQuery = "SELECT COUNT(*) FROM ADMIN.DANGKY WHERE MASV = :masv AND MAMM = :newMamm";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("masv", originalStudentID));
                        checkCmd.Parameters.Add(new OracleParameter("newMamm", newMamm));
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show("The student has already registered for this course.", "Duplicate Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    checkQuery = "SELECT COUNT(*) FROM ADMIN.DANGKY WHERE MAMM = :newMamm";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("newMamm", newMamm));
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists != 1)
                        {
                            MessageBox.Show("This course is not currently offered in the current semester.", "Invalid Course", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Cập nhật MAMM
                    string updateQuery = @"
                        UPDATE ADMIN.DANGKY 
                        SET MAMM = :newMamm 
                        WHERE MASV = :masv AND MAMM = :oldMamm";

                    using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.Add(new OracleParameter("newMamm", newMamm));
                        updateCmd.Parameters.Add(new OracleParameter("masv", originalStudentID));
                        updateCmd.Parameters.Add(new OracleParameter("oldMamm", originalMAMM));

                        int rows = updateCmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Registration updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Unable to find the registration to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
