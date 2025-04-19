using System;
using System.Windows.Forms;

namespace AdminApp.Forms
{
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            btnSystemUsers_Click(this, EventArgs.Empty);
        }

        private void btnSystemUsers_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear(); // Xóa control cũ
            SystemUserControl sysUserCtrl = new SystemUserControl();
            sysUserCtrl.Dock = DockStyle.Fill; // Chiếm toàn bộ panel
            panelContent.Controls.Add(sysUserCtrl); // Thêm vào
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            OracleHelper.CloseConnection();
            Application.Exit();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear(); // Xóa control cũ
            SystemRoleControl sysRoleCtrl = new SystemRoleControl();
            sysRoleCtrl.Dock = DockStyle.Fill; // Chiếm toàn bộ panel
            panelContent.Controls.Add(sysRoleCtrl); // Thêm vào
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            panelContent.Controls.Clear(); // Xóa control cũ
            SystemPrivilegesControl sysPrivilegeCtrl = new SystemPrivilegesControl();
            sysPrivilegeCtrl.Dock = DockStyle.Fill; // Chiếm toàn bộ panel
            panelContent.Controls.Add(sysPrivilegeCtrl); // Thêm vào
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                OracleHelper.CloseConnection(); 

                this.Hide();

                Login loginForm = new Login();
                loginForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
