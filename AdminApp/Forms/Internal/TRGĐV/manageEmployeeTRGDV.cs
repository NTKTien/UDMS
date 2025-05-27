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

namespace AdminApp.Forms.Internal.TRGĐV
{
    public partial class manageEmployeeTRGDV : UserControl
    {
        public manageEmployeeTRGDV()
        {
            InitializeComponent();
            loadUser();
        }

        public void loadUser()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT * FROM admin.V_NHANVIEN_TRGĐV";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                           tbDepartmentName.Text = dt.Rows[0]["TENDV"].ToString();
                        }


                        // Xóa dòng hiện tại (nếu có)
                        dgvAssignedClasses.Rows.Clear();

                        int index = 1;

                        // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvAssignedClasses.Rows.Add();
                            dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvAssignedClasses.Rows[rowIndex].Cells["employeeID"].Value = row["MANV"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["fullName"].Value = row["HOTEN"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["sex"].Value = row["PHAI"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["dateOfBirth"].Value = Convert.ToDateTime(row["NGSINH"]).ToString("dd/MM/yyyy");
                            dgvAssignedClasses.Rows[rowIndex].Cells["phoneNumber"].Value = row["DT"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["role"].Value = row["VAITRO"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load score list: " + ex.Message);
                }
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvAssignedClasses.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["employeeID"].Value != null &&
                    row.Cells["employeeID"].Value.ToString().ToLower().Contains(searchText))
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
