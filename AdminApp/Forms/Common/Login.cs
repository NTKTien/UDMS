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
using AdminApp.Forms.Internal.NVCB;
using AdminApp.Forms.Internal.GV;
using AdminApp.Forms.Internal.NVPDT;
using AdminApp.Forms.Internal.NVPKT;
using AdminApp.Forms.Internal.NVPCTSV;
using AdminApp.Forms.Internal.NVTCHC;
using AdminApp.Forms.Internal.TRGĐV;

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
                DataTable dt = OracleHelper.ExecuteQuery("SELECT GRANTED_ROLE FROM USER_ROLE_PRIVS WHERE GRANTED_ROLE NOT IN ('CONNECT', 'RESOURCE', 'SODA_APP')");

                if (dt.Rows.Count > 0)
                {
                    role = dt.Rows[0]["GRANTED_ROLE"].ToString();
                }
                else
                {
                    role = "USER"; 
                }


                GlobalInfo.CurrentUsername = username;
                GlobalInfo.Role = role;
                GlobalInfo.LoginTime = DateTime.Now;

                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //MessageBox.Show("Role hiện tại là: " + role, "Thông báo");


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
                        Student s = new Student();
                        s.Show();
                    }
                    else if (role.Equals("NVCB", StringComparison.OrdinalIgnoreCase))
                    {
                        NVCB nVCB = new NVCB();
                        nVCB.Show();
                    }
                    else if (role.Equals("GV", StringComparison.OrdinalIgnoreCase))
                    {
                        GV gV = new GV();
                        gV.Show();
                    }
                    else if (role.Equals("NV PĐT", StringComparison.OrdinalIgnoreCase))
                    {
                        NVPDT nvpdt = new NVPDT();
                        nvpdt.Show();
                    }
                    else if (role.Equals("NV PKT", StringComparison.OrdinalIgnoreCase))
                    {
                        NVPKT nvpkt = new NVPKT();
                        nvpkt.Show();
                    }
                    else if (role.Equals("NV CTSV", StringComparison.OrdinalIgnoreCase))
                    {
                        NVPCTSV nvpctsv = new NVPCTSV();
                        nvpctsv.Show();
                    }
                    else if (role.Equals("NV TCHC", StringComparison.OrdinalIgnoreCase))
                    {
                        NVTCHC nvtchc = new NVTCHC();
                        nvtchc.Show();
                    }
                    else if (role.Equals("TRGĐV", StringComparison.OrdinalIgnoreCase))
                    {
                        TRGDV trdv = new TRGDV();
                        trdv.Show();
                    }
                    else { }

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
