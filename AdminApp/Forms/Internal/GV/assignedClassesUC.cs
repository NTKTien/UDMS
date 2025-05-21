using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.GV
{
    public partial class assignedClassesUC : UserControl
    {
        public assignedClassesUC()
        {
            InitializeComponent();

            dgvAssignedClasses.Rows.Add(
                "1",                 // No
                "SV00002",           // Student ID
                "Ông Trường Úc",     // FullName
                "Nam",               // Sex
                "11/02/2001",        // Date of Birth
                "0340513385",        // Phone Number
                "CNTT",              // Faculty
                "Đang học"           // Status
            );
        }

        private void butViewScore_Click(object sender, EventArgs e)
        {
            scoreForm scoreForm = new scoreForm();
            scoreForm.ShowDialog();
        }
    }
}
