using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShopFinal
{
    public class OrderDetail
    {
        public static int PID;
        public static int QTY;

        public OrderDetail()
        {

        }
        public OrderDetail(int id,int qty)
        {
            PID = id;
            QTY = qty;
        }
    }
}
