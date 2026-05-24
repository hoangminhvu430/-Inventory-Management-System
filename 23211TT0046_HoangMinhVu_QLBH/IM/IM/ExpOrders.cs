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
    public partial class ExpOrders : Form
    {
        public ExpOrders()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            rptOrders rpt = new rptOrders();
            crystalReportViewer1.ReportSource = rpt;
        }
    }
}
