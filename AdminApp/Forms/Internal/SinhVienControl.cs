using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal
{
    public partial class SinhVienControl : UserControl
    {
        public SinhVienControl()
        {
            InitializeComponent();
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            OracleHelper.CloseConnection();
            Application.Exit();
        }

    }
}
