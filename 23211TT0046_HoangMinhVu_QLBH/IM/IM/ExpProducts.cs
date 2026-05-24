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
    public partial class ExpProducts : Form
    {
        public ExpProducts()
        {
            InitializeComponent();
        }

        private void ExpProducts_Load(object sender, EventArgs e)
        {
            rptProducts rpt = new rptProducts();
            crystalReportViewer1.ReportSource = rpt;
        }
    }
}
