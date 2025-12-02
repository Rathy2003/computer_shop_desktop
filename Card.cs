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
    public partial class Card : UserControl
    {
        public Card(string caption, string total,Image icon,Color bg)
        {
            InitializeComponent();
            lbTotal.Text = total;
            lbCaption.Text = caption;
            picIcon.Image = icon;
            panel2.BackColor = bg;
        }
    }
}
