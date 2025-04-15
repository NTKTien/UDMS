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

            // Kiểm tra các trường đã nhập chưa
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Role.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                OracleHelper.SetConnection(username, password);

                // Kiểm tra kết nối bằng cách chạy query đơn giản
                OracleHelper.ExecuteQuery("SELECT 1 FROM DUAL");

                // Thành công -> mở form chính
                this.Hide();
                UserManagementForm mainForm = new UserManagementForm();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.\nChi tiết: " + ex.Message,
                                "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form
        }
    }
}
