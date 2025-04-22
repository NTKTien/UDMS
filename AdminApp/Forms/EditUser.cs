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
    public partial class EditUser : Form
    {
        private string selectedUsername;
        public EditUser(string username)
        {
            InitializeComponent();
            selectedUsername = username;
            tbUsername.Text = selectedUsername;
            tbUsername.Enabled = false; // Không cho sửa username
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = tbPass.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter new password!");
                return;
            }

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"ALTER USER {username} IDENTIFIED BY \"{password}\"";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Update password successfully!");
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

