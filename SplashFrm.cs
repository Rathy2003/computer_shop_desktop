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
    public partial class SplashFrm : RoundedForm
    {
        public SplashFrm()
        {
            InitializeComponent();
        }

        string[] loadingData = { "Write Code Design UI : TAN RATHY", "Logo And Icon : KIM SOVATHANA", "Find Data And Images: CHHOUR ECHHEAN", "Optimize UI and Testing : NORN SOKLYDA and HOR NAYHEAK" };

        int i = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(pnLoading.Width < 957)
            {
                pnLoading.Width += 10;

            }else if(pnLoading.Width >= 957)
            {
                timer1.Stop();
                timer2.Stop();
                this.Hide();
                new LoginFrm().Show();
            }
        }

        private void SplashFrm_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (i <= loadingData.Length - 1)
            {
                lbLoading.Text = loadingData[i];
                i++;
            }
        }
    }
}
