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
    public partial class Export : UserControl
    {
        public Export()
        {
            InitializeComponent();
        }

        private void btnExpUser_Click(object sender, EventArgs e)
        {
            ExpUsers exp = new ExpUsers();
            exp.Show();
            
        }

        private void btnExpCate_Click(object sender, EventArgs e)
        {
            ExpCategories exp = new ExpCategories();
            exp.Show();
        }

        private void btnExpProduct_Click(object sender, EventArgs e)
        {
            ExpProducts exp = new ExpProducts();
            exp.Show();
        }

        private void btnExpCustomer_Click(object sender, EventArgs e)
        {
            ExpCustomers exp = new ExpCustomers();
            exp.Show();
        }

        private void btnExpInventory_Click(object sender, EventArgs e)
        {
            ExpInventory exp = new ExpInventory();
            exp.Show();
        }

        private void btnExpOrder_Click(object sender, EventArgs e)
        {
            ExpOrders exp = new ExpOrders();
            exp.Show();
        }

        private void btnExpOrderD_Click(object sender, EventArgs e)
        {
            ExpOrderDetail exp = new ExpOrderDetail();
            exp.Show();
        }
    }
}
