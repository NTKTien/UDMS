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
            string query = @"SELECT MASV, MAMM from admin.DANGKY";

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
                            dgvAssignedClasses.Rows[rowIndex].Cells["studentID"].Value = row["MASV"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["courseOfferingID"].Value = row["MAMM"];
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
                MessageBox.Show("Failed to load registration data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                dgvAssignedClasses.Rows[rowIndex].Cells["courseOfferingID"].Value = row["courseOfferingID"];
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
            addRegistrationForm form = new addRegistrationForm();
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
                string courseOfferingID = dgvAssignedClasses.CurrentRow.Cells["courseOfferingID"].Value?.ToString();

                if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(courseOfferingID))
                {
                    MessageBox.Show("Unable to determine the registration to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Gọi form cập nhật, truyền đủ 2 tham số
                updateRegistrationForm updateForm = new updateRegistrationForm(studentID, courseOfferingID);
                var result = updateForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadRegisterData(); // Load lại dữ liệu nếu cập nhật thành công
                }
            }
            else
            {
                MessageBox.Show("Please select a row to edit!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a registration row to delete!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studentID = dgvAssignedClasses.SelectedRows[0].Cells["studentID"].Value?.ToString();
            string courseOfferingID = dgvAssignedClasses.SelectedRows[0].Cells["courseOfferingID"].Value?.ToString();

            if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(courseOfferingID))
            {
                MessageBox.Show("Unable to identify the student or course offering.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete registration of course '{courseOfferingID}' for student '{studentID}'?",
                "Confirm Deletion",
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
                        cmd.Parameters.Add(new OracleParameter("mamm", courseOfferingID));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRegisterData(); // Refresh lại danh sách
                        }
                        else
                        {
                            MessageBox.Show("No matching registration found to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the registration: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
