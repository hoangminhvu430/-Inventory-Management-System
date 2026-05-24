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
    public partial class ExpCustomers : Form
    {
        public ExpCustomers()
        {
            InitializeComponent();
        }

        private void ExpCustomers_Load(object sender, EventArgs e)
        {
            rptCustomers rpt = new rptCustomers();
            crystalReportViewer1.ReportSource = rpt;
        }
    }
}
