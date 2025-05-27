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
    public partial class openCoursesUC : UserControl
    {
        public openCoursesUC()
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
                    conn.Open();
                    string query = @"SELECT * FROM admin.V_MOMON_SV";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Xóa dòng hiện tại (nếu có)
                        dgvOpenCourse.Rows.Clear();

                        int index = 1;

                        // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvOpenCourse.Rows.Add();
                            dgvOpenCourse.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvOpenCourse.Rows[rowIndex].Cells["courseID"].Value = row["MAHP"];
                            dgvOpenCourse.Rows[rowIndex].Cells["classID"].Value = row["MAMM"];
                            dgvOpenCourse.Rows[rowIndex].Cells["credits"].Value = row["SOTC"];
                            dgvOpenCourse.Rows[rowIndex].Cells["theoryHours"].Value = row["STLT"];
                            dgvOpenCourse.Rows[rowIndex].Cells["practiceHours"].Value = row["STTH"];
                            dgvOpenCourse.Rows[rowIndex].Cells["Semester"].Value = row["HK"];
                            dgvOpenCourse.Rows[rowIndex].Cells["Year"].Value = row["NAM"];
                            dgvOpenCourse.Rows[rowIndex].Cells["courseName"].Value = row["TENHP"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user list: " + ex.Message);
                }
            }
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            if (dgvOpenCourse.CurrentRow != null)
            {
                string selectedClassID = dgvOpenCourse.CurrentRow.Cells["classID"].Value.ToString();

                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    try
                    {
                        DialogResult result = MessageBox.Show("Are you sure you want to register this course?",
                                          "Confirm register",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

                        if (result == DialogResult.No)
                            return;

                        conn.Open();

                        string procName = "ADMIN.P_REGISTER_DANGKY_SV";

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
                                MessageBox.Show("The course has been registered successfully!",
                                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                loadCourses(); // reload the data grid
                            }
                            else if (output == 0)
                            {
                                MessageBox.Show("The course has been registered failed!",
                                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("An error occurred during registration.",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while registration: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a course to register!");
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvOpenCourse.Rows)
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
    }
}
