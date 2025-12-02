using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class ProductControl : UserControl
    {
        public ProductControl()
        {
            InitializeComponent();
        }

        List<int> categoryID = new List<int>();
        List<int> brandIDList = new List<int>();
        bool isHaveImage = false;
        bool isFirstLoad = true;
        bool isHasData = true;
        private void InsertProduct()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO tblProducts VALUES(@pname,@desc,@sqty,@price,@image,@brandID,@catID)",DataConnection.DataCon);
                cmd.Parameters.AddWithValue("@pname", txtPName.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDesc.Text);
                cmd.Parameters.AddWithValue("@sqty",  txtSQty.Text.Trim());
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@image", Helper.convertImageToByte(PicBoxProduct.Image));
                cmd.Parameters.AddWithValue("@catID", categoryID[cmbCategory.SelectedIndex - 1]);
                cmd.Parameters.AddWithValue("@brandID", brandIDList[cmbBrand.SelectedIndex -1]);
                cmd.ExecuteNonQuery();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void getBrands()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT brandID,brandName FROM tblBrands", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add("-- SELECT BRAND --");
                brandIDList.Clear();
                while (dr.Read())
                {
                    int id = int.Parse(dr[0] + "");
                    string name = dr[1] + "";
                    cmbBrand.Items.Add(name);
                    brandIDList.Add(id);
                }
                dr.Close();
                cmd.Dispose();
                cmbBrand.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getCategory()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategorys",DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()) {
                    cmbCategory.Items.Add(rd[1] + "");
                    categoryID.Add(int.Parse(rd[0] + ""));
                }
                rd.Close();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void getProducts()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT pid,pname,pdesc,sqty,price,p.image,catname,brandName FROM tblProducts as p JOIN tblCategorys as c ON p.CatID = c.CatID INNER JOIN tblBrands as b ON p.brandID = b.brandID", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                dgvProducts.Rows.Clear();
                while (dr.Read())
                {
                    int id = int.Parse(dr[0] + "");
                    string pname = dr[1] + "";
                    string desc = dr[2] + "";
                    string brandName = dr[7] + "";
                    int instock = int.Parse(dr[3] + "");
                    double price = double.Parse(dr[4]+"", NumberStyles.AllowCurrencySymbol | NumberStyles.Currency);
                    Image img =Helper.convertByteToImage((byte[])dr[5]);
                    string catname = dr[6] + "";
                    dgvProducts.Rows.Add(id,pname,desc,instock,price+" $",brandName,catname, img);
                    
                }
                dr.Close();
                cmd.Dispose();
                if(isFirstLoad)
                {
                    getCategory();
                    isFirstLoad = false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbBrand.SelectedIndex == 0)
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please choose Brand.");
                Helper.blurBackground(msd);
            }
            else
            {
                if(cmbCategory.SelectedIndex == 0)
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Choose Category.");
                    Helper.blurBackground(msd);
                }
                else
                {
                    if(txtPName.Text.Trim()!="" && txtPrice.Text.Trim()!="" && txtDesc.Text.Trim()!="" && txtSQty.Text.Trim() != "")
                    {
                        if(!isHaveImage)
                        {
                            MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Choose Product image.");
                            Helper.blurBackground(msd);
                        }
                        else
                        {
                            InsertProduct();
                            getProducts();
                            MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "New Product has been added.");
                            Helper.blurBackground(msd);
                            clear();
                        }
                    }
                    else
                    {
                        MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Fill out this text fields.");
                        Helper.blurBackground(msd);
                    }
                    
                }
            }
        }

        private void ProductControl_Load(object sender, EventArgs e)
        {

            if (DataConnection.Role == "Sale")
            {
                tabControl1.TabPages.RemoveAt(1);
                dgvProducts.ContextMenuStrip = null;
            }
            txtPName.Focus();
            cmbBrand.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
        }

        int selectedRow = -1;

        private void dgvProducts_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgvProducts.ClearSelection();
                selectedRow = e.RowIndex;
                dgvProducts.Rows[selectedRow].Selected = true;
            }
        }

        private void delete_product(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM tblProducts WHERE PID="+id,DataConnection.DataCon);
                cmd.ExecuteNonQuery();
                cmd.Dispose ();
                getProducts();
                dgvProducts.ClearSelection ();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeletePopUpFrm dpf = new DeletePopUpFrm("Product");
            if (Helper.blurBackground(dpf) == DialogResult.Yes)
            {
                int id = int.Parse(dgvProducts.Rows[selectedRow].Cells[0].Value + "");
                delete_product(id);
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = dgvProducts.Rows[selectedRow];
            int id = int.Parse(row.Cells[0].Value.ToString());
            string name = row.Cells[1].Value.ToString();
            string desc = row.Cells[2].Value.ToString();
            int qty = int.Parse(row.Cells[3].Value.ToString());
            string price = row.Cells[4].Value.ToString().Substring(0, row.Cells[4].Value.ToString().Length -2);
            string brand = row.Cells[5].Value.ToString();
            string category = row.Cells[6].Value.ToString();
            Image img = (Image)row.Cells[7].Value;
            EditProductFrm epf = new EditProductFrm(name,desc,qty,price,brand,category,img);


            if (Helper.blurBackground(epf) == DialogResult.Yes)
            {

                try
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblProducts SET pname=@pname,pdesc=@desc,sqty=@qty,price=@price,image=@image,brandid=@brandid,catID=@catid WHERE PID="+id,DataConnection.DataCon);
                    cmd.Parameters.AddWithValue("pname",epf.PName);
                    cmd.Parameters.AddWithValue("desc", epf.Desc);
                    cmd.Parameters.AddWithValue("qty", epf.Qty);
                    cmd.Parameters.AddWithValue("price", epf.Price);
                    cmd.Parameters.AddWithValue("image", Helper.convertImageToByte(epf.Img));
                    cmd.Parameters.AddWithValue("brandid", epf.BrandID);
                    cmd.Parameters.AddWithValue("catID", epf.CatID);
                    cmd.ExecuteNonQuery();

                    cmd.Dispose();
                    getProducts();

                    MessageDiaglogFrm msd = new MessageDiaglogFrm("success","Product Has been updated.");
                    Helper.blurBackground(msd);

                    dgvProducts.ClearSelection();
                    dgvProducts.Rows[selectedRow].Selected = true;
                }catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void PicBoxProduct_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            DialogResult dr = of.ShowDialog();
            if (dr == DialogResult.OK)
            {
                PicBoxProduct.Image = Image.FromFile(of.FileName);
                isHaveImage = true;
            }
        }

        private void clear()
        {
            txtPName.Text = "";
            txtPName.Focus();
            txtPrice.Text = "";
            txtSQty.Text = "";
            if (PicBoxProduct.Image != Properties.Resources.images)
                PicBoxProduct.Image = Properties.Resources.images;
            cmbBrand.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            txtDesc.Text = "";
            isHaveImage = false;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbSort.SelectedIndex == 0)
                dgvProducts.Sort(dgvProducts.Columns[0],ListSortDirection.Ascending);
            else
                dgvProducts.Sort(dgvProducts.Columns[0], ListSortDirection.Descending);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SELECT pid,pname,pdesc,sqty,price,p.image,catname,brandName FROM tblProducts as p JOIN tblCategorys as c ON p.CatID = c.CatID INNER JOIN tblBrands as b ON p.brandID = b.brandID WHERE Pname LIKE '%" + txtSearch.Text.Trim() + "%'", DataConnection.DataCon);
                    SqlDataReader dr = cmd.ExecuteReader();
                    dgvProducts.Rows.Clear();
                    while (dr.Read())
                    {
                        int id = int.Parse(dr[0] + "");
                        string pname = dr[1] + "";
                        string desc = dr[2] + "";
                        string brandName = dr[7] + "";
                        int instock = int.Parse(dr[3] + "");
                        double price = double.Parse(dr[4] + "", NumberStyles.AllowCurrencySymbol | NumberStyles.Currency);
                        Image img = Helper.convertByteToImage((byte[])dr[5]);
                        string catname = dr[6] + "";
                        dgvProducts.Rows.Add(id, pname, desc, instock, price + " $", brandName, catname, img);

                    }
                    dr.Close();
                    cmd.Dispose();
                    isHasData = false;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSearch.Text.Trim() == "" && !isHasData) { 
                getProducts();
                isHasData = true;
            }
        }
    }
}
