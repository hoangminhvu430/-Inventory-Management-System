using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace IM
{
    public partial class Login : Form
    {
        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");
        public Login()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Register frm = new Register();
            frm.Show();
            this.Hide();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            if(txtUserName.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("UserName va Password khong duoc de trong", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    conn.Open();
                    string qry = "select * from Users where Username = '" + txtUserName.Text + "' and PasswordHash = '" + txtPass.Text +"' ";
                    SqlCommand cmdLog = new SqlCommand(qry, conn);
                    cmdLog.CommandText = qry;
                    cmdLog.CommandType = CommandType.Text;
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmdLog);
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show("Dang nhap thanh cong");

                        MainForm frmM = new MainForm();
                        frmM.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Nhap sai user hoac mat khau, xin vui long nhap lai", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtUserName.Clear();
                        txtPass.Clear();
                        txtUserName.Focus();
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void chxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.PasswordChar = chxShowPass.Checked ? '\0' : '*';
        }
    }
}
