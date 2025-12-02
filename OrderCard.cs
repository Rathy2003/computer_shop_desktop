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
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
        }

        private double PPrice;
        private int qty;
        private int PID;

        public OrderCard(int PID,string pname,int qty,double price,Image img)
        {
            InitializeComponent();
            lbPName.Text = pname;
            lbQty.Text = qty.ToString();
            lbTotal.Text = (qty * price).ToString("#,##0.00 $");
            picProduct.Image = img;
            PPrice = price;
            this.qty = qty;
            this.PID = PID;
        }

        public void updateQty(int qty)
        {
            lbQty.Text = qty.ToString();
            lbTotal.Text = (qty * PPrice).ToString("#,##0.00 $");
        }

        //private void picClose_Click(object sender, EventArgs e)
        //{
        //    SaleControl.flowlayoutOrder.Controls.Remove(this);
        //    double temp_total = double.Parse(SaleControl.lbtotal.Text.Substring(0, SaleControl.lbtotal.Text.Length - 1));
        //    double total = temp_total - (qty * PPrice);
        //    SaleControl.lbtotal.Text = total.ToString("#,##0.00 $");
        //    for (int i = 0; i < SaleControl.currentOrderPID.Count; i++) { 
        //        if(SaleControl.currentOrderPID[i] == PID)
        //        {
        //            SaleControl.currentOrderPID.RemoveAt(i);
        //            SaleControl.currentOrderQty.RemoveAt(i);
        //            break;
        //        }
        //    }
        //}
    }
}
