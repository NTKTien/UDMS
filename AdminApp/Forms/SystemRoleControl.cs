using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms
{
    public partial class SystemRoleControl : UserControl
    {
        public SystemRoleControl()
        {
            InitializeComponent();
            // Thiết lập lại viền
            dgvRoles.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvRoles.GridColor = Color.Black;
            dgvRoles.EnableHeadersVisualStyles = false;
            dgvRoles.CellPainting += dgvRoles_CellPainting;
            LoadRoles();
        }



        private void dgvRoles_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            int colIndexBatDauAn = dgvRoles.ColumnCount - 3; // 3 cột cuối
            if (e.ColumnIndex >= colIndexBatDauAn && e.RowIndex >= 0)
            {
                e.Handled = true;
                e.PaintBackground(e.ClipBounds, true);
                e.PaintContent(e.ClipBounds);
                // Không vẽ đường kẻ => ẩn border
            }
        }

        private void LoadRoles()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    ROLE,
                    ROLE_ID,
                    PASSWORD_REQUIRED
                FROM DBA_ROLES WHERE COMMON = 'NO'";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Xóa các dòng hiện tại
                        dgvRoles.Rows.Clear();

                        // Gán dữ liệu vào DataGridView
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvRoles.Rows.Add();
                            dgvRoles.Rows[rowIndex].Cells["ROLE"].Value = row["ROLE"];
                            dgvRoles.Rows[rowIndex].Cells["ROLE_ID"].Value = row["ROLE_ID"];
                            dgvRoles.Rows[rowIndex].Cells["PASSWORD_REQUIRED"].Value = row["PASSWORD_REQUIRED"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user list: " + ex.Message);
                }
            }
        }
        private void butAddRole_Click(object sender, EventArgs e)
        {

            AddRole addRole = new AddRole();
            addRole.ShowDialog();

            LoadRoles();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow != null)
            {
                string selectedRole = dgvRoles.CurrentRow.Cells["ROLE"].Value.ToString();
                EditRole editForm = new EditRole(selectedRole);
                editForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a role to edit!");
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a role to delete.");
                return;
            }

            string roleName = dgvRoles.SelectedRows[0].Cells["ROLE"].Value.ToString();

            DialogResult result = MessageBox.Show($"Are you sure you want to delete role '{roleName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"DROP ROLE {roleName}";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Role deleted successfully!");
                    LoadRoles(); // Hàm tự viết để reload danh sách role
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete the role: " + ex.Message);
                }
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvRoles.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["ROLE"].Value != null &&
                    row.Cells["ROLE"].Value.ToString().ToLower().Contains(searchText))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }

        private void butGrantRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow != null)
            {
                string selectedRole = dgvRoles.CurrentRow.Cells["ROLE"].Value.ToString();
                GrantRole grantUserForm = new GrantRole(selectedRole);
                grantUserForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Plese select a role to grant.");
            }
        }

        private void butRevokeRole_Click(object sender, EventArgs e)
        {
            string selectedRole = dgvRoles.CurrentRow.Cells["ROLE"].Value.ToString();
            Revoke revokeRole = new Revoke(selectedRole, "role");
            revokeRole.ShowDialog();
        }
    }
}
