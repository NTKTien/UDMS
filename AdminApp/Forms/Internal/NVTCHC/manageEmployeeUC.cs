using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVTCHC
{
    public partial class manageEmployeeUC : UserControl
    {
        public manageEmployeeUC()
        {
            InitializeComponent();
        }

        private void butAddUser_Click_1(object sender, EventArgs e)
        {
            addEmployeeForm addEmployeeForm = new addEmployeeForm();
            addEmployeeForm.ShowDialog();
        }

        private void butEdit_Click_1(object sender, EventArgs e)
        {
            updateEmployeeForm updateEmployeeForm = new updateEmployeeForm();
            updateEmployeeForm.ShowDialog();
        }
    }
}
