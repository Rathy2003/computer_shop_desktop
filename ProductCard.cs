using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();
        }

        public int PQty { get; set; }
        public int PID { get; set; }
        public double PPrice { get; set; }

        public ProductCard(int id,string pname,string desc,double price,int qty,Image img)
        {
            InitializeComponent();
            lbPName.Text = pname;
            lbprice.Text = price.ToString("$ #,##0.00");
            picProduct.Image = img;
            PQty = qty;
            PPrice = price;
            PID = id;
            lbDesc.Text = "";
            string[] arr = desc.Split('\n');
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Trim() != "" && count <= 3)
                {
                    lbDesc.Text += arr[i];
                    count++;
                }
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (numQty.Value > 0)
            {
                bool isHave = false;
                if (SaleControl.currentOrderPID.Count > 0)
                {
                    for (int i = 0; i < SaleControl.currentOrderPID.Count; i++)
                    {
                        if (SaleControl.currentOrderPID[i] == PID)
                        {
                            int temp_qty = SaleControl.currentOrderQty[i];
                            int qty = temp_qty + int.Parse(numQty.Value.ToString());
                            SaleControl.currentOrderQty[i] = qty;
                            isHave = true;
                            Control ct = SaleControl.flowlayoutOrder.Controls[i];
                            if (ct is OrderCard oc)
                            {
                                oc.updateQty(qty);
                            }
                            double total = int.Parse(numQty.Value.ToString()) * PPrice;
                            double temp_total = double.Parse(SaleControl.lbtotal.Text.Substring(0, SaleControl.lbtotal.Text.Length - 1));
                            SaleControl.lbtotal.Text = (temp_total + total).ToString("#,##0.00 $");
                        }
                    }
                    if (!isHave)
                    {
                        OrderCard ord = new OrderCard(PID,lbPName.Text, int.Parse(numQty.Value.ToString()), PPrice, picProduct.Image);
                        SaleControl.flowlayoutOrder.Controls.Add(ord);
                        double total = double.Parse(numQty.Value.ToString()) * PPrice;
                        double temp_total = double.Parse(SaleControl.lbtotal.Text.Substring(0, SaleControl.lbtotal.Text.Length - 1));
                        SaleControl.lbtotal.Text = (temp_total + total).ToString("#,##0.00 $");
                        SaleControl.currentOrderPID.Add(PID);
                        SaleControl.currentOrderQty.Add(int.Parse(numQty.Value.ToString()));
                    }
                }
                else
                {
                    SaleControl.currentOrderPID.Add(PID);
                    SaleControl.currentOrderQty.Add(int.Parse(numQty.Value.ToString()));
                    OrderCard ord = new OrderCard(PID,lbPName.Text, int.Parse(numQty.Value.ToString()), PPrice, picProduct.Image);
                    SaleControl.flowlayoutOrder.Controls.Add(ord);
                    double total = double.Parse(numQty.Value.ToString()) * PPrice;
                    double temp_total = double.Parse(SaleControl.lbtotal.Text.Substring(0, SaleControl.lbtotal.Text.Length - 1));
                    SaleControl.lbtotal.Text = (temp_total + total).ToString("#,##0.00 $");
                }
                PQty = PQty - int.Parse(numQty.Value.ToString());
                numQty.Value = 0;
            }
            else
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Enter Qty.");
                Helper.blurBackground(msd);
            }    
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            if (numQty.Value > PQty)
            {

                MessageBox.Show("Sorry Out of stock..!");
                numQty.Value = PQty;
            }
        }
    }
}
