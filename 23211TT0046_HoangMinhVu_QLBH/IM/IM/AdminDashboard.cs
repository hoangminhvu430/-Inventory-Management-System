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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IM
{
    public partial class AdminDashboard : UserControl
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

        public DataTable LayDSOrder()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSOrders";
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

        public DataTable LayDSUsers()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSUsers";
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

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            dgvOrders.DataSource = LayDSOrder();

            cbxCusId.ValueMember = "CustomerId";
            cbxCusId.DisplayMember = "CustomerId";
            cbxCusId.DataSource = LayDSCustomer();

            cbxUserId.ValueMember = "UserId";
            cbxUserId.DisplayMember = "UserId";
            cbxUserId.DataSource = LayDSUsers();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            cbxCusId.Text = dgvOrders.Rows[dong].Cells[1].Value.ToString();
            cbxUserId.Text = dgvOrders.Rows[dong].Cells[2].Value.ToString();
            txtTotal.Text = dgvOrders.Rows[dong].Cells[4].Value.ToString();
            txtStatus.Text = dgvOrders.Rows[dong].Cells[5].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemOrders";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                int cusid = int.Parse(cbxCusId.SelectedValue.ToString());
                int userid = int.Parse(cbxUserId.SelectedValue.ToString());
                decimal total = decimal.Parse(txtTotal.Text);
                SqlParameter parcusid = new SqlParameter("@customerId", cusid);
                cmd.Parameters.Add(parcusid);
                SqlParameter paruserid = new SqlParameter("@userId", userid);
                cmd.Parameters.Add(paruserid);
                SqlParameter partotal = new SqlParameter("@totalAmount", total);
                cmd.Parameters.Add(partotal);
                SqlParameter parstatus = new SqlParameter("@status", txtStatus.Text);
                cmd.Parameters.Add(parstatus);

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
            dgvOrders.DataSource = LayDSOrder();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaOrders";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                int dong = dgvOrders.CurrentCell.RowIndex;
                int orderid = int.Parse(dgvOrders.Rows[dong].Cells[0].Value.ToString());
                SqlParameter parcusid = new SqlParameter("@orderId", orderid);
                cmd.Parameters.Add(parcusid);
                SqlParameter parstatus = new SqlParameter("@status", txtStatus.Text);
                cmd.Parameters.Add(parstatus);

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
            dgvOrders.DataSource = LayDSOrder();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaOrders";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int dong = dgvOrders.CurrentCell.RowIndex;
                    int orderid = int.Parse(dgvOrders.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter parcusid = new SqlParameter("@orderId", orderid);
                    cmd.Parameters.Add(parcusid);
               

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
                dgvOrders.DataSource = LayDSOrder();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStatus.Clear();
            txtTotal.Clear();
        }
    }
}
