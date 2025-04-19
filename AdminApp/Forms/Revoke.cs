using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AdminApp.Forms
{
    public partial class Revoke : Form
    {
        private string selectedUsername;
        public Revoke(string username, string type)
        {
            InitializeComponent();
            currentUsername.Text = username;
            typeShow.Text = (type == "user") ? ("USERNAME:") : ("ROLE NAME:");
            currentUsername.Enabled = false; // Không cho sửa username
            selectedUsername = username;
            privilegesType.Items.Add("SYSTEM_PRIVILEGES");
            privilegesType.Items.Add("OBJECT_PRIVILEGES");
            privilegesType.Items.Add("ROLE_PRIVILEGES");
            privilegesType.SelectedIndex = 0; // Chọn mặc định là SYSTEM_PRIVILEGES
        }

        private void privilegesType_SelectedIndexChanged(object sender, EventArgs e)
        {            string selected = privilegesType.SelectedItem.ToString();
            panelContent.Controls.Clear();

            switch (selected)
            {
                case "SYSTEM_PRIVILEGES":
                    // Hiển thị hoặc xử lý quyền hệ thống
                    SystemPrivilegesTable systemPrivilegesTable = new SystemPrivilegesTable(selectedUsername);
                    systemPrivilegesTable.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(systemPrivilegesTable);
                    break;
                case "OBJECT_PRIVILEGES":
                    // Hiển thị hoặc xử lý quyền đối tượng
                    ObjectPrivilegesTable objectPrivileges = new ObjectPrivilegesTable(selectedUsername);
                    objectPrivileges.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(objectPrivileges);
                    break;
                case "ROLE_PRIVILEGES":
                    // Hiển thị hoặc xử lý role
                    RolePrivilegesTable rolePrivilegesTable = new RolePrivilegesTable(selectedUsername);
                    rolePrivilegesTable.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(rolePrivilegesTable);
                    break;
            }
        }
        private void butExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
