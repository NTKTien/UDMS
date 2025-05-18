using AdminApp.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal

{
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
            LoadForm();
        }

        private void LoadForm()
        {
            textFullName.Text = GlobalInfo.FullName;
            textRole.Text = GlobalInfo.Role;
            textLoginDate.Text = GlobalInfo.LoginTime.ToString("dd/MM/yyyy HH:mm:ss");
        }
        private void butSinhVien_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear(); 
            SinhVienControl sysSVCtrl = new SinhVienControl();
            sysSVCtrl.Dock = DockStyle.Fill; 
            panelContent.Controls.Add(sysSVCtrl); 
        }

        private void butExit_Click_1(object sender, EventArgs e)
        {
            OracleHelper.CloseConnection();
            Application.Exit();
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
