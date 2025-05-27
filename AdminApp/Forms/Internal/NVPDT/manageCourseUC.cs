using AdminApp.Forms.Internal.NVPCTSV;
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

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class manageCourseUC : UserControl
    {
        private DataTable originalData; 

        public manageCourseUC()
        {
            InitializeComponent();
        }

        private void LoadCourses()
        {
            string query = @"
                SELECT MAMM AS ""Open Course ID"", 
                       MAHP AS ""Course ID"", 
                       MAGV AS ""Lecturer ID"", 
                       HK AS ""Semester"", 
                       NAM AS ""Year""
                FROM admin.v_momon_pdt";

            try
            {
                originalData = OracleHelper.ExecuteQuery(query); //Lưu dữ liệu gốc

                dgvAssignedClasses.Rows.Clear();

                int stt = 1;
                foreach (DataRow row in originalData.Rows)
                {
                    int rowIndex = dgvAssignedClasses.Rows.Add();

                    dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = stt++;
                    dgvAssignedClasses.Rows[rowIndex].Cells["courseOpenID"].Value = row["Open Course ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["Course ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["lecturerID"].Value = row["Lecturer ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["Semester"].Value = row["Semester"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["Year"].Value = row["Year"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu môn học mở: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void manageCourseUC_Load_1(object sender, EventArgs e)
        {
            LoadCourses();

        }
        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = textSearch.Text.Trim().ToLower(); 

            if (originalData == null) return;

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
                dgvAssignedClasses.Rows[rowIndex].Cells["courseOpenID"].Value = row["Open Course ID"];
                dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["Course ID"];
                dgvAssignedClasses.Rows[rowIndex].Cells["lecturerID"].Value = row["Lecturer ID"];
                dgvAssignedClasses.Rows[rowIndex].Cells["Semester"].Value = row["Semester"];
                dgvAssignedClasses.Rows[rowIndex].Cells["Year"].Value = row["Year"];
            }
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addCoursesForm addCourse = new addCoursesForm();
            var result = addCourse.ShowDialog(); // Mở modal

            if (result == DialogResult.OK)
            {
                LoadCourses(); // Tải lại danh sách nếu thêm thành công
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn môn học mở để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mamm = dgvAssignedClasses.SelectedRows[0].Cells["courseOpenID"].Value?.ToString();

            if (string.IsNullOrEmpty(mamm))
            {
                MessageBox.Show("Không thể lấy mã môn học mở.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc muốn xóa môn học mở '{mamm}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM admin.v_momon_pdt WHERE MAMM = :mamm";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("mamm", mamm));
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Xóa môn học mở thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCourses(); // Tải lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy môn học để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (OracleException ex)
                {
                    if (ex.Number == 2292) // Lỗi khóa ngoại: đang có sinh viên đăng ký môn học
                    {
                        MessageBox.Show("Không thể xóa vì đã có sinh viên đăng ký môn học này!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa môn học mở: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.CurrentRow != null)
            {
                string selectedCourseID = dgvAssignedClasses.CurrentRow.Cells["courseOpenID"].Value?.ToString();

                if (string.IsNullOrEmpty(selectedCourseID))
                {
                    MessageBox.Show("Không thể xác định mã môn học mở để chỉnh sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                updateOpenCourseForm updateForm = new updateOpenCourseForm(selectedCourseID);
                var result = updateForm.ShowDialog();

                // Sau khi sửa thành công -> load lại danh sách
                if (result == DialogResult.OK)
                {
                    LoadCourses();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học mở để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}
