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
    public partial class AddRole : Form
    {
        public AddRole()
        {
            InitializeComponent();
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butAdd_Click(object sender, EventArgs e)
        {
            string roleName = tbRole.Text.Trim();
            string password = tbPass.Text;

            if (string.IsNullOrWhiteSpace(roleName))
            {
                MessageBox.Show("Role must not be null.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query;

                    if (!string.IsNullOrWhiteSpace(password))
                        query = $"CREATE ROLE {roleName} IDENTIFIED BY \"{password}\"";
                    else
                        query = $"CREATE ROLE {roleName} NOT IDENTIFIED";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"Create role {roleName} successfully!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
