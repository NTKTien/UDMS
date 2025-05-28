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

namespace AdminApp.Forms.Internal.NVPKT
{
    public partial class scoreManagementUC : UserControl
    {
        private string currentStudentId = "";
        private string currentClassId = "";

        public scoreManagementUC()
        {
            InitializeComponent();
            LoadScores();
        }

        private void LoadScores(string studentId = "", string classId = "")
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT MAMM, MASV, DIEMTH, DIEMQT, DIEMCK, DIEMTK
                                   FROM admin.DANGKY WHERE 1=1";

                    List<OracleParameter> parameters = new List<OracleParameter>();

                    if (!string.IsNullOrEmpty(studentId))
                    {
                        query += " AND UPPER(MASV) LIKE :studentId";
                        parameters.Add(new OracleParameter(":studentId", $"%{studentId.ToUpper()}%"));
                    }

                    if (!string.IsNullOrEmpty(classId))
                    {
                        query += " AND UPPER(MAMM) LIKE :classId";
                        parameters.Add(new OracleParameter(":classId", $"%{classId.ToUpper()}%"));
                    }

                    query += " ORDER BY MAMM, MASV";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.Add(param);
                        }

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            dgvfacultyStudent.Rows.Clear();
                            int rowNumber = 1;

                            while (reader.Read())
                            {
                                dgvfacultyStudent.Rows.Add(
                                    rowNumber++,
                                    reader["MAMM"].ToString(),
                                    reader["MASV"].ToString(),
                                    reader["DIEMTH"] != DBNull.Value ? Convert.ToDecimal(reader["DIEMTH"]).ToString("0.0") : "",
                                    reader["DIEMQT"] != DBNull.Value ? Convert.ToDecimal(reader["DIEMQT"]).ToString("0.0") : "",
                                    reader["DIEMCK"] != DBNull.Value ? Convert.ToDecimal(reader["DIEMCK"]).ToString("0.0") : "",
                                    reader["DIEMTK"] != DBNull.Value ? Convert.ToDecimal(reader["DIEMTK"]).ToString("0.0") : ""
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading scores: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadScores()
        {
            LoadScores(currentStudentId, currentClassId);
        }

        private void butSearch_Click(object sender, EventArgs e)
        {
            currentStudentId = tbStudentID.Text.Trim();
            currentClassId = tbClassID.Text.Trim();
            LoadScores(currentStudentId, currentClassId);
        }

        private void butUpdateScore_Click(object sender, EventArgs e)
        {
            if (dgvfacultyStudent.CurrentRow != null)
            {
                string classId = dgvfacultyStudent.SelectedRows[0].Cells["classID"].Value.ToString();
                string studentId = dgvfacultyStudent.SelectedRows[0].Cells["SID"].Value.ToString();

                updateScoreForm updateScore = new updateScoreForm(classId, studentId);
                updateScore.ShowDialog();
                ReloadScores();
            }
            else
            {
                MessageBox.Show("Please select a student to update the score!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tbStudentID_TextChanged(object sender, EventArgs e)
        {
            currentStudentId = tbStudentID.Text.Trim();
            if (string.IsNullOrEmpty(currentStudentId) && string.IsNullOrEmpty(currentClassId))
            {
                LoadScores();
            }
        }

        private void tbClassID_TextChanged(object sender, EventArgs e)
        {
            currentClassId = tbClassID.Text.Trim();
            if (string.IsNullOrEmpty(currentStudentId) && string.IsNullOrEmpty(currentClassId))
            {
                LoadScores();
            }
        }

        public void RefreshData()
        {
            ReloadScores();
        }

        private void dgvfacultyStudent_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                butUpdateScore_Click(sender, e);
            }
        }

        public void ClearSearch()
        {
            tbStudentID.Text = "";
            tbClassID.Text = "";
            currentStudentId = "";
            currentClassId = "";
            LoadScores();
        }

        public string GetCurrentStudentId()
        {
            return currentStudentId;
        }

        public string GetCurrentClassId()
        {
            return currentClassId;
        }
    }
}
