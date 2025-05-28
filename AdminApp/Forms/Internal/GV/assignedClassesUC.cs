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

namespace AdminApp.Forms.Internal.GV
{
    public partial class assignedClassesUC : UserControl
    {
        public assignedClassesUC()
        {
            InitializeComponent();
            loadStudent();
        }

        public void loadStudent()
        {
            using (OracleConnection conn = new OracleConnection(GlobalInfo.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"select * from admin.v_momon_gv";

                    using (OracleDataAdapter adapter = new OracleDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvAssignedClasses.Rows.Clear();

                        int index = 1;

                        foreach (DataRow row in dt.Rows)
                        {
                            int rowIndex = dgvAssignedClasses.Rows.Add();
                            dgvAssignedClasses.Rows[rowIndex].Cells["No"].Value = index++;
                            dgvAssignedClasses.Rows[rowIndex].Cells["classID"].Value = row["MAMM"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["courseID"].Value = row["MAHP"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["Semester"].Value = row["HK"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["Year"].Value = row["NAM"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["courseName"].Value = row["TENHP"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["credits"].Value = row["SOTC"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["theoryHours"].Value = row["STLT"];
                            dgvAssignedClasses.Rows[rowIndex].Cells["practiceHours"].Value = row["STTH"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading the assigned classes: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void butViewScore_Click_1(object sender, EventArgs e)
        {
            if (dgvAssignedClasses.CurrentRow != null)
            {
                string selectedClassID = dgvAssignedClasses.CurrentRow.Cells["classID"].Value.ToString();
                string selectedCourseID = dgvAssignedClasses.CurrentRow.Cells["courseID"].Value.ToString();

                scoreForm scoreForm = new scoreForm(selectedClassID, selectedCourseID);
                scoreForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a class before attempting to view scores.",
                    "No Class Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = textSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvAssignedClasses.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["fullName"].Value != null &&
                    row.Cells["fullName"].Value.ToString().ToLower().Contains(searchText))
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }
    }
}
