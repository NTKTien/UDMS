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
        }

        private void butViewScore_Click_1(object sender, EventArgs e)
        {
            scoreForm scoreForm = new scoreForm();
            scoreForm.ShowDialog();
        }
    }
}
