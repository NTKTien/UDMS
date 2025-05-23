using AdminApp.Forms.Internal.NVCB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace AdminApp.Forms.Internal.TRGĐV
{
    public partial class TRGDV : Form
    {
        public TRGDV()
        {
            InitializeComponent();
            ButHome_Click(ButHome, EventArgs.Empty);
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            OracleHelper.CloseConnection();
            Application.Exit();
        }

        bool menuExpand = false;

        private void menuTransaction_Tick(object sender, EventArgs e)
        {

            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 180)
                {
                    menuTransaction.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                menuContainer.Height -= 10;
                if (menuContainer.Height <= 45)
                {
                    menuTransaction.Stop();
                    menuExpand = false;
                }
            }
        }

        private void menu_Click(object sender, EventArgs e)
        {
            menuTransaction.Start();
        }

        bool sideBarExpand = true;
        private void sidebarTransaction_Tick(object sender, EventArgs e)
        {
            if (sideBarExpand)
            {

                sidebar.Width -= 115;
                if (sidebar.Width <= 0)
                {
                    sideBarExpand = false;
                    sidebarTransaction.Stop();
                }
            }
            else
            {
                sidebar.Width += 115;
                if (sidebar.Width >= 115)
                {
                    sideBarExpand = true;
                    sidebarTransaction.Stop();
                }
            }
        }

        private void logo_Click(object sender, EventArgs e)
        {
            sidebarTransaction.Start();
        }

        private void butProfile_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            profileNVUC profile = new profileNVUC();
            profile.Dock = DockStyle.Fill;
            panelContent.Controls.Add(profile);
        }

        private void ButHome_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            homeUC home = new homeUC();
            home.Dock = DockStyle.Fill;
            panelContent.Controls.Add(home);
        }

        private void butManageEmployee_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            manageEmployeeTRGDV manageEmployeeTRGDV = new manageEmployeeTRGDV();
            manageEmployeeTRGDV.Dock = DockStyle.Fill;
            panelContent.Controls.Add(manageEmployeeTRGDV);
        }

        private void butTechingSchedule_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            teachingScheduleUC teachingScheduleUC = new teachingScheduleUC();
            teachingScheduleUC.Dock = DockStyle.Fill;
            panelContent.Controls.Add(teachingScheduleUC);

        }

        private void butLogout_Click(object sender, EventArgs e)
        {

            try
            {
                OracleHelper.CloseConnection();

                this.Close();

                Login loginForm = new Login();
                loginForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Logout error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
