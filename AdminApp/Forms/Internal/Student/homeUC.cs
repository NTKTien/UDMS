using AdminApp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdminApp.Forms.Internal.Student;

namespace AdminApp.Forms.Internal
{
    public partial class homeUC : UserControl
    {
        public homeUC()
        {
            InitializeComponent();

            textFullName.Text = GlobalInfo.CurrentUsername;
            textRole.Text = GlobalInfo.Role;
            textLoginDate.Text = GlobalInfo.LoginTime.ToString("dd/MM/yyyy HH:mm:ss");

            tableLayoutPanel1.Parent = homeImg;
            tableLayoutPanel1.BackColor = Color.Transparent;
        }

        private void butNotify_Click(object sender, EventArgs e)
        {
            Notify notify = new Notify();
            notify.ShowDialog();
        }
    }
}
