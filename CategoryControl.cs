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

namespace ComputerShopFinal
{
    public partial class CategoryControl : UserControl
    {
        public CategoryControl()
        {
            InitializeComponent();
        }

        public void getCategory()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategorys",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                    dgvCategory.Rows.Clear();
                    while (dr.Read())
                    {
                        dgvCategory.Rows.Add(dr[0] + "", dr[1] + "");
                    }
                    cmd.Dispose();
                    dr.Close();
                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void InsertCategory(string cateName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO tblCategorys VALUES(@name)",DataConnection.DataCon);
                cmd.Parameters.AddWithValue("@name", cateName);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                getCategory();
                txtCatename.Text = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtCatename.Text.Trim() != "")  
            {
                bool isExist = false;
                for(int i = 0; i < dgvCategory.Rows.Count; i++)
                {
                    if (dgvCategory.Rows[i].Cells[1].Value.ToString().ToLower() == txtCatename.Text.ToLower())
                    {
                        isExist = true; 
                        break;
                    }
                }

                if (!isExist)
                {
                    InsertCategory(txtCatename.Text.Trim());
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "New Category has been added.");
                    Helper.blurBackground(msd);
                    dgvCategory.ClearSelection();
                }
                else
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "This Category already exist.");
                    Helper.blurBackground(msd);
                }
            }
            else
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Enter Category Name.");
                Helper.blurBackground(msd);
            }
        }

        private void UpdateCategory(int catID,string catName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("UPDATE tblCategorys SET CatName=@catName WHERE CatID=@catID",DataConnection.DataCon);
                cmd.Parameters.AddWithValue("@catName", catName);
                cmd.Parameters.AddWithValue("@catID", catID);
                cmd.ExecuteNonQuery();
                getCategory();
                dgvCategory.ClearSelection();
                dgvCategory.Rows[seletedRow].Selected = true;
                seletedRow = -1;
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvCategory.Rows[seletedRow];
            int id = int.Parse(row.Cells[0].Value.ToString());
            string catname = row.Cells[1].Value.ToString();
            EditCategoryFrm ecf = new EditCategoryFrm(catname);
            if(Helper.blurBackground(ecf) == DialogResult.OK)
            {
                UpdateCategory(id,ecf.CatName);
                MessageDiaglogFrm msd = new MessageDiaglogFrm("success","Category Has been updated.");
                Helper.blurBackground(msd);
            }
        }

        int seletedRow = -1;

        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
             seletedRow =e.RowIndex;
        }

        private void dgvCategory_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                seletedRow = e.RowIndex;
                dgvCategory.ClearSelection();
                dgvCategory.Rows[e.RowIndex].Selected = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCatename.Text = "";
            txtCatename.Focus();
            seletedRow = -1;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (seletedRow > -1)
            {
                DeletePopUpFrm dpf = new DeletePopUpFrm("Category");
                if (Helper.blurBackground(dpf) == DialogResult.Yes)
                {
                    int id = int.Parse(dgvCategory.Rows[seletedRow].Cells[0].Value.ToString());
                    try
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM tblCategorys WHERE CatID=" + id + "", DataConnection.DataCon);
                        cmd.ExecuteNonQuery();
                        getCategory();
                        seletedRow = -1;
                        dgvCategory.ClearSelection();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
    }
}
