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
    public partial class Order : UserControl
    {
        public Order()
        {
            InitializeComponent();
        }

        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

        public DataTable LayDSProduct()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSProducts";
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

        public string LayTenProduct(string sql)
        {
            string s = "";
            try
            {
                conn.Open();
                string query = "select Name from Products where ProductId= '" + sql + "'";
                SqlCommand cmdten = new SqlCommand(sql, conn);
                cmdten.CommandText = query;
                cmdten.CommandType = CommandType.Text;

                s = (string)cmdten.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return s;
        }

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


        private void Order_Load(object sender, EventArgs e)
        {
            dgvProduct.DataSource = LayDSProduct();
            

            cbxProduct.ValueMember = "ProductId";
            cbxProduct.DisplayMember = "Name";
            cbxProduct.DataSource = LayDSProduct();

            
            cbxOrderId.ValueMember = "OrderId";
            cbxOrderId.DisplayMember = "OrderId";
            cbxOrderId.DataSource = LayDSOrder();
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            cbxProduct.Text = LayTenProduct(dgvProduct.Rows[dong].Cells[0].Value.ToString());
            txtPrice.Text = dgvProduct.Rows[dong].Cells[3].Value.ToString();
        }



        public DataTable LayDSOrderDetail()
        {
            DataTable dt = null;
            try
            {
                int orderId = Convert.ToInt32(cbxOrderId.SelectedValue);
                UpdateTotalAmount(orderId);
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_LayDSOderKH";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;
                cmd.Parameters.AddWithValue("@orderId", orderId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);
                dgvOrderDetail.DataSource = dt;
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

        private void UpdateTotalAmount(int orderId)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_LayDSOderKH";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                SqlParameter paramOrderId = new SqlParameter("@orderId", orderId);
                cmd.Parameters.Add(paramOrderId);

                SqlDataReader reader = cmd.ExecuteReader();
                decimal totalAmount = 0;

                while (reader.Read())
                {
                    totalAmount += Convert.ToDecimal(reader["TotalPrice"]);
                }

                lbxTotal.Text = totalAmount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating total amount: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }


        private void cbxOrderId_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                dgvOrderDetail.DataSource = LayDSOrderDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                int orderId = Convert.ToInt32(cbxOrderId.SelectedValue);
                int productId = Convert.ToInt32(cbxProduct.SelectedValue);
                int quantity = Convert.ToInt32(numudQuantity.Value);
                decimal price = Convert.ToDecimal(txtPrice.Text);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_ThemOrderDetails";
                cmd.CommandType= CommandType.StoredProcedure;
                cmd.Connection = conn;

                SqlParameter paroderId = new SqlParameter("@orderId", orderId);
                cmd.Parameters.Add(paroderId);
                SqlParameter parproductId = new SqlParameter("@productId", productId);
                cmd.Parameters.Add(parproductId);
                SqlParameter parquantity = new SqlParameter("@quantity", quantity);
                cmd.Parameters.Add(parquantity);
                SqlParameter parprice = new SqlParameter("@price", price);
                cmd.Parameters.Add(parprice);


                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them that bai");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
            dgvOrderDetail.DataSource = LayDSOrderDetail();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    int dong = dgvOrderDetail.CurrentCell.RowIndex;
                    int orderDetailId = int.Parse(dgvOrderDetail.Rows[dong].Cells[0].Value.ToString());


                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_XoaOrderDetails";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = conn;

                    SqlParameter paroderDId = new SqlParameter("@orderDetailId", orderDetailId);
                    cmd.Parameters.Add(paroderDId);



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
                    MessageBox.Show($"Error: {ex.Message}");
                }
                finally
                {
                    conn.Close();
                }
                dgvOrderDetail.DataSource = LayDSOrderDetail();
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal amount = decimal.Parse(txtAmount.Text);
                decimal total = decimal.Parse(lbxTotal.Text);
                decimal change = amount - total;
                txtChange.Text = change.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
             
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            decimal change = decimal.Parse(txtChange.Text);
            if (change > 0)
            {
                MessageBox.Show("Paid success!");
            }
            else
            {
                MessageBox.Show("Paid failed!");
            }
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            Receipt receipt = new Receipt();
            
            receipt.Show();
        }
    }
}
