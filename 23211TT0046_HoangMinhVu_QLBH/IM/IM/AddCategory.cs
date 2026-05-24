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
    public partial class AddCategory : UserControl
    {
        public AddCategory()
        {
            InitializeComponent();
        }

        //SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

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

        private void AddCategory_Load(object sender, EventArgs e)
        {
            dgvCategory.DataSource = LayDSCategory();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemCategories";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter parname = new SqlParameter("@name", txtName.Text);
                cmd.Parameters.Add(parname);
                SqlParameter pardes = new SqlParameter("@description", txtDes.Text);
                cmd.Parameters.Add(pardes);
             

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
            dgvCategory.DataSource = LayDSCategory();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaCategories";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int dong = dgvCategory.CurrentCell.RowIndex;
                int cate = int.Parse(dgvCategory.Rows[dong].Cells[0].Value.ToString());
                SqlParameter parcateID = new SqlParameter("@categoryId", cate);
                cmd.Parameters.Add(parcateID);
                SqlParameter parname = new SqlParameter("@name", txtName.Text);
                cmd.Parameters.Add(parname);
                SqlParameter pardes = new SqlParameter("@description", txtDes.Text);
                cmd.Parameters.Add(pardes);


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
            dgvCategory.DataSource = LayDSCategory();
        }

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;
            txtName.Text = dgvCategory.Rows[dong].Cells[1].Value.ToString();
            txtDes.Text = dgvCategory.Rows[dong].Cells[2].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaCategories";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int dong = dgvCategory.CurrentCell.RowIndex;
                    int cate = int.Parse(dgvCategory.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter parcateID = new SqlParameter("@categoryId", cate);
                    cmd.Parameters.Add(parcateID);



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
                dgvCategory.DataSource = LayDSCategory();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtDes.Clear();
            txtName.Focus();
        }
    }
}
