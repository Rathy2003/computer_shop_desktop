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
    public partial class DeletePopUpFrm : Form
    {
        public DeletePopUpFrm()
        {
            InitializeComponent();
        }
        public DeletePopUpFrm(string delete_type)
        {
            InitializeComponent();
            _delete_type = delete_type;
           
        }

        private string _delete_type;

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void DeletePopUpFrm_Load(object sender, EventArgs e)
        {
            string a = _delete_type.ToUpper().Substring(0,1);
            string b = _delete_type.ToLower().Substring(1,_delete_type.Length-1);
            lbTitle.Text = string.Concat("Delete ", a + b, "?");
            lbMsg.Text = string.Concat("Are you sure you want to delete this ", _delete_type.ToLower(), "?");
        }
    }
}
