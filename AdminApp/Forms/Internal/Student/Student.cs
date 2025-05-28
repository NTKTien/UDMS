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
using System.Windows.Forms;

namespace AdminApp.Forms.Internal

{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
            LoadForm();

        }

        private void LoadForm()
        {
            ButHome_Click(ButHome, EventArgs.Empty);
            EnableDoubleBuffering(this.panelContent);

        }

        private void butExit_Click(object sender, EventArgs e)
        {
            OracleHelper.CloseConnection();
            Application.Exit();
        }

        private void EnableDoubleBuffering(Panel panel)
        {
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, panel, new object[] { true });
        }

        bool menuExpand = false;
        private void menuTransaction_Tick(object sender, EventArgs e)
        {

            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 185)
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

        private void logo_MouseDown(object sender, MouseEventArgs e)
        {
            logo.BackColor = Color.LightGray;
        }

        private void logo_MouseUp(object sender, MouseEventArgs e)
        {
            logo.BackColor = Color.Transparent;

        }

        private void butProfile_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear(); 
            profileSVUC profile = new profileSVUC();
            profile.Dock = DockStyle.Fill; 
            panelContent.Controls.Add(profile); 
        }

        private void butOpenCourses_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            openCoursesUC openCourses = new openCoursesUC();
            openCourses.Dock = DockStyle.Fill;
            panelContent.Controls.Add(openCourses);
        }

        private void butRegisteredCourse_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            registeredCourseUC registeredCourse = new registeredCourseUC();
            panelContent.Controls.Add(registeredCourse);
        }

        private void ButHome_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            homeUC home = new homeUC();
            panelContent.Controls.Add(home);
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
