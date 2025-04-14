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
    public partial class SystemUserControl : UserControl
    {
        public SystemUserControl()
        {
            InitializeComponent();
            LoadUserRoles();

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadUserRoles()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
            SELECT 
                GRANTEE AS USERNAME,
                GRANTED_ROLE,
                ADMIN_OPTION,
                DEFAULT_ROLE,
                INHERITED
            FROM DBA_ROLE_PRIVS";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Thiết lập đường kẻ cho cả dọc và ngang
                        dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.Single; // Đường kẻ đơn giản cả ngang và dọc
                        dgvUsers.GridColor = Color.Black; // Màu của đường kẻ (có thể thay đổi màu sắc)
                        dgvUsers.DefaultCellStyle.SelectionBackColor = Color.LightBlue; // Màu nền khi chọn ô
                        dgvUsers.DefaultCellStyle.SelectionForeColor = Color.Black; // Màu chữ khi chọn ô

                        // Thiết lập đường kẻ cho tiêu đề cột và tiêu đề dòng
                        dgvUsers.RowHeadersVisible = false; // Ẩn tiêu đề dòng nếu không cần thiết
                        dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single; // Đường kẻ ở tiêu đề cột
                        dgvUsers.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single; // Đường kẻ ở tiêu đề dòng

                        // Xóa các dòng hiện tại trong DataGridView
                        dgvUsers.Rows.Clear();

                        // Thêm các dòng mới vào DataGridView
                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvUsers.Rows.Add();  // Thêm một dòng mới
                            dgvUsers.Rows[rowIndex].Cells["USERNAME"].Value = row["USERNAME"];
                            dgvUsers.Rows[rowIndex].Cells["GRANTED_ROLE"].Value = row["GRANTED_ROLE"];
                            dgvUsers.Rows[rowIndex].Cells["ADMIN_OPTION"].Value = row["ADMIN_OPTION"];
                            dgvUsers.Rows[rowIndex].Cells["DEFAULT_ROLE"].Value = row["DEFAULT_ROLE"];
                            dgvUsers.Rows[rowIndex].Cells["INHERITED"].Value = row["INHERITED"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối DB: " + ex.Message);
                }
            }
        }


    }
}
    
