using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class addCoursesForm : Form
    {
        public addCoursesForm()
        {
            InitializeComponent();
            this.Load += addCoursesForm_Load;
        }

        private void addCoursesForm_Load(object sender, EventArgs e)
        {
            // Xác định tháng hiện tại
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string semester = "";

            if (month >= 9 && month <= 12)
                semester = "3";
            else if (month >= 1 && month <= 4)
                semester = "1";
            else if (month >= 5 && month <= 8)
                semester = "2";

            tbSemester.Text = semester;
            tbSemester.Enabled = false; // Không cho chọn
            tbOpenCourseID.ReadOnly = false;
            tbYear.Text = year.ToString();
            lbYear.Enabled = false;

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string getMaxMamm = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(MAMM, 3))), 0) + 1 FROM admin.v_momon_pdt";
                    using (OracleCommand cmd = new OracleCommand(getMaxMamm, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        int nextId = Convert.ToInt32(result);
                        tbOpenCourseID.Text = "MM" + nextId.ToString("D4");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo mã môn học mở: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            string mamm = tbOpenCourseID.Text.Trim();
            string mahp = tbCourseID.Text.Trim();
            string magv = tbLetureID.Text.Trim();

            if (string.IsNullOrWhiteSpace(mamm) ||
                string.IsNullOrWhiteSpace(mahp) ||
                string.IsNullOrWhiteSpace(magv))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng MAMM
                    string checkMamm = "SELECT COUNT(*) FROM admin.v_momon_pdt WHERE MAMM = :mamm";
                    using (OracleCommand checkCmd = new OracleCommand(checkMamm, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("mamm", mamm));
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Mã môn đã tồn tại, vui lòng nhập mã khác!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Kiểm tra xem semester và năm có hợp lệ không (so sánh với các giá trị hiện có trong bảng)
                    string checkSemesterYear = "SELECT COUNT(*) FROM admin.v_momon_pdt WHERE HK = :hk AND NAM = :nam";
                    using (OracleCommand checkCmd = new OracleCommand(checkSemesterYear, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("hk", tbSemester.Text));
                        checkCmd.Parameters.Add(new OracleParameter("nam", tbYear.Text));
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("Học kỳ hoặc năm học không hợp lệ. Vui lòng nhập đúng học kỳ và năm có thể mở môn học!", "Sai học kỳ hoặc năm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO admin.v_momon_pdt (MAMM, MAHP, MAGV, HK, NAM)
                        VALUES (:mamm, :mahp, :magv, :hk, :nam)";

                    using (OracleCommand cmd = new OracleCommand(insertQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("mamm", mamm));
                        cmd.Parameters.Add(new OracleParameter("mahp", mahp));
                        cmd.Parameters.Add(new OracleParameter("magv", magv));
                        cmd.Parameters.Add(new OracleParameter("hk", tbSemester.Text));
                        cmd.Parameters.Add(new OracleParameter("nam", tbYear.Text));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm môn học mở thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    MessageBox.Show("Mã môn đã tồn tại, vui lòng nhập mã khác!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Number == 2291)
                {
                    MessageBox.Show("Mã học phần hoặc giảng viên không tồn tại trong hệ thống!", "Lỗi ràng buộc khóa ngoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi Oracle: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}