using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Utils;
using Guna.UI2.WinForms;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms.Internal.NVTCHC
{
    public partial class manageEmployeeUC : UserControl
    {
        private string currentSearchText = ""; // Lưu trữ text search hiện tại

        public manageEmployeeUC()
        {
            InitializeComponent();
            loadEmployee();
        }
        private void loadEmployee(string searchText = "")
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
                        query = @"SELECT MANV, HOTEN, PHAI, NGSINH, LUONG, PHUCAP, DT, VAITRO, MADV
                                FROM admin.NHANVIEN
                                ORDER BY MANV";
                        cmd = new OracleCommand(query, conn);
                    }
                    else
                    {
                        query = @"SELECT MANV, HOTEN, PHAI, NGSINH, LUONG, PHUCAP, DT, VAITRO, MADV
                                FROM admin.NHANVIEN
                                WHERE UPPER(HOTEN) LIKE :searchText
                                ORDER BY MANV";
                        cmd = new OracleCommand(query, conn);
                        cmd.Parameters.Add(new OracleParameter(":searchText", "%" + searchText.ToUpper() + "%"));
                    }

                    using (cmd)
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            dgvEmployee.Rows.Clear();

                            while (reader.Read())
                            {
                                dgvEmployee.Rows.Add(
                                    reader["MANV"].ToString(),
                                    reader["HOTEN"].ToString(),
                                    reader["PHAI"].ToString(),
                                    Convert.ToDateTime(reader["NGSINH"]).ToString("dd/MM/yyyy"),
                                    reader["LUONG"] != DBNull.Value ? Convert.ToDecimal(reader["LUONG"]).ToString("0.0") : "",
                                    reader["PHUCAP"] != DBNull.Value ? Convert.ToDecimal(reader["PHUCAP"]).ToString("0.0") : "",
                                    reader["DT"].ToString(),
                                    reader["VAITRO"].ToString(),
                                    reader["MADV"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load employees error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        private void reloadEmployee()
        {
            loadEmployee(currentSearchText);
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addEmployeeForm addEmployeeForm = new addEmployeeForm();
            addEmployeeForm.ShowDialog();
            reloadEmployee();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow != null)
            {
                string EID = dgvEmployee.SelectedRows[0].Cells["EmpID"].Value.ToString();
                updateEmployeeForm updateEmployeeForm = new updateEmployeeForm(EID);
                updateEmployeeForm.ShowDialog();
                reloadEmployee();
            }
            else
            {
                MessageBox.Show("Please select a employee to edit!");
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a employee to delete!");
                return;
            }

            try
            {
                string ID = dgvEmployee.SelectedRows[0].Cells["EmpID"].Value.ToString();
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete employee '{ID}'?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                    {
                        conn.Open();
                        string query = @"DELETE FROM admin.NHANVIEN WHERE MANV = :ID";

                        using (OracleCommand cmd = new OracleCommand(query, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter(":ID", ID));
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Employee deleted successfully!", "Message",
                                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                                reloadEmployee();
                            }
                            else
                            {
                                MessageBox.Show("Cannot found employee!", "Warning",
                                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("FOREIGN KEY constraint") || ex.Message.Contains("ORA-02292"))
                {
                    MessageBox.Show("Cannot delete the employee because the data is being referenced elsewhere.", "Warning",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reloadEmployee();
                }
                else
                {
                    MessageBox.Show($"Delete employee error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            currentSearchText = textSearch.Text;
            loadEmployee(currentSearchText);
        }
        public void ClearSearch()
        {
            textSearch.Text = "";
            currentSearchText = "";
            loadEmployee();
        }
        public string GetCurrentSearchText()
        {
            return currentSearchText;
        }
    }
}