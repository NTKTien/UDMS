using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms
{
    public partial class RolePrivilegesTable : UserControl
    {
        private string selectedUsername;
        private bool isReloading = false;
        public RolePrivilegesTable(string username)
        {
            InitializeComponent();
            selectedUsername = username;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvUsers.GridColor = Color.Black;
            dgvUsers.EnableHeadersVisualStyles = false;

            if (!dgvUsers.Columns.Contains("REVOKE"))
            {
                DataGridViewButtonColumn revokeButton = new DataGridViewButtonColumn();
                revokeButton.Name = "REVOKE";
                revokeButton.HeaderText = "REVOKE";
                revokeButton.Text = "REVOKE";
                revokeButton.UseColumnTextForButtonValue = true;
                dgvUsers.Columns.Add(revokeButton);
            }
            LoadUsers();
        }

        private void LoadUsers()
        {
            isReloading = false;
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                    SELECT 
                        GRANTED_ROLE, ADMIN_OPTION, DEFAULT_ROLE
                    FROM DBA_ROLE_PRIVS WHERE GRANTEE = '" + selectedUsername + "'";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Xóa dòng hiện tại (nếu có)
                        dgvUsers.Rows.Clear();

                        int index = 1;

                        // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvUsers.Rows.Add();
                            dgvUsers.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvUsers.Rows[rowIndex].Cells["GRANTED_ROLE"].Value = row["GRANTED_ROLE"];
                            dgvUsers.Rows[rowIndex].Cells["GRANTABLE"].Value = row["ADMIN_OPTION"];
                            dgvUsers.Rows[rowIndex].Cells["DEFAULT"].Value = row["DEFAULT_ROLE"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user list: " + ex.Message);
                }
            }
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isReloading) return;
            // Đảm bảo người dùng bấm vào cột "REVOKE" và không bấm header
            if (e.RowIndex >= 0 && dgvUsers.Columns[e.ColumnIndex].Name == "REVOKE")
            {
                // Lấy dữ liệu từ dòng được click
                string granted_role = dgvUsers.Rows[e.RowIndex].Cells["GRANTED_ROLE"].Value.ToString();
                string grantee = selectedUsername; // Hoặc bạn có thể truyền từ bên ngoài nếu linh hoạt

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to revoke '{granted_role}' from '{grantee}'?",
                    "Confirm Revoke",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                    {
                        try
                        {
                            conn.Open();

                            // REVOKE quyền từ GRANTEE
                            string revokeQuery = $"REVOKE {granted_role} FROM {selectedUsername}";
                            OracleCommand cmd = new OracleCommand(revokeQuery, conn);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("REVOKE successful!");
                            LoadUsers();
                            isReloading = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Revocation failed: " + ex.Message);
                        }
                    }
                }
            }
        }
    }
}
