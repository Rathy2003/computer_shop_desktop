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
    public partial class ReportFrm : Form
    {
        public ReportFrm()
        {
            InitializeComponent();
        }

        public void setReportParam(string name,object value)
        {
            InvoiceReport1.SetParameterValue(name,value);
        }

        public void setReportData(List<InvoiceDetail> reportArr)
        {
           InvoiceReport1.SetDataSource(reportArr);
        }

        public void Print(int n,bool c,int start,int end)
        {
            InvoiceReport1.PrintToPrinter(n,c,start,end);
        }
    }
}
