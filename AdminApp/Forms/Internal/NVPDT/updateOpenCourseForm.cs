using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class updateOpenCourseForm : Form
    {
        private readonly string courseOpenID;

        public updateOpenCourseForm(string courseOpenID)
        {
            InitializeComponent();
            this.courseOpenID = courseOpenID;
            this.Load += updateOpenCourseForm_Load;
        }

        private void updateOpenCourseForm_Load(object sender, EventArgs e)
        {
            cmbSemester.Items.Clear();
            cmbSemester.Items.AddRange(new object[] { "1", "2", "3" });

            string query = @"
                SELECT MAMM, MAHP, MAGV, HK, NAM
                FROM admin.v_momon_pdt
                WHERE MAMM = :mamm";

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("mamm", courseOpenID));
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                tbOpenCourseID.Text = reader["MAMM"].ToString();
                                tbCourseID.Text = reader["MAHP"].ToString();
                                tbLetureID.Text = reader["MAGV"].ToString();
                                cmbSemester.SelectedItem = reader["HK"].ToString();
                                cmbSemester.Enabled = false;
                                tbYear.Text = reader["NAM"].ToString();
                                tbYear.Enabled = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butUpdate_Click_1(object sender, EventArgs e)
        {
            string mahp = tbCourseID.Text.Trim();
            string manv = tbLetureID.Text.Trim();
            string yearText = tbYear.Text.Trim();
            string semesterText = cmbSemester.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(mahp) ||
                string.IsNullOrWhiteSpace(manv) ||
                string.IsNullOrWhiteSpace(semesterText) ||
                string.IsNullOrWhiteSpace(yearText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(semesterText, out int hk) || !int.TryParse(yearText, out int nam))
            {
                MessageBox.Show("Học kỳ và năm học phải là số nguyên.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    string checkSemesterYear = "SELECT COUNT(*) FROM admin.v_momon_pdt WHERE HK = :hk AND NAM = :nam";
                    using (OracleCommand checkCmd = new OracleCommand(checkSemesterYear, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("hk", hk));
                        checkCmd.Parameters.Add(new OracleParameter("nam", nam));
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("Học kỳ hoặc năm học không hợp lệ. Vui lòng nhập đúng học kỳ và năm có thể mở môn học!", "Sai học kỳ hoặc năm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"
                        UPDATE admin.v_momon_pdt
                        SET MAHP = :mahp, MAGV = :magv, HK = :hk, NAM = :nam
                        WHERE MAMM = :mamm";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter("mahp", mahp));
                        cmd.Parameters.Add(new OracleParameter("magv", manv));
                        cmd.Parameters.Add(new OracleParameter("hk", hk));
                        cmd.Parameters.Add(new OracleParameter("nam", nam));
                        cmd.Parameters.Add(new OracleParameter("mamm", courseOpenID));

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Cập nhật môn học mở thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không thể cập nhật môn học.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
