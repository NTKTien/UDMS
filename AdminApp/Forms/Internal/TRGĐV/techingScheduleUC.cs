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
    public partial class teachingScheduleUC : UserControl
    {
        public teachingScheduleUC()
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
                    string query = @"SELECT * FROM admin.V_MOMON_TRGDV";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Xóa dòng hiện tại (nếu có)
                        dgvAssignedClasses.Rows.Clear();

                        int index = 1;

                        // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvAssignedClasses.Rows.Add();
                            dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvAssignedClasses.Rows[rowIndex].Cells["classID"].Value = row["MAMM"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["MAHP"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["teacherID"].Value = row["MAGV"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["Semester"].Value = row["HK"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["Year"].Value = row["NAM"];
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
                if (row.Cells["teacherID"].Value != null &&
                    row.Cells["teacherID"].Value.ToString().ToLower().Contains(searchText))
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
