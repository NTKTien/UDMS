using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPCTSV
{
    public partial class manageStudentSUC : UserControl
    {
        public manageStudentSUC()
        {
            InitializeComponent();
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addStudentForm addStudent = new addStudentForm();
            addStudent.ShowDialog();

        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            updateStudentForm updateStudent = new updateStudentForm();
            updateStudent.ShowDialog();
        }
    }
}
