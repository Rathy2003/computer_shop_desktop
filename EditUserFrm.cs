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
    public partial class EditUserFrm : RoundedForm
    {
        public EditUserFrm()
        {
            InitializeComponent();
        }


        public bool IsChangePassword { get; set; } = false;
        public string Username {  get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public Image Profile {  get; set; }
        public string Role { get; set; }
        public EditUserFrm(DataGridViewRow row)
        {
            InitializeComponent();

            txtUserName.Text = row.Cells[1].Value + "";
            txtEmail.Text = row.Cells[2].Value + "";
            cmbRole.SelectedItem = row.Cells[3].Value;
            picUser.Image = (Image)row.Cells[4].Value;
        }

        private void cmbChangePassword_CheckedChanged(object sender, EventArgs e)
        {
            if(txtPassword.Enabled == false)
                txtPassword.Enabled = true;
            else
                txtPassword.Enabled = false;
            IsChangePassword = !IsChangePassword;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void picUser_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "Images File | *jpg;*jpeg;*png";
            DialogResult dia = of.ShowDialog();
            if (dia == DialogResult.OK) { 
                picUser.Image = Image.FromFile(of.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(IsChangePassword)
                Password = txtPassword.Text;
            Username = txtUserName.Text;
            Role = cmbRole.SelectedItem.ToString();
            Email = txtEmail.Text;
            Profile = picUser.Image;
            DialogResult = DialogResult.OK;
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
