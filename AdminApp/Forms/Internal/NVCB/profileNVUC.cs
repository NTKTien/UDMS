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

namespace AdminApp.Forms.Internal.NVCB
{
    public partial class profileNVUC : UserControl
    {
        public profileNVUC()
        {
            InitializeComponent();
        }

        private void profileNVUC_Load(object sender, EventArgs e)
        {
            string manv = GlobalInfo.CurrentUsername; // Lấy mã nhân viên đang đăng nhập

            string query = @"
                SELECT MANV, HOTEN, PHAI, TO_CHAR(NGSINH, 'YYYY-MM-DD') AS NGSINH,
                       LUONG, PHUCAP, MADV, DT
                FROM admin.v_nhanvien_nvcb
                ";

            try
            {
                DataTable dt = OracleHelper.ExecuteQuery(query, new Oracle.ManagedDataAccess.Client.OracleParameter(":manv", manv));

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    tbEmployeeID.Text = row["MANV"].ToString();
                    tbFullName.Text = row["HOTEN"].ToString();
                    tbGender.Text = row["PHAI"].ToString();
                    tbBirth.Text = row["NGSINH"].ToString();
                    tbSalary.Text = row["LUONG"].ToString();
                    tbAllowance.Text = row["PHUCAP"].ToString();
                    tbDepartment.Text = row["MADV"].ToString();
                    tbPhoneNumber.Text = row["DT"].ToString();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin nhân viên.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải hồ sơ: " + ex.Message);
            }
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            string phone = tbPhoneNumber.Text.Trim();

            // Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra độ dài và chỉ chứa số
            if (phone.Length != 10 || !phone.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải đúng 10 chữ số và chỉ chứa số!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string query = "UPDATE admin.v_nhanvien_nvcb SET DT = :phone";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("phone", phone));

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Cập nhật số điện thoại thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Visible = false; // Ẩn UserControl để "trở về"
        }
    }
}
