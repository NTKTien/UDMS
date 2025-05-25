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
        public manageStudentSUC()
        {
            InitializeComponent();
            LoadStudent();
        }
        private void LoadStudent()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA, TINHTRANG 
                                   FROM admin.SINHVIEN 
                                   ORDER BY MASV";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            guna2DataGridView1.Rows.Clear();
                            int rowNumber = 1;

                            while (reader.Read())
                            {
                                guna2DataGridView1.Rows.Add(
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
                MessageBox.Show($"Load student error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addStudentForm addStudent = new addStudentForm();
            addStudent.ShowDialog();
            LoadStudent();
        }
        private void butEdit_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.CurrentRow != null)
            {
                string SID = guna2DataGridView1.SelectedRows[0].Cells["SID"].Value.ToString();
                updateStudentForm updateStudent = new updateStudentForm(SID);
                updateStudent.ShowDialog();
                LoadStudent();
            }
            else
            {
                MessageBox.Show("Please select a student to edit!");
            }
            
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete!");
                return;
            }

            try
            {
                string SID = guna2DataGridView1.SelectedRows[0].Cells["SID"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete student '{SID}'?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM admin.SINHVIEN WHERE MASV = :MASV";

                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add("p_masv", OracleDbType.Varchar2).Value = SID;
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student deleted successfully!", "Message",
                                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadStudent();
                            }
                            else
                            {
                                MessageBox.Show("Cannot found student!", "Message",
                                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("FOREIGN KEY constraint") || ex.Message.Contains("ORA-02292")) {
                    MessageBox.Show("Cannot delete the student because the data is being referenced elsewhere.", "Warning",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToUpper();
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT MASV, HOTEN, PHAI, NGSINH, DCHI, DT, KHOA, TINHTRANG 
                                   FROM admin.SINHVIEN
                                   WHERE UPPER(HOTEN) LIKE :searchText
                                   ORDER BY MASV";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":searchText", OracleDbType.Varchar2).Value = $"%{searchText}%";

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            guna2DataGridView1.Rows.Clear();
                            int rowNumber = 1;

                            while (reader.Read())
                            {
                                guna2DataGridView1.Rows.Add(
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
                MessageBox.Show($"Find Error: {ex.Message}", "Erroe",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}