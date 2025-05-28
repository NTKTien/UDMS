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

namespace AdminApp.Forms.Internal.NVPCTSV
{
    public partial class manageStudentSUC : UserControl
    {
        private string currentSearchText = "";

        public manageStudentSUC()
        {
            InitializeComponent();
            LoadStudent();
        }

        private void LoadStudent(string searchText = "")
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query;
                    OracleCommand cmd;

                    if (string.IsNullOrEmpty(searchText))
                    {
                        query = @"SELECT MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA, TINHTRANG 
                                  FROM admin.SINHVIEN 
                                  ORDER BY MASV";
                        cmd = new OracleCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA, TINHTRANG 
                                  FROM admin.SINHVIEN
                                  WHERE UPPER(HOTEN) LIKE :searchText
                                  ORDER BY MASV";
                        cmd = new OracleCommand(query, conn);
                        cmd.Parameters.Add(":searchText", OracleDbType.Varchar2).Value = $"%{searchText.ToUpper()}%";
                    }

                    using (cmd)
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            dgvStudent.Rows.Clear();
                            int rowNumber = 1;

                            while (reader.Read())
                            {
                                dgvStudent.Rows.Add(
                                    rowNumber++,
                                    reader["MASV"].ToString(),
                                    reader["HOTEN"].ToString(),
                                    reader["PHAI"].ToString(),
                                    Convert.ToDateTime(reader["NGSINH"]).ToString("dd/MM/yyyy"),
                                    reader["DCHI"].ToString(),
                                    reader["DT"].ToString(),
                                    reader["KHOA"].ToString(),
                                    reader["TINHTRANG"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading student data:\n{ex.Message}",
                                "Loading Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadStudent()
        {
            LoadStudent(currentSearchText);
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addStudentForm addStudent = new addStudentForm();
            addStudent.ShowDialog();
            ReloadStudent();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudent.CurrentRow != null)
            {
                string SID = dgvStudent.SelectedRows[0].Cells["SID"].Value.ToString();
                updateStudentForm updateStudent = new updateStudentForm(SID);
                updateStudent.ShowDialog();
                ReloadStudent();
            }
            else
            {
                MessageBox.Show("Please select a student to edit.", "Selection Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudent.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Selection Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string SID = dgvStudent.SelectedRows[0].Cells["SID"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to permanently delete student '{SID}'?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM admin.SINHVIEN WHERE MASV = :MASV";

                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter(":MASV", SID));
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student deleted successfully.",
                                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ReloadStudent();
                            }
                            else
                            {
                                MessageBox.Show("Student not found or already deleted.",
                                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("FOREIGN KEY constraint") || ex.Message.Contains("ORA-02292"))
                {
                    MessageBox.Show("Unable to delete student because the record is referenced in other data.",
                                    "Deletion Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"An error occurred while deleting the student:\n{ex.Message}",
                                    "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                ReloadStudent();
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = textSearch.Text;
            LoadStudent(currentSearchText);
        }

        public void ClearSearch()
        {
            textSearch.Text = "";
            currentSearchText = "";
            LoadStudent();
        }

        public string GetCurrentSearchText()
        {
            return currentSearchText;
        }
    }
}
