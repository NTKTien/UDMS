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
            cmbNewStatus.Items.AddRange(new string[] { "Đang học", "Tạm dừng", "Thôi học", "Tốt nghiệp" }); // hoặc danh sách tùy ý
            cmbNewStatus.SelectedIndex = -1;
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            string masv = tbStudentID.Text.Trim();

            if (string.IsNullOrWhiteSpace(masv))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                            MessageBox.Show("Không tìm thấy sinh viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        tbCurrentStatus.Text = result == DBNull.Value ? "(Chưa có)" : result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi truy vấn tình trạng sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butSave_Click_1(object sender, EventArgs e)
        {
            string masv = tbStudentID.Text.Trim();
            string newStatus = cmbNewStatus.Text.Trim();

            if (string.IsNullOrWhiteSpace(masv) || string.IsNullOrWhiteSpace(newStatus))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã sinh viên và tình trạng mới.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                            MessageBox.Show("Cập nhật tình trạng học tập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            tbCurrentStatus.Text = newStatus;
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy sinh viên để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tình trạng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
