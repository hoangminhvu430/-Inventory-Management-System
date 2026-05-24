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
    public partial class Customers : UserControl
    {
        public Customers()
        {
            InitializeComponent();
        }

        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

        public DataTable LayDSCustomer()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSCustomers";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            txtFullName.Text = dgvCustomer.Rows[dong].Cells[1].Value.ToString();
            txtPhone.Text = dgvCustomer.Rows[dong].Cells[2].Value.ToString();
            txtAddress.Text = dgvCustomer.Rows[dong].Cells[3].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemCustomers";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter paruserfname = new SqlParameter("@fullName", txtFullName.Text);
                cmd.Parameters.Add(paruserfname);
                SqlParameter parphone = new SqlParameter("@phone", txtPhone.Text);
                cmd.Parameters.Add(parphone);
                SqlParameter paraddress = new SqlParameter("@address", txtAddress.Text);
                cmd.Parameters.Add(paraddress);
               

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them that bai");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
            dgvCustomer.DataSource = LayDSCustomer();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            dgvCustomer.DataSource = LayDSCustomer();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaCustomers";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int dong = dgvCustomer.CurrentCell.RowIndex;
                int customer = int.Parse(dgvCustomer.Rows[dong].Cells[0].Value.ToString());
                SqlParameter parcusID = new SqlParameter("@customerId", customer);
                cmd.Parameters.Add(parcusID);
                SqlParameter paruserfname = new SqlParameter("@fullName", txtFullName.Text);
                cmd.Parameters.Add(paruserfname);
                SqlParameter parphone = new SqlParameter("@phone", txtPhone.Text);
                cmd.Parameters.Add(parphone);
                SqlParameter paraddress = new SqlParameter("@address", txtAddress.Text);
                cmd.Parameters.Add(paraddress);


                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Sua thanh cong");
                }
                else
                {
                    MessageBox.Show("Sua that bai");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
            dgvCustomer.DataSource = LayDSCustomer();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaCustomers";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int dong = dgvCustomer.CurrentCell.RowIndex;
                    int customer = int.Parse(dgvCustomer.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter parcusID = new SqlParameter("@customerId", customer);
                    cmd.Parameters.Add(parcusID);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Xoa thanh cong");
                    }
                    else
                    {
                        MessageBox.Show("Xoa that bai");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
                dgvCustomer.DataSource = LayDSCustomer();
            }             
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtFullName.Focus();
        }
    }
}
