using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace IM
{
    public partial class Receipt : Form 
    {
        public Receipt()
        {
            InitializeComponent();
        }

        private void Receipt_Load(object sender, EventArgs e)
        {
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtOrderId.Text, out int orderId))
                {
                    rptReceipt rp = new rptReceipt();
                    ParameterValues pa = new ParameterValues();
                    ParameterDiscreteValue paval = new ParameterDiscreteValue();
                    paval.Value = orderId;
                    
                    pa.Add(paval);
                    rp.DataDefinition.ParameterFields["@orderId"].ApplyCurrentValues(pa);
                    crptReceipt.ReportSource = rp;
                }
                else
                {
                    MessageBox.Show("Hay nhap so", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " +ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
