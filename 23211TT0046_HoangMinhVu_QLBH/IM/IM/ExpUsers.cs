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
    public partial class ExpUsers : Form
    {
        public ExpUsers()
        {
            InitializeComponent();
        }

        private void ExpUsers_Load(object sender, EventArgs e)
        {
            rptDanhSachUsers user = new rptDanhSachUsers();
            crystalReportViewer1.ReportSource = user;
        }
    }
}
