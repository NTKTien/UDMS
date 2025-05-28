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

namespace AdminApp.Forms.Internal.GV
{
    public partial class facultyStudentsUC : UserControl
    {
        public facultyStudentsUC()
        {
            InitializeComponent();
            loadStudent();
        }

        public void loadStudent()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT * FROM admin.SINHVIEN";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvfacultyStudent.Rows.Clear();
                        int index = 1;

                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvfacultyStudent.Rows.Add();
                            dgvfacultyStudent.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvfacultyStudent.Rows[rowIndex].Cells["studentID"].Value = row["MASV"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["fullName"].Value = row["HOTEN"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["sex"].Value = row["PHAI"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["birthdate"].Value = Convert.ToDateTime(row["NGSINH"]).ToString("dd/MM/yyyy");
                            dgvfacultyStudent.Rows[rowIndex].Cells["address"].Value = row["DCHI"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["phoneNumber"].Value = row["DT"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["faculty"].Value = row["KHOA"];
                            dgvfacultyStudent.Rows[rowIndex].Cells["status"].Value = row["TINHTRANG"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading the student list: " + ex.Message,
                        "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvfacultyStudent.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["fullName"].Value != null &&
                    row.Cells["fullName"].Value.ToString().ToLower().Contains(searchText))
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
