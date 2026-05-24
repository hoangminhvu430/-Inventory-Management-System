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
    public partial class AddProducts : UserControl
    {
        public AddProducts()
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

        public string LayTen(string sql)
        {
            string s = "";
            try
            {
                conn.Open();
                string query = "select Name from Categories where CategoryId= '" + sql + "'";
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

        public DataTable LayDSCategory()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSCategories";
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

        private void AddProducts_Load(object sender, EventArgs e)
        {
            dgvProducts.DataSource = LayDSProduct();
            cbxCategory.ValueMember = "CategoryId";
            cbxCategory.DisplayMember = "Name";
            cbxCategory.DataSource = LayDSCategory();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtFullName.Text = dgvProducts.Rows[dong].Cells[1].Value.ToString();
            txtPrice.Text = dgvProducts.Rows[dong].Cells[3].Value.ToString();
            txtQuantity.Text = dgvProducts.Rows[dong].Cells[4].Value.ToString();
            cbxCategory.Text = LayTen(dgvProducts.Rows[dong].Cells[2].Value.ToString());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemProducts";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter paruserfname = new SqlParameter("@name", txtFullName.Text);
                cmd.Parameters.Add(paruserfname);

                int dong = dgvProducts.CurrentCell.RowIndex;
                int cateid = int.Parse(dgvProducts.Rows[dong].Cells[2].Value.ToString());
                SqlParameter parcateID = new SqlParameter("@categoryId",cateid);
                cmd.Parameters.Add(parcateID);
                SqlParameter parprice = new SqlParameter("@price", txtPrice.Text);
                cmd.Parameters.Add(parprice);
                SqlParameter parquantity = new SqlParameter("@quantity", txtQuantity.Text);
                cmd.Parameters.Add(parquantity);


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
            dgvProducts.DataSource = LayDSProduct();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaProducts";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int dong = dgvProducts.CurrentCell.RowIndex;
                int productid = int.Parse(dgvProducts.Rows[dong].Cells[0].Value.ToString());
                SqlParameter parproductID = new SqlParameter("@productId", productid);
                cmd.Parameters.Add(parproductID);
                SqlParameter paruserfname = new SqlParameter("@name", txtFullName.Text);
                cmd.Parameters.Add(paruserfname);
                int cateid = int.Parse(dgvProducts.Rows[dong].Cells[2].Value.ToString());
                SqlParameter parcateID = new SqlParameter("@categoryId", cateid);
                cmd.Parameters.Add(parcateID);
                SqlParameter parprice = new SqlParameter("@price", txtPrice.Text);
                cmd.Parameters.Add(parprice);
                SqlParameter parquantity = new SqlParameter("@quantity", txtQuantity.Text);
                cmd.Parameters.Add(parquantity);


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
            dgvProducts.DataSource = LayDSProduct();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaProducts";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int dong = dgvProducts.CurrentCell.RowIndex;
                    int productid = int.Parse(dgvProducts.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter parproductID = new SqlParameter("@productId", productid);
                    cmd.Parameters.Add(parproductID);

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
                dgvProducts.DataSource = LayDSProduct();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtFullName.Focus();
        }
    }
}
