using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using AdminApp.Utils;
using AdminApp.Forms.Internal.NVPCTSV;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class manageRegisterUC : UserControl
    {
        private DataTable originalData;
        public manageRegisterUC()
        {
            InitializeComponent();
            this.Load += manageRegisterUC_Load;
        }

        private void manageRegisterUC_Load(object sender, EventArgs e)
        {
            LoadRegisterData();
        }

        private void LoadRegisterData()
        {
            string query = @"
                SELECT 
                    MASV AS StudentID,
                    MAMM AS CourseID,
                    diemth AS PracScore,
                    diemqt AS ProgScore,
                    diemck AS FinalScore,
                    ROUND((diemth + diemqt * 2 + diemck * 7) / 10, 2) AS AvgScore
                FROM admin.DANGKY
                ORDER BY MASV, MAMM";

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        originalData = new DataTable();
                        adapter.Fill(originalData);

                        dgvAssignedClasses.Rows.Clear();

                        int stt = 1;
                        foreach (DataRow row in originalData.Rows)
                        {
                            int rowIndex = dgvAssignedClasses.Rows.Add();

                            dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = stt++;
                            dgvAssignedClasses.Rows[rowIndex].Cells["studentID"].Value = row["StudentID"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["CourseID"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["pracScore"].Value = row["PracScore"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["progScore"].Value = row["ProgScore"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["finalScore"].Value = row["FinalScore"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["avgScore"].Value = row["AvgScore"];
                        }

                        // Format hiển thị đẹp
                        dgvAssignedClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvAssignedClasses.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvAssignedClasses.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvAssignedClasses.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text.Trim().ToLower();

            if (originalData == null || originalData.Rows.Count == 0)
                return;

            DataTable filtered = originalData.Clone();

            foreach (DataRow row in originalData.Rows)
            {
                string combined = string.Join(" ", row.ItemArray).ToLower();
                if (combined.Contains(keyword))
                {
                    filtered.ImportRow(row);
                }
            }

            dgvAssignedClasses.Rows.Clear();
            int stt = 1;

            foreach (DataRow row in filtered.Rows)
            {
                int rowIndex = dgvAssignedClasses.Rows.Add();

                dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = stt++;
                dgvAssignedClasses.Rows[rowIndex].Cells["studentID"].Value = row["studentID"];
                dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["courseID"];
                dgvAssignedClasses.Rows[rowIndex].Cells["pracScore"].Value = row["pracScore"];
                dgvAssignedClasses.Rows[rowIndex].Cells["progScore"].Value = row["progScore"];
                dgvAssignedClasses.Rows[rowIndex].Cells["finalScore"].Value = row["finalScore"];

                // Chỉ tính điểm trung bình nếu đầy đủ 3 cột điểm
                if (row["pracScore"] != DBNull.Value && row["progScore"] != DBNull.Value && row["finalScore"] != DBNull.Value)
                {
                    double th = Convert.ToDouble(row["pracScore"]);
                    double qt = Convert.ToDouble(row["progScore"]);
                    double ck = Convert.ToDouble(row["finalScore"]);
                    double avg = Math.Round((th + qt * 2 + ck * 7) / 10, 2);
                    dgvAssignedClasses.Rows[rowIndex].Cells["avgScore"].Value = avg;
                }
                else
                {
                    dgvAssignedClasses.Rows[rowIndex].Cells["avgScore"].Value = null; // để trống nếu thiếu điểm
                }
            }
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để thêm đăng ký.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedStudentID = dgvAssignedClasses.CurrentRow.Cells["studentID"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(selectedStudentID))
            {
                MessageBox.Show("Không thể xác định mã sinh viên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            addRegistrationForm form = new addRegistrationForm(selectedStudentID);
            var result = form.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadRegisterData(); // Tải lại danh sách đăng ký sau khi thêm
            }
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.CurrentRow != null)
            {
                string studentID = dgvAssignedClasses.CurrentRow.Cells["studentID"].Value?.ToString();
                string courseID = dgvAssignedClasses.CurrentRow.Cells["courseID"].Value?.ToString();

                if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(courseID))
                {
                    MessageBox.Show("Không thể xác định thông tin để chỉnh sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Gọi form cập nhật, truyền đủ 2 tham số
                updateRegistrationForm updateForm = new updateRegistrationForm(studentID, courseID);
                var result = updateForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadRegisterData(); // Load lại dữ liệu nếu cập nhật thành công
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng đăng ký để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentID = dgvAssignedClasses.SelectedRows[0].Cells["studentID"].Value?.ToString();
            string courseID = dgvAssignedClasses.SelectedRows[0].Cells["courseID"].Value?.ToString();

            if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(courseID))
            {
                MessageBox.Show("Không thể xác định sinh viên hoặc môn học mở.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa đăng ký môn '{courseID}' của sinh viên '{studentID}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes) return;

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM ADMIN.DANGKY WHERE MASV = :masv AND MAMM = :mamm";
                    using (OracleCommand cmd = new OracleCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("masv", studentID));
                        cmd.Parameters.Add(new OracleParameter("mamm", courseID));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRegisterData(); // Refresh lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đăng ký để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
