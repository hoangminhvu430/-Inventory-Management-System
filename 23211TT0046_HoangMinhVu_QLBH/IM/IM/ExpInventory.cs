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
    public partial class ExpInventory : Form
    {
        public ExpInventory()
        {
            InitializeComponent();
        }

        private void ExpInventory_Load(object sender, EventArgs e)
        {
            rptInventory rpt = new rptInventory();
            crystalReportViewer1.ReportSource = rpt;
        }
    }
}
