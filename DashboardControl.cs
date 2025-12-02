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
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
        }

        private List<Category> catgoryData = new List<Category>();
        private List<Brand> brandData = new List<Brand>();

        private int totalStaff()
        {
            int staffs = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(SID) FROM tblStaffs", DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()) { 
                    staffs = rd.GetInt32(0);
                }
                rd.Close();
                cmd.Dispose();
                return staffs;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return 0;
        }

        private int totalProduct()
        {
            int products = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(PID) FROM tblProducts", DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    products = rd.GetInt32(0);
                }
                rd.Close();
                cmd.Dispose();
                return products;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return 0;
        }

        private int totalBrand()
        {
            int brands = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(brandID) FROM tblbrands", DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    brands = rd.GetInt32(0);
                }
                rd.Close();
                cmd.Dispose();
                return brands;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return 0;
        }

        private int totalCategory()
        {
            int categorys = 0;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(CatID) FROM tblCategorys", DataConnection.DataCon);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    categorys = rd.GetInt32(0);
                }
                rd.Close();
                cmd.Dispose();
                return categorys;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return 0;
        }

        public void fetchCard()
        {
            tableLayoutPanel1.Controls.Clear();

            //Product
            AddCard(totalProduct(), "Products",Properties.Resources.box,Color.Red);

            //Staff
            AddCard(totalStaff(), "Staffs", Properties.Resources.user_icon,Color.Blue);

            //Category
            AddCard(totalCategory(), "Categorys",Properties.Resources.category, Color.Yellow);

            //Brand
            AddCard(totalBrand(), "Brands", Properties.Resources.brand_dash, Color.Green);

            fetchCategoryChart();
            fetchBrandChart();
        }

        private void AddCard(int total,string caption,Image icon,Color bg)
        {
            Card card = new Card(caption,total.ToString(),icon,bg);
            card.Anchor = (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top);
            tableLayoutPanel1.Controls.Add(card);
        }

        private void fetchCategory() {
            try
            {


                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategorys", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                catgoryData.Clear();
                while (dr.Read())
                {
                    int catid = Convert.ToInt32(dr[0]);
                    string catname = dr[1].ToString();
                    Category cat = new Category(catid,catname);
                    catgoryData.Add(cat);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void fetchBrandChart()
        {
            fetchBrand();

            try
            {
                SqlCommand cmd = new SqlCommand("SELECT brandID,COUNT(brandID) FROM tblProducts as p INNER JOIN tblInvoiceDetails as i ON p.pid=i.pid GROUP BY brandID", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                int i = 0;
                chartBrand.Series["Brands"].Points.Clear();
                while (dr.Read()) { 
                    int brandID = Convert.ToInt32(dr[0]);
                    int total = Convert.ToInt32(dr[1]);
                    if (brandData[i].BrandId == brandID)
                    {
                        chartBrand.Series["Brands"].Points.AddXY(brandData[i].Brandname,total);
                    }
                    i++;
                }
                dr.Close ();
                cmd.Dispose();
            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);
            }
        }

        private void fetchBrand()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT brandID,brandName FROM tblBrands", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                brandData.Clear();
                while (dr.Read())
                {
                    int brandid = Convert.ToInt32(dr[0]);
                    string brandname = dr[1].ToString();
                    Brand brand = new Brand(brandid,brandname);
                    brandData.Add(brand);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void fetchCategoryChart()
        {
            fetchCategory();
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT CATID,COUNT(CATID) FROM tblProducts as p INNER JOIN tblInvoiceDetails as i ON p.pid=i.pid GROUP BY CATID",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                int i = 0;
                chartCategory.Series["category"].Points.Clear();
                while (dr.Read())
                {
                    int catid = (int)dr[0];
                    int total = (int)dr[1];
                    if (catgoryData[i].CatID == catid)
                    {
                        chartCategory.Series["category"].Points.AddXY(catgoryData[i].CatName, total);
                    }
                    i++;
                }
                dr.Close();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }
    }
}
