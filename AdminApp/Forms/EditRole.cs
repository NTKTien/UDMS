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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AdminApp.Forms
{
    public partial class EditRole : Form
    {
        private string selectedRole;
        public EditRole(string role)
        {
            InitializeComponent();
            selectedRole = role;
            tbRole.Text = selectedRole;
            tbRole.Enabled = false; // Không cho sửa username
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            string roleName = tbRole.Text.Trim();
            string password = tbPass.Text;

            if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.");
                return;
            }

            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"ALTER ROLE {roleName} IDENTIFIED BY \"{password}\"";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cập nhật mật khẩu cho role thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
    }
}
