using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms.Internal.GV
{
    public partial class scoreForm : Form
    {
        private string classID;
        public scoreForm(string classID, string courseID)
        {
            InitializeComponent();
            this.classID = classID;
            tbClassID.Text = classID;
            tbCourseID.Text = courseID;
            loadScore();
        }

        public void loadScore()
        {

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    string procName = "ADMIN.P_VIEW_SCORE_STUDENT_OF_CLASS";

                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Tham số vào: mã môn học
                        cmd.Parameters.Add("p_mamm", OracleDbType.Varchar2).Value = classID;

                        // Tham số ra: cursor chứa bảng điểm
                        cmd.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            // Xóa dữ liệu cũ
                            dgvfacultyStudent.Rows.Clear();
                            int index = 1;

                            while (reader.Read())
                            {
                                int rowIndex = dgvfacultyStudent.Rows.Add();
                                dgvfacultyStudent.Rows[rowIndex].Cells["No"].Value = index++;
                                dgvfacultyStudent.Rows[rowIndex].Cells["studentID"].Value = reader["MASV"].ToString();
                                dgvfacultyStudent.Rows[rowIndex].Cells["pracScore"].Value = reader["DIEMTH"]?.ToString();
                                dgvfacultyStudent.Rows[rowIndex].Cells["progScore"].Value = reader["DIEMQT"]?.ToString();
                                dgvfacultyStudent.Rows[rowIndex].Cells["finalScore"].Value = reader["DIEMCK"]?.ToString();
                                dgvfacultyStudent.Rows[rowIndex].Cells["avgScore"].Value = reader["DIEMTK"]?.ToString();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load score list: " + ex.Message);
                }
            }
        }

        private void butExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvfacultyStudent.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["studentID"].Value != null &&
                    row.Cells["studentID"].Value.ToString().ToLower().Contains(searchText))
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
