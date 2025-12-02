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
    public partial class MessageDiaglogFrm : RoundedForm
    {
        public MessageDiaglogFrm()
        {
            InitializeComponent();
        }

        private string type;
        private string msg;
        public MessageDiaglogFrm(string type,string msg)
        {
            InitializeComponent();
            this.type = type;
            this.msg = msg;
        }

        private void MessageDiaglogFrm_Load(object sender, EventArgs e)
        {
            if(type == "success")
            {
                lbCaption.Text = "SUCCESS";
                lbCaption.ForeColor = Color.SeaGreen;
                picIcon.Image = Properties.Resources.check;
                btnClick.Text = "Continue";
                btnClick.BackColor = Color.SeaGreen;
            }else if(type == "error")
            {
                picIcon.Image = Properties.Resources.sad_face;
                lbCaption.Text = "ERROR!";
                lbCaption.ForeColor = Color.Red;
                btnClick.BackColor = Color.Red;
                btnClick.Text = "Try Again";
            }
            lbMsg.Text = msg;
        }

        private void btnClick_Click(object sender, EventArgs e)
        {
            DialogResult= DialogResult.OK;
        }
    }
}
