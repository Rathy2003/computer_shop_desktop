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
    public partial class EditProductFrm : RoundedForm
    {
        public EditProductFrm()
        {
            InitializeComponent();
        }

        List<int> categoryID = new List<int>();
        List<int> brandIDList = new List<int>();

        public EditProductFrm(string name,string desc,int qty,string price,string brand,string category,Image img)
        {
            InitializeComponent();
            getBrands();
            getCategory();
            txtPName.Text = name;
            txtSQty.Text = qty.ToString();
            cmbBrand.SelectedItem = brand;
            cmbCategory.SelectedItem = category;
            PicBoxProduct.Image = img;
            txtPrice.Text = price;

            //Description
            //string[] arr = desc.Split('-');
            //txtDesc.Text = "";
            //foreach(string x in arr)
            //{
            //    if(x.Trim()!="")
            //        txtDesc.Text += "- "+x;
            //}
            txtDesc.Text = desc;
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
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategorys", DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    cmbCategory.Items.Add(rd[1] + "");
                    categoryID.Add(int.Parse(rd[0] + ""));
                }
                rd.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EditProductFrm_Load(object sender, EventArgs e)
        {
           
        }

        public string PName { get;set; }
        public string Desc { get;set; }
        public int Qty { get;set; }
        public double Price { get;set; }
        public Image Img { get; set; }
        public int CatID { get; set; }
        public int BrandID { get; set; }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PName = txtPName.Text;
            Desc = txtDesc.Text;
            Price = Convert.ToDouble(txtPrice.Text);
            Img = PicBoxProduct.Image;
            CatID = categoryID[cmbCategory.SelectedIndex-1];
            Qty = int.Parse(txtSQty.Text);
            BrandID = brandIDList[cmbBrand.SelectedIndex-1];

            DialogResult = DialogResult.Yes;
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void PicBoxProduct_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            DialogResult dr = of.ShowDialog();
            if (dr == DialogResult.OK)
            {
                PicBoxProduct.Image = Image.FromFile(of.FileName);
            }
        }
    }
}
