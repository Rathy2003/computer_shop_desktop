using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShopFinal
{
    public class Category
    {
        public Category()
        {
        }
        public Category(int catID, string carName)
        {
            CatID = catID;
            CatName = carName;
        }

        public int CatID { get; set; }
        public string CatName { get; set; }
    }
}
