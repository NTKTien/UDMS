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
    public partial class updateScoreForm : Form
    {
        private string classId;
        private string studentId;

        public updateScoreForm(string classId, string studentId)
        {
            InitializeComponent();
            this.classId = classId;
            this.studentId = studentId;
            LoadScoreData();
            butUpdate.Click += butUpdate_Click;
        }

        private void LoadScoreData()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT MAMM, MASV, DIEMTH, DIEMQT, DIEMCK, DIEMTK
                                   FROM admin.DANGKY 
                                   WHERE MAMM = :classId AND MASV = :studentId";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":classId", classId));
                        cmd.Parameters.Add(new OracleParameter(":studentId", studentId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tbCourseID.Text = reader["MAMM"].ToString();
                                tbStudentID.Text = reader["MASV"].ToString();

                                tbPracScore.Text = reader["DIEMTH"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["DIEMTH"]).ToString("0.0") : "";
                                tbProgScore.Text = reader["DIEMQT"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["DIEMQT"]).ToString("0.0") : "";
                                tbFinalExam.Text = reader["DIEMCK"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["DIEMCK"]).ToString("0.0") : "";
                                tbFinalScore.Text = reader["DIEMTK"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["DIEMTK"]).ToString("0.0") : "";

                                tbPracScore.Enabled = true;
                                tbProgScore.Enabled = true;
                                tbFinalExam.Enabled = true;
                                tbFinalScore.Enabled = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading score data: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateScores()
        {
            if (!string.IsNullOrEmpty(tbPracScore.Text))
            {
                if (!decimal.TryParse(tbPracScore.Text, out decimal score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Practical score must be between 0 and 10!", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPracScore.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(tbProgScore.Text))
            {
                if (!decimal.TryParse(tbProgScore.Text, out decimal score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Progress score must be between 0 and 10!", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbProgScore.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(tbFinalExam.Text))
            {
                if (!decimal.TryParse(tbFinalExam.Text, out decimal score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Final score must be between 0 and 10!", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbFinalExam.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(tbFinalScore.Text))
            {
                if (!decimal.TryParse(tbFinalScore.Text, out decimal score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Final score must be between 0 and 10!", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbFinalScore.Focus();
                    return false;
                }
            }

            return true;
        }

        private void butUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateScores())
                return;

            UpdateScores();
            RefreshData();
        }

        private void UpdateScores()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = @"UPDATE admin.DANGKY SET 
                                    DIEMTH = :pracScore,
                                    DIEMQT = :progScore,
                                    DIEMCK = :finalExam,
                                    DIEMTK = :finalScore
                                    WHERE MAMM = :classId AND MASV = :studentId";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":pracScore",
                            string.IsNullOrEmpty(tbPracScore.Text) ? (object)DBNull.Value :
                            Convert.ToDecimal(tbPracScore.Text)));

                        cmd.Parameters.Add(new OracleParameter(":progScore",
                            string.IsNullOrEmpty(tbProgScore.Text) ? (object)DBNull.Value :
                            Convert.ToDecimal(tbProgScore.Text)));

                        cmd.Parameters.Add(new OracleParameter(":finalExam",
                            string.IsNullOrEmpty(tbFinalExam.Text) ? (object)DBNull.Value :
                            Convert.ToDecimal(tbFinalExam.Text)));

                        cmd.Parameters.Add(new OracleParameter(":finalScore",
                            string.IsNullOrEmpty(tbFinalScore.Text) ? (object)DBNull.Value :
                            Convert.ToDecimal(tbFinalScore.Text)));

                        cmd.Parameters.Add(new OracleParameter(":classId", classId));
                        cmd.Parameters.Add(new OracleParameter(":studentId", studentId));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Scores updated successfully!", "Success",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No records were updated. Please check the data.", "Warning",
                                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating scores: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                butCancel_Click(null, null);
                return true;
            }
            else if (keyData == Keys.Enter)
            {
                butUpdate_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void RefreshData()
        {
            LoadScoreData();
        }
    }
}