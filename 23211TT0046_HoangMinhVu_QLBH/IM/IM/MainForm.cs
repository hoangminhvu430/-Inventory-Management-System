using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Ban co that su muon thoat?","Confirmation Message",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if(WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState |= FormWindowState.Minimized;
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon thoat?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Login frm = new Login();
                frm.Show();
                this.Hide();

            }
        }


        AdminDashboard dashboard = new AdminDashboard();
        AdminAddUsers adminAddUsers = new AdminAddUsers();
        AddCategory category = new AddCategory();
        Customers customers = new Customers();
        AddProducts products = new AddProducts();
        Inventory inventory = new Inventory();
        Order order = new Order();
        AddRoles role = new AddRoles();
        Export exp = new Export();

        private void MainForm_Load(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(dashboard);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(dashboard);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btbAddUsers_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(adminAddUsers);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnAddCategories_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(category);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(customers);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(products);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(inventory);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(order);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnRole_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(role);
            dashboard.Dock = DockStyle.Fill;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(exp);
            dashboard.Dock = DockStyle.Fill;
        }
    }
}
