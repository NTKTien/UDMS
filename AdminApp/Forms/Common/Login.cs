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
using System.Web.UI.HtmlControls;
using System.Windows.Forms;
using AdminApp.Forms.Internal;

namespace AdminApp.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void butLogin_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = tbPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Username and Password!",
                                "Missing fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Thiết lập kết nối với Oracle
                OracleHelper.SetConnection(username, password);

                // Kiểm tra kết nối bằng câu lệnh đơn giản
                OracleHelper.ExecuteNonQuery("SELECT 1 FROM DUAL");

                string role = "";
                DataTable dt = OracleHelper.ExecuteQuery("SELECT ROLE FROM SESSION_ROLES");

                if (dt.Rows.Count > 0)
                {
                    role = dt.Rows[0]["ROLE"].ToString();
                }
                else
                {
                    role = "USER"; // Mặc định nếu không có role
                }


                GlobalInfo.CurrentUsername = username;
                GlobalInfo.Role = role;
                GlobalInfo.LoginTime = DateTime.Now;

                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                this.Hide();

                if (role.Equals("PDB_DBA", StringComparison.OrdinalIgnoreCase))
                {
                    UserManagementForm userForm = new UserManagementForm();
                    userForm.Show();
                }
                else
                {

                    if (role.Equals("SV", StringComparison.OrdinalIgnoreCase))
                    {
                        string query = "SELECT HOTEN FROM pdb_admin.SINHVIEN WHERE MASV = :username";
                        var dtHoten = OracleHelper.ExecuteQuery(query, new OracleParameter(":username", username));
                        if (dtHoten.Rows.Count > 0)
                        {
                            GlobalInfo.FullName = dtHoten.Rows[0]["HOTEN"].ToString();
                        }
                        else
                        {
                            GlobalInfo.FullName = "";
                        }
                    }
                    else
                    {
                        string query = "SELECT HOTEN FROM pdb_admin.NHANVIEN WHERE MANV = :username";
                        var dtHoten = OracleHelper.ExecuteQuery(query, new OracleParameter(":username", username));
                        if (dtHoten.Rows.Count > 0)
                        {
                            GlobalInfo.FullName = dtHoten.Rows[0]["HOTEN"].ToString();
                        }
                        else
                        {
                            GlobalInfo.FullName = "";
                        }
                    }

                    Student s = new Student();
                    s.Show();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid username, password, or container name.\n\nDetail: " + ex.Message,
                                "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void butExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
