using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class SaleControl : UserControl
    {
        public SaleControl()
        {
            InitializeComponent();
        }

        public static FlowLayoutPanel flowlayoutOrder;
        public static Label lbtotal;
        public static List<int> currentOrderPID = new List<int>();
        public static List<int> currentOrderQty = new List<int>();
        private List<int> brandIDList = new List<int>();

        private bool isClickSearch = false;
        private bool isFilter = false;

        public void getProduct()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblProducts", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                flowLayoutPanel1.Controls.Clear();
                int totalWidth = flowLayoutPanel1.ClientSize.Width;
                int columnCount = 4; // Desired number of columns
                int controlWidth = (totalWidth - (columnCount + 1) * 10) / columnCount; // Subtracting the margins
                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr[0]);
                    string pName = dr[1] + "";
                    double price = Convert.ToDouble(dr[4]);
                    Image pImage = Helper.convertByteToImage((byte[])dr[5]);
                    int qty = Convert.ToInt32(dr[3]);
                    string PDesc = dr[2] + "";
                    ProductCard pCard = new ProductCard(id,pName,PDesc ,price, qty, pImage);
                    flowLayoutPanel1.Controls.Add(pCard);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void AdjustControlSizes()
        {
            int totalWidth = flowLayoutPanel1.ClientSize.Width;
            int columnCount = 4;
            int controlWidth = (totalWidth - (columnCount + 1) * 5) / columnCount;

            foreach (Control control in flowLayoutPanel1.Controls)
            {
                control.Width = controlWidth;
            }
        }

        private void SaleControl_Load(object sender, EventArgs e)
        {
            //Generate Order Flow Layout
            flowlayoutOrder = new FlowLayoutPanel();
            flowlayoutOrder.Width = 200;
            flowlayoutOrder.FlowDirection = FlowDirection.TopDown ;
            flowlayoutOrder.Location = new Point(18, 45);
            flowlayoutOrder.Width = 385;
            flowlayoutOrder.Height = 453;
            flowlayoutOrder.AutoScroll = true;
            flowlayoutOrder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowlayoutOrder.WrapContents = false;
            flowlayoutOrder.ControlAdded += new ControlEventHandler(flowlayoutOrder_controladded);
            groupBox1.Controls.Add(flowlayoutOrder);

            //Generate Total Label
            lbtotal = new Label();
            lbtotal.Location = new Point(187, 32);
            lbtotal.Text = "0 $";
            lbtotal.AutoSize = false;
            lbtotal.Width = 200;
            lbtotal.Height = 41;
            lbtotal.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lbtotal.TextAlign = ContentAlignment.TopRight;
            lbtotal.ForeColor = System.Drawing.Color.Red;
            groupBox2.Controls.Add(lbtotal);

            cmbSearchBy.SelectedIndex = 1;
            cmbBrand.SelectedIndex = 0;
            btnPay.Enabled = false;

            flowLayoutPanel1.Resize += FlowLayoutPanel1_Resize;
        }


        private void FlowLayoutPanel1_Resize(object sender, EventArgs e)
        {
            AdjustControlSizes();
        }

        string invID = "";
        private void btnPay_Click(object sender, EventArgs e)
        {
            if(flowlayoutOrder.Controls.Count != 0)
            {
                double total = double.Parse(lbtotal.Text.Substring(0, lbtotal.Text.Length - 1));
                PayFrm payFrm = new PayFrm(total);
                if (Helper.blurBackground(payFrm) == DialogResult.OK)
                {
                    List<InvoiceDetail> invDetails = new List<InvoiceDetail>();
                    insertInvoice(PayFrm.TotalPay);

                    for (int i = 0; i < currentOrderPID.Count; i++)
                    {
                        insertInvoiceDetail(invID, currentOrderQty[i], currentOrderPID[i]);
                        updateStock(currentOrderPID[i], currentOrderQty[i]);
                    }
                    previewInvoice(invID, DataConnection.Username, PayFrm.Discount, PayFrm.CashReceived,PayFrm.Preview);
                    //Clear Control
                    PayFrm.Preview = false;
                    clear();
                }
            }
        }

        private void updateStock(int pid,int qty)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("UPDATE tblProducts SET sqty=sqty-" + qty + " WHERE PID=" + pid, DataConnection.DataCon);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void previewInvoice(string invID,string sellerID,int discount,double cashreceived,bool preview)
        {
            List<InvoiceDetail> invDetail = new List<InvoiceDetail>();
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT d.InID,d.SID,PNAME,Price,QTY FROM tblInvoices as d INNER JOIN tblInvoiceDetails as i ON d.inID=i.InID INNER JOIN tblProducts as p ON  i.PID=p.PID WHERE d.InID='"+invID+"'",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                
                int i = 1;
                while (dr.Read()) {
                    int qty = int.Parse(dr[4] + "");
                    double price = double.Parse(dr[3] + "");
                    InvoiceDetail invDt = new InvoiceDetail(i.ToString(), dr[2] + "", qty,price,discount);
                    i++;
                    invDetail.Add(invDt);
                }
                dr.Close();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            ReportFrm rpf = new ReportFrm();
            rpf.setReportData(invDetail);
            rpf.setReportParam("InvoiceID", invID);
            rpf.setReportParam("SellerID", sellerID);
            rpf.setReportParam("Cashreceived", cashreceived);
            if (preview)
            {
                if (Helper.blurBackground(rpf) == DialogResult.Cancel)
                    rpf.Print(0, true, 1, -1);
            }
            else
                rpf.Print(0, true, 1, -1);
        }
        private string generate_invouceID()
        {
            try
            {
                int id = 0;
                //Get Invoice ID
                SqlCommand cmd = new SqlCommand("SELECT COUNT(InID) FROM tblInvoices", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    id += int.Parse(dr[0].ToString());
                }
                dr.Close();
                cmd.Dispose();
                return string.Concat("INV", (id + 1).ToString("0000"));
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return "INV001";
        }

        private void insertInvoice(double total)
        {
            try
            {
                //Get Invoice ID
                invID = generate_invouceID();
                SqlCommand cmd = new SqlCommand("INSERT INTO tblInvoices (InID,InDate,Total,SID) VALUES(@InID,GETDATE(),@total,@SID)",DataConnection.DataCon);
                cmd.Parameters.AddWithValue("InID", invID);
                cmd.Parameters.AddWithValue("total", total);
                cmd.Parameters.AddWithValue("SID", DataConnection.UserID);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void insertInvoiceDetail(string invID,int qty,int pid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO tblInvoiceDetails (Qty,InID,PID) VALUES(@Qty,@InID,@PID)", DataConnection.DataCon);
                cmd.Parameters.AddWithValue("InID", invID);
                cmd.Parameters.AddWithValue("Qty", qty);
                cmd.Parameters.AddWithValue("PID", pid);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clear()
        {
            flowlayoutOrder.Controls.Clear();
            currentOrderPID.Clear();
            currentOrderQty.Clear();
            lbtotal.Text = "0 $";
            btnPay.Enabled = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if(flowlayoutOrder.Controls.Count > 0)
                clear();
        }

        private void flowlayoutOrder_controladded(object sender,ControlEventArgs e)
        {
            if (flowlayoutOrder.Controls.Count > 0)
            {
                btnPay.Enabled = true;
            }
        }

        public void searchProduct(string query)
        {
            try
            {
                string sql = "SELECT * FROM tblProducts WHERE PNAME LIKE '%" + query + "%'";
                if(cmbSearchBy.SelectedIndex == 0)
                    sql = "SELECT * FROM tblProducts WHERE PID="+query;
                SqlCommand cmd = new SqlCommand(sql, DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                flowLayoutPanel1.Controls.Clear();
                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr[0]);
                    string pName = dr[1] + "";
                    string PDesc = dr[2] + "";
                    double price = Convert.ToDouble(dr[4]);
                    Image pImage = Helper.convertByteToImage((byte[])dr[5]);
                    int qty = Convert.ToInt32(dr[3]);
                    ProductCard pCard = new ProductCard(id, pName,PDesc, price, qty, pImage);
                    flowLayoutPanel1.Controls.Add(pCard);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void filterProduct(int brandID)
        {
            try
            {
                string sql = "SELECT * FROM tblProducts WHERE BrandID=" + brandID;
                SqlCommand cmd = new SqlCommand(sql, DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                flowLayoutPanel1.Controls.Clear();
                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr[0]);
                    string pName = dr[1] + "";
                    string PDesc = dr[2] + "";
                    double price = Convert.ToDouble(dr[4]);
                    Image pImage = Helper.convertByteToImage((byte[])dr[5]);
                    int qty = Convert.ToInt32(dr[3]);
                    ProductCard pCard = new ProductCard(id, pName,PDesc, price, qty, pImage);
                    flowLayoutPanel1.Controls.Add(pCard);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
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
                brandIDList.Clear();
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add("   None");
                brandIDList.Clear();
                while (dr.Read())
                {
                    int id = int.Parse(dr[0] + "");
                    string name = dr[1] + "";
                    cmbBrand.Items.Add("   "+name);
                    brandIDList.Add(id);
                }
                cmbBrand.SelectedIndex = 0;
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtQuery.Text.Trim();
            if(query!="")
            {
                searchProduct(query);
                isClickSearch = true;
            }
        }

        private void txtQuery_KeyUp(object sender, KeyEventArgs e)
        {
            if (isClickSearch && txtQuery.Text.Trim() == "") {
                getProduct();
                isClickSearch=false;
            }
        }

        private void cmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBrand.SelectedIndex > 0)
            {
                int brandID = brandIDList[cmbBrand.SelectedIndex - 1];
                filterProduct(brandID);
                isFilter = true;
            }
            else if (cmbBrand.SelectedIndex == 0 && isFilter)
            {
                getProduct();
            }
        }
    }
}
