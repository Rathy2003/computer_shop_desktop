using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class BrandControl : UserControl
    {
        public BrandControl()
        {
            InitializeComponent();
        }

        private void picBrand_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Images File | *.jpg;*.jpeg;*.png";
            DialogResult dr = op.ShowDialog();
            if (dr == DialogResult.OK)
            {
                picBrand.Image = Image.FromFile(op.FileName);
                isChangeImage = true;
            }
        }

        bool isChangeImage = false;

        public void getBrands()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT FORMAT(brandID,'000'),brandName,Image FROM tblBrands", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                dgvBrands.Rows.Clear();
                while (dr.Read()) { 
                    string id = dr[0]+"";
                    string name = dr[1] + "";
                    Image image = Helper.convertByteToImage((byte[])dr[2]);
                    dgvBrands.Rows.Add(id, name, image);
                }
                dr.Close();
                cmd.Dispose();
                dgvBrands.ClearSelection();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearControl()
        {
            picBrand.Image = Properties.Resources.images;
            txtName.Text = "";
            txtName.Focus();
            isChangeImage = false;
        }

        private bool checkExistBrand(string brandname)
        {
            bool isHave = false;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT brandID FROM tblBrands WHERE lower(brandname)='"+brandname.ToLower()+"'",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                   isHave = true;
                }
                dr.Close();
                cmd.Dispose();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return isHave;
        }


        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() != "")
            {
                if (isChangeImage)
                {
                    if (!checkExistBrand(txtName.Text))
                    {
                        Helper.loadingAnimation();
                        try
                        {
                            byte[] image = Helper.convertImageToByte(picBrand.Image);
                            string brandname = txtName.Text.Trim();
                            SqlCommand cmd = new SqlCommand("INSERT INTO tblBrands VALUES(@brandName,@image)", DataConnection.DataCon);
                            cmd.Parameters.AddWithValue("@brandName", brandname);
                            cmd.Parameters.AddWithValue("@image", image);
                            cmd.ExecuteNonQuery();
                            cmd.Dispose();
                            getBrands();
                            clearControl();
                            while (!this.IsHandleCreated)
                                System.Threading.Thread.Sleep(100);
                            Helper.closeloadingAnimation();
                            MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "New Brand has been added");
                            Helper.blurBackground(msd);
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        dgvBrands.ClearSelection();
                        getBrands();
                        clearControl();
                    }
                    else
                    {
                        MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "This Brand is already exist.");
                        Helper.blurBackground(msd);
                    }
                    
                }
                else
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please choose brand image.");
                    Helper.blurBackground(msd);
                }
            }
            else
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please enter brand name.");
                Helper.blurBackground(msd);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if(btnClear.Text == "Clear")
                clearControl();
            else
            {
                btnClear.Text = "Clear";
                btnClear.Image = Properties.Resources.clean;
                btnInsert.Text = "Add";
                btnInsert.Image = Properties.Resources.add;
                dgvBrands.ClearSelection();
                clearControl() ;
                dgvBrands.Enabled = true;
            }
        }
       
        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if(txtSearch.Text.Trim()=="")
                getBrands();
        }

        int selectedRow = -1;
        int seletedID = 0;

        private void dgvBrands_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvBrands.ClearSelection();
                dgvBrands.Rows[e.RowIndex].Selected = true;
                selectedRow = e.RowIndex;
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeletePopUpFrm dpf = new DeletePopUpFrm("Brand");
            if(Helper.blurBackground( dpf ) == DialogResult.Yes)
            {
                int id = int.Parse(dgvBrands.Rows[selectedRow].Cells[0].Value.ToString());
                delete_brand(id);
                getBrands();
            }
        }

        private void delete_brand(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM tblBrands WHERE BrandID=" + id, DataConnection.DataCon);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvBrands.Rows[selectedRow];
            seletedID = int.Parse(row.Cells[0].Value.ToString());

            EditBrandFrm ebf = new EditBrandFrm(row.Cells[1].Value + "", (Image)row.Cells[2].Value);
            if(Helper.blurBackground(ebf) == DialogResult.OK)
            {
                //UPDATE BRAND
                try
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblBrands SET brandname=@brandname,image=@image WHERE BrandID="+seletedID,DataConnection.DataCon);
                    cmd.Parameters.AddWithValue("@brandname", ebf.BName);
                    cmd.Parameters.AddWithValue("@image", Helper.convertImageToByte(ebf.Pic));
                    cmd.ExecuteNonQuery();
                    getBrands();
                    dgvBrands.Rows[selectedRow].Selected = true;
                   
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("success","Brand has been updated");
                    Helper.blurBackground(msd);
                }
                catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        

        private void dgvBrands_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if(btnInsert.Text == "Add")
                dgvBrands.ClearSelection();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SELECT FORMAT(brandID,'000'),brandName,Image FROM tblBrands WHERE brandName LIKE '%" + txtSearch.Text.Trim() + "%'", DataConnection.DataCon);
                    SqlDataReader dr = cmd.ExecuteReader();
                    dgvBrands.Rows.Clear();
                    bool isHasData = false;
                    while (dr.Read())
                    {
                        string id = dr[0] + "";
                        string name = dr[1] + "";
                        Image image = Helper.convertByteToImage((byte[])dr[2]);
                        dgvBrands.Rows.Add(id, name, image);
                        if (!isHasData)
                            isHasData = true;
                    }
                    if (!isHasData)
                        MessageBox.Show("No Record Founded.");

                    dr.Close();
                    cmd.Dispose();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
