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
using System.Web.WebSockets;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AdminApp.Forms
{
    public partial class SystemUserControl : UserControl
    {
        public SystemUserControl()
        {
            InitializeComponent();

            // Thiết lập lại viền
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvUsers.GridColor = Color.Black;
            dgvUsers.EnableHeadersVisualStyles = false;
            LoadUsers();
        }

        private DateTime? ConvertToDateTime(object value)
        {
            if (value is DBNull) return null;

            if (value is DateTime dt)
                return dt;

            if (value is DateTimeOffset dto)
                return dto.DateTime;

            return null; // hoặc throw nếu bạn muốn kiểm soát lỗi
        }

        private void LoadUsers()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {

                    conn.Open();
                    string query = @"
                    SELECT 
                        USERNAME,
                        ACCOUNT_STATUS,
                        CREATED,
                        EXPIRY_DATE,
                        LAST_LOGIN
                    FROM DBA_USERS
                    WHERE username NOT IN ('SYS','SYSTEM','DBSNMP','SYSMAN','OUTLN','MDSYS','ORDSYS')
                        AND ORACLE_MAINTAINED != 'Y' AND COMMON = 'NO'";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Xóa dòng hiện tại (nếu có)
                        dgvUsers.Rows.Clear();

                        // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvUsers.Rows.Add();
                            dgvUsers.Rows[rowIndex].Cells["USERNAME"].Value = row["USERNAME"];
                            dgvUsers.Rows[rowIndex].Cells["ACCOUNT_STATUS"].Value = row["ACCOUNT_STATUS"];

                            dgvUsers.Rows[rowIndex].Cells["CREATED"].Value = ConvertToDateTime(row["CREATED"]);
                            dgvUsers.Rows[rowIndex].Cells["EXPIRY_DATE"].Value = ConvertToDateTime(row["EXPIRY_DATE"]);
                            dgvUsers.Rows[rowIndex].Cells["LAST_LOGIN"].Value = ConvertToDateTime(row["LAST_LOGIN"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user list: " + ex.Message);
                }
            }
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            AddUser addUserForm = new AddUser();
            addUserForm.ShowDialog(); // Dùng ShowDialog để form mở dạng modal

            LoadUsers();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                string selectedUsername = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

                if (selectedUsername == GlobalInfo.CurrentUsername)
                {
                    MessageBox.Show("You are not authorized to edit your own account.");
                    return;
                }

                EditUser editForm = new EditUser(selectedUsername);
                editForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a role to edit!");
            }
        }

        private void butDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a role to delete!");
                return;
            }

            string username = dgvUsers.SelectedRows[0].Cells["USERNAME"].Value.ToString();

            if (username == GlobalInfo.CurrentUsername)
            {
                MessageBox.Show("You are not authorized to delete your own account.");
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete user '{username}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"DROP USER {username} CASCADE";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User deleted successfully!");
                    LoadUsers(); // Hàm reload danh sách users
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete the user: " + ex.Message);
                }
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["USERNAME"].Value != null &&
                    row.Cells["USERNAME"].Value.ToString().ToLower().Contains(searchText))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }

        private void butGrantUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                string selectedUsername = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

                if (selectedUsername == GlobalInfo.CurrentUsername)
                {
                    MessageBox.Show("You are not authorized to grant privileges your own account.");
                    return;
                }

                GrantUser grantUserForm = new GrantUser(selectedUsername);
                grantUserForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a user to grant!");
            }
        }

        private void butRevokeUser_Click(object sender, EventArgs e)
        {
            string selectedUsername = dgvUsers.CurrentRow.Cells["USERNAME"].Value.ToString();

            if (selectedUsername == GlobalInfo.CurrentUsername)
            {
                MessageBox.Show("You are not authorized to delete privileges your own account.");
                return;
            }

            Revoke revokeUser = new Revoke(selectedUsername, "user");
            revokeUser.ShowDialog();
        }
    }
    
}
    
