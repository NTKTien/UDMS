using AdminApp.Forms.Internal.Student;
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

namespace AdminApp.Forms.Internal.Student
{
    public partial class Notify : Form
    {
        public Notify()
        {
            InitializeComponent();
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT NOIDUNG FROM admin.THONGBAO ORDER BY ID";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            dgvNotify.Rows.Clear(); 

                            int no = 1;
                            while (reader.Read())
                            {
                                string content = reader["NOIDUNG"].ToString();
                                dgvNotify.Rows.Add(no, content);
                                no++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notifications: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void butExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

    
