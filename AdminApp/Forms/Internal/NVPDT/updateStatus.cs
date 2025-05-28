using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class updateStatus : UserControl
    {
        public updateStatus()
        {
            InitializeComponent();
            tbStudentID.ReadOnly = false; // Cho phép nhập
            cmbNewStatus.Items.Clear();
            cmbNewStatus.Items.AddRange(new string[] { "Đang học", "Bảo lưu", "Thôi học", "Tốt nghiệp" }); // hoặc danh sách tùy ý
            cmbNewStatus.SelectedIndex = -1;
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            string masv = tbStudentID.Text.Trim();

            if (string.IsNullOrWhiteSpace(masv))
            {
                MessageBox.Show("Please enter the student ID.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT TINHTRANG FROM ADMIN.SINHVIEN WHERE MASV = :masv";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("masv", masv));
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Student not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        tbCurrentStatus.Text = result == DBNull.Value ? "(Not set)" : result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving the student status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butSave_Click_1(object sender, EventArgs e)
        {
            string masv = tbStudentID.Text.Trim();
            string newStatus = cmbNewStatus.Text.Trim();

            if (string.IsNullOrWhiteSpace(masv) || string.IsNullOrWhiteSpace(newStatus))
            {
                MessageBox.Show("Please enter both student ID and new status.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    // Cập nhật tình trạng dù trước đó đã có hay chưa
                    string updateQuery = "UPDATE ADMIN.SINHVIEN SET TINHTRANG = :newStatus WHERE MASV = :masv";
                    using (OracleCommand updateCmd = new OracleCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.Add(new OracleParameter("newStatus", newStatus));
                        updateCmd.Parameters.Add(new OracleParameter("masv", masv));

                        int rows = updateCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Student status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            tbCurrentStatus.Text = newStatus;
                        }
                        else
                        {
                            MessageBox.Show("No matching student found to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating the status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butCancel_Click_1(object sender, EventArgs e)
        {
            tbStudentID.ReadOnly = false; // Cho chắc chắn
            tbStudentID.Clear();
            tbCurrentStatus.Clear();
            cmbNewStatus.SelectedIndex = -1;
        }
    }
}
