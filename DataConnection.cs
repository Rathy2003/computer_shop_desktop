using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShopFinal
{
    public class DataConnection
    {
        public static SqlConnection DataCon {  get; set; }
        public static string Username { get; set; }
        public static string Role {  get; set; }
        public static Image Profile {  get; set; }
        public static int UserID { get; set; }

        public static void connectDatabase(string server, string database, string userid, string password)
        {
            string con_str = "server="+server+";Database="+database+";User Id="+userid+";Password="+password+";";
            DataCon = new SqlConnection(con_str);
            DataCon.Open();
        }
    }
}
