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

namespace AdminApp.Forms
{
    public partial class GrantRole : Form
    {
        private string selectedRolename;

        public GrantRole(string Rolename)
        {
            InitializeComponent();
            selectedRolename = Rolename;
            tbRolenameGrant.Text = selectedRolename;
            tbRolenameGrant.Enabled = false;

            cmbObjectTypeGrantRole.Items.AddRange(new object[] {
                "Table", "View", "Stored Procedure", "Function"
            });

            cmbObjectTypeGrantRole.SelectedIndexChanged += cmbObjectTypeGrantRole_SelectedIndexChanged;
            cmbObjectGrantRole.SelectedIndexChanged += cmbObjectGrantRole_SelectedIndexChanged;
            cmbPrivilegesGrantRole.SelectedIndexChanged += cmbPrivilegesGrantRole_SelectedIndexChanged;
            butConfirmGrantRole.Click += butConfirmGrantRole_Click;
            butCancelGrantRole.Click += butCancelGrantRole_Click;
        }

        private void butCancelGrantRole_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbObjectTypeGrantRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbObjectTypeGrantRole.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedType)) return;

            cmbObjectGrantRole.Items.Clear();
            cmbPrivilegesGrantRole.Items.Clear();
            cmbColumnsGrantRole.Items.Clear();
            cmbObjectGrantRole.Enabled = true;
            cmbPrivilegesGrantRole.Enabled = false;
            cmbColumnsGrantRole.Enabled = false;

            switch (selectedType)
            {
                case "Table":
                case "View":
                    LoadObjectsByType(selectedType);
                    cmbPrivilegesGrantRole.Enabled = true;
                    cmbPrivilegesGrantRole.Items.AddRange(new object[] {
                        "ALL", "SELECT", "INSERT", "UPDATE", "DELETE"
                    });
                    break;

                case "Stored Procedure":
                case "Function":
                    LoadObjectsByType(selectedType);
                    break;
            }
        }

        private void cmbObjectGrantRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbColumnsGrantRole.Items.Clear();
            cmbColumnsGrantRole.Enabled = false;
        }

        private void cmbPrivilegesGrantRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string privilege = cmbPrivilegesGrantRole.SelectedItem?.ToString();
            string objectName = cmbObjectGrantRole.SelectedItem?.ToString();
            string objectType = cmbObjectTypeGrantRole.SelectedItem?.ToString();

            if (privilege == "UPDATE" && (objectType == "Table" || objectType == "View") && !string.IsNullOrEmpty(objectName))
            {
                cmbColumnsGrantRole.Items.Clear();
                cmbColumnsGrantRole.Enabled = true;

                cmbColumnsGrantRole.Items.Add("ALL");
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT column_name FROM all_tab_columns WHERE table_name = :name";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("name", objectName.ToUpper()));
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbColumnsGrantRole.Items.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            else
            {
                cmbColumnsGrantRole.Items.Clear();
                cmbColumnsGrantRole.Enabled = false;
            }
        }

        private void LoadObjectsByType(string objectType)
        {
            cmbObjectGrantRole.Items.Clear();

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
                        MessageBox.Show("Invalid object type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }


                if (query == null) return;

                using (OracleCommand cmd = new OracleCommand(query, conn))
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbObjectGrantRole.Items.Add(reader.GetString(0));
                    }
                }
            }
        }

        private void GrantPrivilege(string Rolename, string privilege, string objectName, string column)
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                conn.Open();

                string sql;
                if (!string.IsNullOrEmpty(column) && column != "ALL")
                {
                    sql = $"GRANT {privilege} ({column}) ON {objectName} TO {Rolename}";
                }
                else
                {
                    sql = $"GRANT {privilege} ON {objectName} TO {Rolename}";
                }

                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void butConfirmGrantRole_Click(object sender, EventArgs e)
        {
            try
            {
                string Rolename = tbRolenameGrant.Text.Trim();
                string objectType = cmbObjectTypeGrantRole.SelectedItem?.ToString();
                string objectName = cmbObjectGrantRole.SelectedItem?.ToString();
                string privilege = cmbPrivilegesGrantRole.SelectedItem?.ToString() == "ALL" ? "SELECT, INSERT, UPDATE, DELETE" : cmbPrivilegesGrantRole.SelectedItem?.ToString();
                string column = cmbColumnsGrantRole.SelectedItem?.ToString();

                if (objectType == "Function" || objectType == "Stored Procedure")
                {
                    privilege = "EXECUTE";
                }

                if (string.IsNullOrEmpty(objectType) || string.IsNullOrEmpty(objectName))
                {
                    MessageBox.Show("Please choose object type and onject!", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(privilege))
                {
                    MessageBox.Show("Please choose privilege!", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                GrantPrivilege(Rolename, privilege, objectName, column);

                MessageBox.Show("Granting success!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Granting failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
    }
}
