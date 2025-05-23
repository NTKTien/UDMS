using AdminApp.Forms.Internal.NVPCTSV;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPDT
{
    public partial class manageRegistrationUC : UserControl
    {
        public manageRegistrationUC()
        {
            InitializeComponent();
        }


        private void butAddUser_Click(object sender, EventArgs e)
        {
            addRegistrationForm addRegistrationForm = new addRegistrationForm();
            addRegistrationForm.ShowDialog();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            updateRegistrationForm updateRegistrationForm = new updateRegistrationForm();
            updateRegistrationForm.ShowDialog();
        }
    }
}
