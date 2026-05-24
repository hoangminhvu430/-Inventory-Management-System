using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IM
{
    public partial class Register : Form
    {
        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");
        public Register()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login frm = new Login();
            frm.Show();
            this.Hide();
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            if(txtUserName.Text == "" || txtPass.Text == "" || txtConPass.Text == "")
            {
                MessageBox.Show("UserName, Password va ConfirmPassword khong duoc de trong", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    if(txtPass.Text == txtConPass.Text)
                    {
                        conn.Open();
                        SqlCommand cmdReg = new SqlCommand();
                        cmdReg.Connection = conn;
                        cmdReg.CommandText = "sp_ThemUsers";
                        cmdReg.CommandType = CommandType.StoredProcedure;

                        SqlParameter parUname = new SqlParameter("@uname", txtUserName.Text);
                        cmdReg.Parameters.Add(parUname);
                        SqlParameter parpass = new SqlParameter("@upass", txtPass.Text);
                        cmdReg.Parameters.Add(parpass);
                        SqlParameter parFName = new SqlParameter("@fname",txtFName.Text);
                        cmdReg.Parameters.Add(parFName);
                        SqlParameter parrole = new SqlParameter("@roleid", 2);
                        cmdReg.Parameters.Add(parrole);

                        if(cmdReg.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Dang ky thanh cong", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Login frm = new Login();
                            frm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Error: Connect failed" , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Password va ConfirmPassword phai giong nhau", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtConPass.PasswordChar = chxShowPass.Checked ? '\0' : '*';
        }
    }
}
