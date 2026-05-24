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
    public partial class AdminAddUsers : UserControl
    {
        public AdminAddUsers()
        {
            InitializeComponent();
        }
        // SqlConnection conn = new SqlConnection("Data Source=DESKTOP-LPTI80N\\MINHVU;Initial Catalog=IM;Integrated Security=True");
        SqlConnection conn = new SqlConnection("Data Source=B202B-PC46\\SQLEXPRESS;Initial Catalog=IM;Integrated Security=True");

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

        public DataTable LayDSRoles()
        {
            DataTable dt = null;
            try
            {
                conn.Open();
                dt = new DataTable();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_DSRoles";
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
                string query = "select RoleName from Roles where roleId= '" + sql + "'";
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


        private void AdminAddUsers_Load(object sender, EventArgs e)
        {
            dgvDataUser.DataSource = LayDSUsers();
            cbxRoles.ValueMember = "RoleId";
            cbxRoles.DisplayMember = "RoleName";
            cbxRoles.DataSource = LayDSRoles();
        }

        private void dgvDataUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtFullName.Text = dgvDataUser.Rows[dong].Cells[3].Value.ToString();
            txtUserName.Text = dgvDataUser.Rows[dong].Cells[1].Value.ToString();
            txtPass.Text = dgvDataUser.Rows[dong].Cells[2].Value.ToString();
            cbxRoles.Text = LayTen(dgvDataUser.Rows[dong].Cells[4].Value.ToString());
          
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_ThemUsers";
                SqlCommand cmd = new SqlCommand(qry,conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter parusername = new SqlParameter("@uname", txtUserName.Text);
                cmd.Parameters.Add(parusername);
                SqlParameter parpass = new SqlParameter("@upass", txtPass.Text);
                cmd.Parameters.Add(parpass);
                SqlParameter parfullname = new SqlParameter("@fname", txtFullName.Text);
                cmd.Parameters.Add(parfullname);
                int maRole = int.Parse(cbxRoles.SelectedValue.ToString());
                SqlParameter parroleid = new SqlParameter("@roleID", maRole);
                cmd.Parameters.Add(parroleid);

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
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
            dgvDataUser.DataSource = LayDSUsers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string qry = "sp_SuaUsers";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                int dong = dgvDataUser.CurrentCell.RowIndex;
                int userid = int.Parse(dgvDataUser.Rows[dong].Cells[0].Value.ToString());
                SqlParameter paruserID = new SqlParameter("@userid", userid);
                cmd.Parameters.Add(paruserID);
                SqlParameter parusername = new SqlParameter("@uname", txtUserName.Text);
                cmd.Parameters.Add(parusername);
                SqlParameter parpass = new SqlParameter("@upass", txtPass.Text);
                cmd.Parameters.Add(parpass);
                SqlParameter parfullname = new SqlParameter("@fname", txtFullName.Text);
                cmd.Parameters.Add(parfullname);
                int maRole = int.Parse(cbxRoles.SelectedValue.ToString());
                SqlParameter parroleid = new SqlParameter("@roleID", maRole);
                cmd.Parameters.Add(parroleid);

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
            dgvDataUser.DataSource = LayDSUsers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co that su muon xoa?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();

                    string qry = "sp_XoaUsers";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int dong = dgvDataUser.CurrentCell.RowIndex;
                    int userid = int.Parse(dgvDataUser.Rows[dong].Cells[0].Value.ToString());
                    SqlParameter paruserID = new SqlParameter("@userid", userid);
                    cmd.Parameters.Add(paruserID);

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
            }
            
            dgvDataUser.DataSource = LayDSUsers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtUserName.Clear();
            txtPass.Clear();
            txtFullName.Focus();
        }

       
    }
}
