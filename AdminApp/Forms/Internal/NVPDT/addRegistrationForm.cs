using AdminApp.Utils;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class addRegistrationForm : Form
    {
        // Constructor không cần nhận studentID nữa vì user sẽ nhập
        public addRegistrationForm()
        {
            InitializeComponent();
            // Để trống để user nhập
            tbStudentID.Text = "";
        }

        private void butCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            string masv = tbStudentID.Text.Trim(); // Lấy từ input của user
            string mamm = tbCourseOfferingID.Text.Trim();

            // Kiểm tra input rỗng
            if (string.IsNullOrWhiteSpace(masv))
            {
                MessageBox.Show("Please enter the student ID.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(mamm))
            {
                MessageBox.Show("Please enter the course offering ID.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();

                    // Kiểm tra sinh viên có tồn tại không
                    string checkStudent = "SELECT COUNT(*) FROM admin.sinhvien WHERE masv = :masv";
                    using (OracleCommand cmdCheckStudent = new OracleCommand(checkStudent, conn))
                    {
                        cmdCheckStudent.Parameters.Add(new OracleParameter("masv", masv));
                        int studentCount = Convert.ToInt32(cmdCheckStudent.ExecuteScalar());
                        if (studentCount == 0)
                        {
                            MessageBox.Show("The student ID does not exist in the system.", "Invalid Student", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Kiểm tra MAMM có tồn tại không
                    string checkMM = "SELECT COUNT(*) FROM admin.v_momon_pdt WHERE MAMM = :mamm";
                    using (OracleCommand cmdCheck = new OracleCommand(checkMM, conn))
                    {
                        cmdCheck.Parameters.Add(new OracleParameter("mamm", mamm));
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count == 0)
                        {
                            MessageBox.Show("The course offering ID does not exist.", "Invalid Course", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                            MessageBox.Show("This student has already registered for this course.", "Duplicate Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Kiểm tra môn học có được mở trong học kỳ hiện tại không
                    string checkAvailable = "SELECT COUNT(*) FROM ADMIN.v_momon_pdt WHERE MAMM = :mamm";
                    using (OracleCommand checkCmd = new OracleCommand(checkAvailable, conn))
                    {
                        checkCmd.Parameters.Add(new OracleParameter("mamm", mamm));
                        int available = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (available == 0)
                        {
                            MessageBox.Show("This course is not offered in the current semester.", "Course Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Tiến hành thêm vào bảng DANGKY
                    string insertQuery = @"INSERT INTO ADMIN.DANGKY (MASV, MAMM) VALUES (:masv, :mamm)";

                    using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.Add(new OracleParameter("masv", masv));
                        insertCmd.Parameters.Add(new OracleParameter("mamm", mamm));

                        int rows = insertCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Course registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Unable to register for the course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                // Xử lý các lỗi Oracle thành thông báo dễ hiểu
                switch (ex.Number)
                {
                    case 1: // Unique constraint violation
                        MessageBox.Show("This student has already registered for this course.", "Duplicate Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    case 2291: // Foreign key constraint violation  
                        MessageBox.Show("Invalid student or course information.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    case 1400: // Cannot insert null
                        MessageBox.Show("Please complete all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    case 12545: // Connection error
                    case 12514:
                        MessageBox.Show("Cannot connect to the database. Please try again later.", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show("An error occurred during registration. Please try again.", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred. Please contact the administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
