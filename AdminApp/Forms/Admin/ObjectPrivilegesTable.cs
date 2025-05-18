using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;

namespace AdminApp.Forms
{
    public partial class ObjectPrivilegesTable : UserControl
    {
        private string selectedUsername;
        private bool isReloading = false;
        public ObjectPrivilegesTable(string username)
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
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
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
                    string query = $@"
                        SELECT 
                            TABLE_NAME, 
                            NVL(COLUMN_NAME, 'ALL') AS COLUMN_NAME, 
                            GRANTOR, 
                            PRIVILEGE, 
                            GRANTABLE
                        FROM (
                            SELECT 
                                TABLE_NAME, 
                                NULL AS COLUMN_NAME, 
                                GRANTOR, 
                                PRIVILEGE, 
                                GRANTABLE
                            FROM DBA_TAB_PRIVS 
                            WHERE GRANTEE = '{selectedUsername}'

                            UNION ALL

                            SELECT 
                                TABLE_NAME, 
                                COLUMN_NAME, 
                                GRANTOR, 
                                PRIVILEGE, 
                                GRANTABLE
                            FROM DBA_COL_PRIVS 
                            WHERE GRANTEE = '{selectedUsername}'
                     )";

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
                            dgvUsers.Rows[rowIndex].Cells["OBJECT_NAME"].Value = row["TABLE_NAME"];
                            dgvUsers.Rows[rowIndex].Cells["COLUMN_NAME"].Value =
                                string.IsNullOrEmpty(row["COLUMN_NAME"]?.ToString()) ? "ALL" : row["COLUMN_NAME"].ToString();
                            dgvUsers.Rows[rowIndex].Cells["GRANTOR"].Value = row["GRANTOR"];
                            dgvUsers.Rows[rowIndex].Cells["PRIVILEGE_NAME"].Value = row["PRIVILEGE"];
                            dgvUsers.Rows[rowIndex].Cells["GRANTABLE"].Value = row["GRANTABLE"];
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
                string objectName = dgvUsers.Rows[e.RowIndex].Cells["OBJECT_NAME"].Value.ToString();
                string privilege = dgvUsers.Rows[e.RowIndex].Cells["PRIVILEGE_NAME"].Value.ToString();
                string grantor = dgvUsers.Rows[e.RowIndex].Cells["GRANTOR"].Value.ToString();
                string grantee = selectedUsername; // Hoặc bạn có thể truyền từ bên ngoài nếu linh hoạt

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to revoke '{privilege}' on '{objectName}' from '{grantee}'?",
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
                            string revokeQuery = $"REVOKE {privilege} ON {objectName} FROM {grantee}";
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
