using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShopFinal
{
    public class Brand
    {
        public Brand(int brandId, string brandname)
        {
            BrandId = brandId;
            Brandname = brandname;
        }

        public Brand() { 
        
        }

        public int BrandId { get; set; }
        public string Brandname { get; set; }
    }
}
