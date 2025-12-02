using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ComputerShopFinal
{
    public partial class MainFrm : Form
    {
        public MainFrm()
        {
            InitializeComponent();
        }
        private void MainFrm_Load(object sender, EventArgs e)
        {
            Helper.loadingAnimation();
            Helper.ScreenX = this.Width;
            Helper.ScreenY = this.Height;
            DateTime date = DateTime.Now;
            lbDate.Text = date.Date.ToString("ddd/d/MMM/yyyy");

            //Fetch Data From Database
            brandControl1.getBrands();
            productControl1.getProducts();
            dashboardControl1.fetchCard();
            categoryControl1.getCategory();
            staffControl1.getStaffs();
            userControl11.getUsers();

            //Assign Current User Login Name
            userToolStripMenuItem.Text = string.Concat("User : ",DataConnection.Username);
            lbUsername.Text = string.Concat("Welcome , ",DataConnection.Username);
            picProfile.Image = DataConnection.Profile;
            roleToolStripMenuItem.Text = string.Concat("Role : ", DataConnection.Role);

            if(DataConnection.Role == "Sale")
            {
                panel1.Controls.Remove(btnUser);
                panel1.Controls.Remove(btnStaff);
                panel1.Controls.Remove(btnBrand);
                panel1.Controls.Remove(btnCategory);
                btnSale.Location = new System.Drawing.Point(0, 190);
            }
            while (!this.IsHandleCreated)
                System.Threading.Thread.Sleep(100);
            Helper.closeloadingAnimation();
        }

        private void getTime()
        {
            DateTime date = DateTime.Now;
            int h = date.Hour;
            int m = date.Minute;
            int s = date.Second;

            string sec = s.ToString().Length == 1 ? "0"+s : s+"";
            string min = m.ToString().Length == 1 ? "0" + m : m+"";
            string hour = h.ToString().Length == 1 ? "0" + h : h + "";
            DateTime time = DateTime.ParseExact(hour + ":" + min + ":" + sec, "HH:mm:ss", null);
            // Convert to 12-hour format
            string time12 = time.ToString("hh:mm tt");
            string[] arr = time.ToString().Split(' ');
            lbTime.Text = string.Concat(arr[1], " ", arr[2]);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            productControl1.Visible = true;
            staffControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = false;
            dashboardControl1.Visible = true;
            userControl11.Visible = false;
            saleControl1.Visible = false;
            dashboardControl1.fetchCard();

            // Clear Active
            btnDashboard.BackColor = Color.DeepSkyBlue;
            btnCategory.BackColor = Color.SteelBlue;
            btnStaff.BackColor = Color.SteelBlue;
            btnProduct.BackColor = Color.SteelBlue;
            btnBrand.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.SteelBlue;
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            productControl1.Visible = false;
            categoryControl1.Visible = true;
            staffControl1.Visible = false;
            brandControl1.Visible = false;
            dashboardControl1.Visible = false;
            userControl11.Visible = false;
            saleControl1.Visible = false;

            // Clear Active
            btnCategory.BackColor = Color.DeepSkyBlue;
            btnDashboard.BackColor = Color.SteelBlue;
            btnProduct.BackColor= Color.SteelBlue;
            btnBrand.BackColor= Color.SteelBlue;
            btnStaff.BackColor= Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.SteelBlue;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            getTime();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            staffControl1.Visible = true;
            productControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = false;
            dashboardControl1.Visible = false;
            userControl11.Visible = false;
            saleControl1.Visible = false;

            btnStaff.BackColor = Color.DeepSkyBlue;
            btnDashboard.BackColor= Color.SteelBlue;
            btnCategory.BackColor = Color.SteelBlue;
            btnBrand.BackColor = Color.SteelBlue;
            btnProduct.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.SteelBlue;
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            Helper.loadingAnimation();
            // Clear Active
            productControl1.Visible = true;

            staffControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = false;
            dashboardControl1.Visible = false;
            userControl11.Visible = false;
            productControl1.getBrands();
            saleControl1.Visible= false;

            btnProduct.BackColor = Color.DeepSkyBlue;
            btnCategory.BackColor = Color.SteelBlue;
            btnDashboard.BackColor = Color.SteelBlue;
            btnBrand.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnStaff.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.SteelBlue;

            while (!this.IsHandleCreated)
                System.Threading.Thread.Sleep(100);
            Helper.closeloadingAnimation();
        }

        private void btnBrand_Click(object sender, EventArgs e)
        {
            // Clear Active
            productControl1.Visible = false;
            staffControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = true;
            brandControl1.getBrands();
            dashboardControl1.Visible = false;
            userControl11.Visible = false;
            saleControl1.Visible = false;


            btnBrand.BackColor = Color.DeepSkyBlue;
            btnCategory.BackColor= Color.SteelBlue;
            btnDashboard.BackColor = Color.SteelBlue;
            btnProduct.BackColor = Color.SteelBlue;
            btnStaff.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.SteelBlue;
        }

        private void picProfile_Click(object sender, EventArgs e)
        {
            contextMenuProfile.Show(panel2.Right - 168, panel2.Bottom + 20);
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            logoutUser();
        }

        private void logoutUser()
        {
            this.Dispose();
            DataConnection.DataCon.Close();
            Helper.LoginFrm.Show();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // Clear Active
            productControl1.Visible = false;
            staffControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = false;
            brandControl1.getBrands();
            dashboardControl1.Visible = false;
            userControl11.Visible = true;
            userControl11.getUsers();
            saleControl1.Visible = false;


            btnBrand.BackColor = Color.SteelBlue;
            btnCategory.BackColor = Color.SteelBlue;
            btnDashboard.BackColor = Color.SteelBlue;
            btnProduct.BackColor = Color.SteelBlue;
            btnStaff.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.DeepSkyBlue;
            btnSale.BackColor = Color.SteelBlue;
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            Helper.loadingAnimation();
            // Clear Active
            productControl1.Visible = false;
            staffControl1.Visible = false;
            categoryControl1.Visible = false;
            brandControl1.Visible = false;
            brandControl1.getBrands();
            dashboardControl1.Visible = false;
            userControl11.Visible = false;
            saleControl1.Visible = true;
            saleControl1.getProduct();
            userControl11.getUsers();
            saleControl1.getBrands();


            btnBrand.BackColor = Color.SteelBlue;
            btnCategory.BackColor = Color.SteelBlue;
            btnDashboard.BackColor = Color.SteelBlue;
            btnProduct.BackColor = Color.SteelBlue;
            btnStaff.BackColor = Color.SteelBlue;
            btnUser.BackColor = Color.SteelBlue;
            btnSale.BackColor = Color.DeepSkyBlue;
            while (!this.IsHandleCreated)
                System.Threading.Thread.Sleep(100);
            Helper.closeloadingAnimation();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            logoutUser();
        }
    }
}
