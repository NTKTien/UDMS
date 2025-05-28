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
                SELECT MAMM AS ""Course Offering ID"", 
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
                    dgvAssignedClasses.Rows[rowIndex].Cells["courseOfferingID"].Value = row["Course Offering ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["Course ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["lecturerID"].Value = row["Lecturer ID"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["Semester"].Value = row["Semester"];
                    dgvAssignedClasses.Rows[rowIndex].Cells["Year"].Value = row["Year"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load course offerings: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                dgvAssignedClasses.Rows[rowIndex].Cells["courseOfferingID"].Value = row["Course Offering ID"];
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
                MessageBox.Show("Please select a course offering to delete!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mamm = dgvAssignedClasses.SelectedRows[0].Cells["courseOfferingID"].Value?.ToString();

            if (string.IsNullOrEmpty(mamm))
            {
                MessageBox.Show("Failed to retrieve course offering ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete course offering '{mamm}'?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                            MessageBox.Show("Course offering deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCourses(); // Tải lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("No course offering found to delete!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (OracleException ex)
                {
                    if (ex.Number == 2292) // Lỗi khóa ngoại: đang có sinh viên đăng ký môn học
                    {
                        MessageBox.Show("Cannot delete this course offering because students have already registered for it!", "Data Constraint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Error while deleting course offering: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.CurrentRow != null)
            {
                string selectedCourseID = dgvAssignedClasses.CurrentRow.Cells["courseOfferingID"].Value?.ToString();

                if (string.IsNullOrEmpty(selectedCourseID))
                {
                    MessageBox.Show("Unable to identify course offering ID for editing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Please select a course offering to edit!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
