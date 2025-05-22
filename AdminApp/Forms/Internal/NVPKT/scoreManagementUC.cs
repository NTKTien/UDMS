using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.NVPKT
{
    public partial class scoreManagementUC : UserControl
    {
        public scoreManagementUC()
        {
            InitializeComponent();
        }

        private void butUpdateScore_Click(object sender, EventArgs e)
        {
            updateScoreForm updateScore = new updateScoreForm();
            updateScore.ShowDialog();
        }
    }
}
