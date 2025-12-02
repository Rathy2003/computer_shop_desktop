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
    public partial class EditBrandFrm : RoundedForm
    {
        public EditBrandFrm()
        {
            InitializeComponent();
        }

        public EditBrandFrm(string name, Image pic)
        {
            InitializeComponent();
            BName = name;
            Pic = pic;
            txtName.Text = BName;
            picBrand.Image = Pic;
            txtName.Focus();
            txtName.SelectionStart = txtName.Text.Length;
        }

        public string BName { get; set; }
        public Image Pic { get; set; }
        

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            BName = txtName.Text.Trim();
            Pic = picBrand.Image;
            DialogResult = DialogResult.OK;
        }

        private void picBrand_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Images File | *.jpg;*.jpeg;*.png";
            DialogResult dr = opf.ShowDialog();
            if(dr == DialogResult.OK)
                picBrand.Image = Image.FromFile(opf.FileName);
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
