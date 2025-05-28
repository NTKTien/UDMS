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

namespace AdminApp.Forms.Internal
{
    public partial class profileSVUC : UserControl
    {
        public profileSVUC()
        {
            InitializeComponent();
            loadProfile();
        }

        public void loadProfile()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT * FROM admin.SINHVIEN";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count == 1)
                        {
                            // Gán dữ liệu thủ công vào các cột đã thiết kế sẵn trong Designer
                            foreach (DataRow row in dt.Rows)
                            {
                                this.tbStudentID.Text = row["MASV"].ToString();
                                this.tbFullName.Text = row["HOTEN"].ToString();
                                this.tbGender.Text = row["PHAi"].ToString();
                                this.tbBirth.Text = Convert.ToDateTime(row["NGSINH"]).ToString("dd/MM/yyyy");
                                this.tbAddress.Text = row["DCHI"].ToString();
                                this.tbPhoneNumber.Text = row["DT"].ToString();
                                this.tbFaculty.Text = row["KHOA"].ToString();
                                this.tbStatus.Text= row["TINHTRANG"].ToString();
                            }
                        }
                        
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load user: " + ex.Message);
                }
            }
        }

        private void butSave_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    string procName = "ADMIN.P_UPDATE_SINHVIEN";

                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        string v_dt = this.tbPhoneNumber.Text;
                        string v_dchi = this.tbAddress.Text;

                        cmd.Parameters.Add("v_dt", OracleDbType.Varchar2).Value = v_dt;
                        cmd.Parameters.Add("v_dchi", OracleDbType.Varchar2).Value = v_dchi;

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Fields updated successfully.", "Success");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to update fields: " + ex.Message, "Error");
                }

            }
        }
    }
}
