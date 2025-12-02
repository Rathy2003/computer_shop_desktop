using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShopFinal
{
    public class InvoiceDetail
    {
        public string ID;
        public string ProductName;
        public int PQty;
        public double PPrice;
        public int Discount;

        public InvoiceDetail()
        {

        }

        public InvoiceDetail(string iD, string productName, int pQty, double pPrice, int discount)
        {
            ID = iD;
            ProductName = productName;
            PQty = pQty;
            PPrice = pPrice;
            Discount = discount;
        }
    }
}
