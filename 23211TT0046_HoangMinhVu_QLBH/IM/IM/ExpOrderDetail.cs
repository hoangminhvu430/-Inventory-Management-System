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
    public partial class ExpOrderDetail : Form
    {
        public ExpOrderDetail()
        {
            InitializeComponent();
        }

        private void ExpOrderDetail_Load(object sender, EventArgs e)
        {
            rptOrderDetails rpt = new rptOrderDetails();
            crystalReportViewer1.ReportSource = rpt;
        }
    }
}
