using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using AdminApp.Utils;
using System.Collections.Specialized;

namespace AdminApp.Forms
{
    public partial class GrantUser : Form
    {
        private string selectedUsername;

        public GrantUser(string username)
        {
            InitializeComponent();
            selectedUsername = username;
            tbUsernameGrant.Text = selectedUsername;
            tbUsernameGrant.Enabled = false;

            cmbObjectTypeGrantUser.Items.AddRange(new object[] {
                "Role", "Table", "View", "Stored Procedure", "Function"
            });

            cmbObjectTypeGrantUser.SelectedIndexChanged += cmbObjectTypeGrantUser_SelectedIndexChanged;
            cmbObjectGrantUser.SelectedIndexChanged += cmbObjectGrantUser_SelectedIndexChanged;
            butConfirmGrantUser.Click += butConfirmGrantUser_Click;
            butCancelGrantUser.Click += butCancelGrantUser_Click;
        }

        private void butCancelGrantUser_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbObjectTypeGrantUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbObjectTypeGrantUser.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedType)) return;

            cmbObjectGrantUser.Items.Clear();
            cmbPrivilegesGrantUser.Items.Clear();
            cmbColumnsGrantUser.Items.Clear();
            cmbObjectGrantUser.Enabled = true;
            cmbPrivilegesGrantUser.Enabled = true;
            cmbColumnsGrantUser.Enabled = true;

            switch (selectedType)
            {
                case "Role":
                    cmbPrivilegesGrantUser.Enabled = false;
                    cmbColumnsGrantUser.Enabled = false;
                    LoadRoles();
                    break;

                case "Table":
                case "View":
                    LoadObjectsByType(selectedType);
                    cmbPrivilegesGrantUser.Items.AddRange(new object[] {
                        "ALL", "SELECT", "INSERT", "UPDATE", "DELETE"
                    });
                    break;

                case "Stored Procedure":
                case "Function":
                    LoadObjectsByType(selectedType);
                    cmbPrivilegesGrantUser.Enabled = false;
                    cmbColumnsGrantUser.Enabled = false;
                    break;
            }
        }

        private void cmbObjectGrantUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedObject = cmbObjectGrantUser.SelectedItem?.ToString();
            string selectedType = cmbObjectTypeGrantUser.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedObject) || string.IsNullOrEmpty(selectedType)) return;

            if (selectedType == "Table" || selectedType == "View")
            {
                cmbColumnsGrantUser.Items.Clear();

                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT column_name FROM all_tab_columns WHERE table_name = :name";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", selectedObject.ToUpper()));
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbColumnsGrantUser.Items.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
        }

        private void LoadRoles()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                conn.Open();
                string query = "SELECT role FROM dba_roles";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbObjectGrantUser.Items.Add(reader.GetString(0));
                    }
                }
            }
        }

        private void LoadObjectsByType(string objectType)
        {
            cmbObjectGrantUser.Items.Clear();

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                conn.Open();
                string query = "";

                switch (objectType)
                {
                    case "Table":
                        query = "SELECT table_name FROM user_tables";
                        break;
                    case "View":
                        query = "SELECT view_name FROM user_views";
                        break;
                    case "Stored Procedure":
                        query = "SELECT object_name FROM user_procedures WHERE object_type = 'PROCEDURE'";
                        break;
                    case "Function":
                        query = "SELECT object_name FROM user_procedures WHERE object_type = 'FUNCTION'";
                        break;
                    default:
                        MessageBox.Show("Loại đối tượng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // hoặc return sớm để không thực hiện query
                }


                if (query == null) return;

                using (OracleCommand cmd = new OracleCommand(query, conn))
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbObjectGrantUser.Items.Add(reader.GetString(0));
                    }
                }
            }
        }

        private void GrantRoleToUser(string username, string roleName, bool withGrantOption)
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                conn.Open();
                string sql = $"GRANT {roleName} TO {username}";
                if (withGrantOption) sql += " WITH ADMIN OPTION";

                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void GrantPrivilege(string username, string privilege, string objectName, string column, bool withGrantOption)
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                conn.Open();

                string sql;
                if (!string.IsNullOrEmpty(column))
                {
                    sql = $"GRANT {privilege} ({column}) ON {objectName} TO {username}";
                }
                else
                {
                    sql = $"GRANT {privilege} ON {objectName} TO {username}";
                }

                if (withGrantOption) sql += " WITH GRANT OPTION";

                MessageBox.Show(sql, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void butConfirmGrantUser_Click(object sender, EventArgs e)
        {
            try
            {
                string username = tbUsernameGrant.Text.Trim();
                string objectType = cmbObjectTypeGrantUser.SelectedItem?.ToString();
                string objectName = cmbObjectGrantUser.SelectedItem?.ToString();
                string privilege = cmbPrivilegesGrantUser.SelectedItem?.ToString() == "ALL" ? "SELECT, INSERT, UPDATE, DELETE" : cmbPrivilegesGrantUser.SelectedItem?.ToString();
                string column = cmbColumnsGrantUser.SelectedItem?.ToString();
                bool withGrantOption = cbWithGrantOptionUser.Checked;

                if (string.IsNullOrEmpty(objectType) || string.IsNullOrEmpty(objectName))
                {
                    MessageBox.Show("Vui lòng chọn loại và tên đối tượng!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (objectType == "Role")
                {
                    GrantRoleToUser(username, objectName, withGrantOption);
                }
                else
                {
                    if (string.IsNullOrEmpty(privilege))
                    {
                        MessageBox.Show("Vui lòng chọn quyền!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    GrantPrivilege(username, privilege, objectName, column, withGrantOption);
                }

                MessageBox.Show("Cấp quyền thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cấp quyền:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
