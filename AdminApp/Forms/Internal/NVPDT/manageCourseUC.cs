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
    public partial class manageCourseUC : UserControl
    {
        public manageCourseUC()
        {
            InitializeComponent();
        }

        private void butAddUser_Click(object sender, EventArgs e)
        {
            addCoursesForm addCourse = new addCoursesForm();
            addCourse.ShowDialog();
        }

        private void butEdit_Click(object sender, EventArgs e)
        {
            updateOpenCourseForm updateOpenCourse = new updateOpenCourseForm();
            updateOpenCourse.ShowDialog();
        }
    }
}
