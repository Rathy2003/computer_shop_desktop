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
    public partial class PayFrm : RoundedForm
    {
        public PayFrm()
        {
            InitializeComponent();
        }
        public PayFrm(double total)
        {
            InitializeComponent();
            Total = total;
           
        }

        public static double Total { get; set; }
        public static int Discount { get; set; }
        public static double DiscountPrice { get; set; }
        public static double TotalPay { get; set; }
        public static Boolean Preview { get; set; } = false;
        public static double CashReceived { get; set; }

        private void PayFrm_Load(object sender, EventArgs e)
        {
            cmbDiscount.SelectedIndex = 0;
            txtTotal.Text = Total.ToString("#,##0.00 $");
        }

        private void cmbDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            Discount = int.Parse(cmbDiscount.SelectedItem.ToString().Substring(0, cmbDiscount.SelectedItem.ToString().Length - 1));
            DiscountPrice = Total * Discount / 100;
            TotalPay = Total - DiscountPrice;
            txtDisprice.Text = DiscountPrice.ToString("#,##0.00 $");
            txtTotalPay.Text = TotalPay.ToString("#,##0.00 $");
        }

        private void txtCashReceived_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtCashReceived.Text.Trim() != "")
            {
                double cashreceived = double.Parse(txtCashReceived.Text.ToString());
                if (cashreceived == TotalPay || cashreceived <TotalPay)
                {
                    txtCashReturn.Text = "0 $";
                    lbDolar.Text = "0";
                    lbRiel.Text = "0";
                    btnPay.Enabled = false;
                    btnPay.ForeColor = Color.White;
                }
                else
                {
                    double cashreturn = cashreceived - TotalPay;
                    txtCashReturn.Text = cashreturn.ToString("#,##0.00 $");
                    lbDolar.Text = cashreturn.ToString();
                    lbRiel.Text = (cashreturn * 4200).ToString("#,##0.00");
                    btnPay.Enabled = true;
                }
            }
            else
            {
                txtCashReturn.Text = "0 $";
                lbDolar.Text = "0";
                lbRiel.Text = "0";
                btnPay.Enabled = false;
                btnPay.ForeColor = Color.White;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            CashReceived = double.Parse(txtCashReceived.Text.ToString());
            DialogResult = DialogResult.OK;
        }

        private void picBoxClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void chkPreview_CheckedChanged(object sender, EventArgs e)
        {
            Preview = !Preview;
        }

        private void txtCashReceived_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
    }
}
