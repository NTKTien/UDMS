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

namespace AdminApp.Forms.Internal
{
    public partial class registeredCourseUC : UserControl
    {
        public registeredCourseUC()
        {
            InitializeComponent();
            loadCourses();
        }

        public void loadCourses()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    string procName = "ADMIN.P_VIEW_DANGKY_SV";

                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Tham số ra: cursor chứa thông tin môn đăng ký
                        cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            // Xóa dữ liệu cũ
                            dgvRegisteredCourses.Rows.Clear();
                            int index = 1;

                            while (reader.Read())
                            {
                                int rowIndex = dgvRegisteredCourses.Rows.Add();
                                dgvRegisteredCourses.Rows[rowIndex].Cells["No"].Value = index++;
                                dgvRegisteredCourses.Rows[rowIndex].Cells["courseID"].Value = reader["MAHP"];
                                dgvRegisteredCourses.Rows[rowIndex].Cells["courseName"].Value = reader["TENHP"];
                                dgvRegisteredCourses.Rows[rowIndex].Cells["pracScore"].Value = reader["DIEMTH"]?.ToString();
                                dgvRegisteredCourses.Rows[rowIndex].Cells["progScore"].Value = reader["DIEMQT"]?.ToString();
                                dgvRegisteredCourses.Rows[rowIndex].Cells["avgScore"].Value = reader["DIEMTK"]?.ToString();
                                dgvRegisteredCourses.Rows[rowIndex].Cells["finalScore"].Value = reader["DIEMCK"]?.ToString();
                                dgvRegisteredCourses.Rows[rowIndex].Cells["Semester"].Value = reader["HK"];
                                dgvRegisteredCourses.Rows[rowIndex].Cells["Year"].Value = reader["NAM"];
                                dgvRegisteredCourses.Rows[rowIndex].Cells["classID"].Value = reader["MAMM"];
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user list: " + ex.Message);
                }
            }
        }


        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvRegisteredCourses.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["courseName"].Value != null &&
                    row.Cells["courseName"].Value.ToString().ToLower().Contains(searchText))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvRegisteredCourses.CurrentRow != null)
            {
                string selectedClassID = dgvRegisteredCourses.CurrentRow.Cells["classID"].Value.ToString();

                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    try
                    {
                        DialogResult result = MessageBox.Show("Are you sure you want to cancel this course registration?",
                                          "Confirm Cancellation",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

                        if (result == DialogResult.No)
                            return;

                        conn.Open();

                        string procName = "ADMIN.P_DELETE_DANGKY_SV";

                        using (OracleCommand cmd = new OracleCommand(procName, conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("p_mamm", OracleDbType.Varchar2).Value = selectedClassID;

                            OracleParameter outputParam = new OracleParameter("p_ketqua", OracleDbType.Int32);
                            outputParam.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(outputParam);

                            cmd.ExecuteNonQuery();

                            var oracleDecimal = (Oracle.ManagedDataAccess.Types.OracleDecimal)outputParam.Value;
                            int output = oracleDecimal.ToInt32();

                            if (output == 1)
                            {
                                MessageBox.Show("Course registration cancelled successfully!",
                                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                loadCourses(); // reload the data grid
                            }
                            else if (output == 0)
                            {
                                MessageBox.Show("No registration was cancelled. The course may not exist or be accessible.",
                                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("An error occurred during cancellation.",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while cancelling the course: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a course to cancel!");
            }
        }
    }
}
