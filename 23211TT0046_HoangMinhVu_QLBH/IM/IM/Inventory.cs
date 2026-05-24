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
    public partial class Inventory : UserControl
    {
        public Inventory()
        {
            InitializeComponent();
        }

        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

        public DataTable LayDSInventory()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSInventory";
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

        private void Inventory_Load(object sender, EventArgs e)
        {
            dgvInventory.DataSource = LayDSInventory();
            cbxProducts.ValueMember = "ProductId";
            cbxProducts.DisplayMember = "Name";
            cbxProducts.DataSource = LayDSProduct();
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            cbxProducts.Text = LayTenProduct(dgvInventory.Rows[dong].Cells[1].Value.ToString());
            txtQuantity.Text = dgvInventory.Rows[dong].Cells[2].Value.ToString();
            txtReorderlv.Text = dgvInventory.Rows[dong].Cells[3].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemInventory";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int productid = int.Parse(cbxProducts.SelectedValue.ToString());
                SqlParameter parproductID = new SqlParameter("@productId", productid);
                cmd.Parameters.Add(parproductID);
                SqlParameter parQuantity = new SqlParameter("@quantityInStock", int.Parse(txtQuantity.Text));
                cmd.Parameters.Add(parQuantity);
                SqlParameter parReorder = new SqlParameter("@reorderLevel", int.Parse(txtReorderlv.Text));
                cmd.Parameters.Add(parReorder);
             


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
            dgvInventory.DataSource = LayDSInventory();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaInventory";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int dong = dgvInventory.CurrentCell.RowIndex;
              
                int invenid = int.Parse(dgvInventory.Rows[dong].Cells[0].Value.ToString());
                SqlParameter parinvenid = new SqlParameter("@inventoryId", invenid);
                cmd.Parameters.Add(parinvenid);
                SqlParameter parQuantity = new SqlParameter("@quantityInStock", int.Parse(txtQuantity.Text));
                cmd.Parameters.Add(parQuantity);
                SqlParameter parReorder = new SqlParameter("@reorderLevel", int.Parse(txtReorderlv.Text));
                cmd.Parameters.Add(parReorder);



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
            dgvInventory.DataSource = LayDSInventory();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaInventory";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int dong = dgvInventory.CurrentCell.RowIndex;

                    int invenid = int.Parse(dgvInventory.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter parinvenid = new SqlParameter("@inventoryId", invenid);
                    cmd.Parameters.Add(parinvenid);                  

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
                dgvInventory.DataSource = LayDSInventory();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtQuantity.Clear();
            txtReorderlv.Clear();   
        }
    }
}
