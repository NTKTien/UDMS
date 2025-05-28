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
                MessageBox.Show("Vui lòng nhập Mã Môn học mở mới!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newMamm == originalMAMM)
            {
                MessageBox.Show("Không có thay đổi để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                            MessageBox.Show("Sinh viên đã đăng ký môn học này rồi.", "Trùng đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                            MessageBox.Show("Môn này không được mở ở học kỳ hiện tại", "Môn chưa mở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                            MessageBox.Show("Cập nhật đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đăng ký của sinh viên để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
