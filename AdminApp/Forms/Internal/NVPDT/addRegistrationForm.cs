using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class addRegistrationForm : Form
    {
        private readonly string studentID;

        // Constructor nhận mã sinh viên
        public addRegistrationForm(string studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
            tbStudentID.Text = studentID;
            tbStudentID.ReadOnly = true; // Không cho sửa
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butSave_Click_1(object sender, EventArgs e)
        {
            string masv = studentID;
            string mamm = tbOpenCourseID.Text.Trim();

            if (string.IsNullOrWhiteSpace(mamm))
            {
                MessageBox.Show("Vui lòng nhập Mã Môn học mở.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra MAMM có tồn tại không
                    string checkMM = "SELECT COUNT(*) FROM admin.v_momon_pdt WHERE MAMM = :mamm";
                    using (OracleCommand cmdCheck = new OracleCommand(checkMM, conn))
                    {
                        cmdCheck.Parameters.Add(new OracleParameter("mamm", mamm));
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("Mã môn học mở không tồn tại.", "Lỗi mã môn học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Kiểm tra MASV + MAMM đã tồn tại chưa trong DANGKY
                    string checkDuplicate = "SELECT COUNT(*) FROM admin.dangky WHERE masv = :masv AND mamm = :mamm";
                    using (OracleCommand checkDupCmd = new OracleCommand(checkDuplicate, conn))
                    {
                        checkDupCmd.Parameters.Add(new OracleParameter("masv", masv));
                        checkDupCmd.Parameters.Add(new OracleParameter("mamm", mamm));
                        int exists = Convert.ToInt32(checkDupCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show("Sinh viên này đã đăng ký môn học này rồi!", "Trùng đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string checkQuery = "SELECT COUNT(*) FROM ADMIN.DANGKY WHERE MAMM = :newMamm";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("newMamm", mamm));
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists != 1)
                        {
                            MessageBox.Show("Môn này không được mở ở học kỳ hiện tại", "Môn chưa mở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Tiến hành thêm vào bảng DANGKY
                    string insertQuery = @"
            INSERT INTO ADMIN.DANGKY (MASV, MAMM)
            VALUES (:masv, :mamm)";

                    using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.Add(new OracleParameter("masv", masv));
                        insertCmd.Parameters.Add(new OracleParameter("mamm", mamm));

                        int rows = insertCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Thêm đăng ký thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không thể thêm đăng ký.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                // Bắt lỗi vi phạm ràng buộc duy nhất
                if (ex.Number == 1)
                {
                    MessageBox.Show("Đăng ký bị trùng! Sinh viên này đã học môn này!", "Lỗi trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi Oracle: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
