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
    public partial class EditCategoryFrm : RoundedForm
    {
        public EditCategoryFrm()
        {
            InitializeComponent();
        }

        public EditCategoryFrm(string catName)
        {
            InitializeComponent();
            txtCatename.Text = catName;
            txtCatename.SelectionStart = txtCatename.Text.Length;
        }

        public string CatName { get; set; }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CatName = txtCatename.Text.Trim();
            DialogResult = DialogResult.OK;
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            DialogResult=DialogResult.Cancel;
        }
    }
}
