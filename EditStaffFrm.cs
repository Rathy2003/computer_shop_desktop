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
    public partial class EditStaffFrm : RoundedForm
    {
        public EditStaffFrm()
        {
            InitializeComponent();
        }

        public string SName { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string Tel { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Address { get; set; }
        public DateTime HireDate { get; set; }
        public string Status { get; set; }
        public string Shift {  get; set; }
        public string Salary { get; set; }

        public EditStaffFrm(DataGridViewRow row)
        {
            InitializeComponent();
            txtName.Text = row.Cells[1].Value + "";
            dtDob.Value = DateTime.Parse(row.Cells[2].Value.ToString());
            cmbGender.SelectedIndex = row.Cells[3].Value.ToString() == "M" ? 0 : row.Cells[3].Value.ToString() == "F" ? 1 : 2;
            txtTel.Text = row.Cells[4].Value + "";
            txtEmail.Text = row.Cells[5].Value + "";
            cmbPosition.SelectedItem = row.Cells[6].Value + "";
            txtSalary.Text = row.Cells[7].Value + "";
            cmbShift.SelectedItem = row.Cells[8].Value;
            dtHire.Value = DateTime.Parse(row.Cells[9].Value + "");
            cmbStatus.SelectedItem = row.Cells[10].Value.ToString();

            txtName.SelectionStart = txtName.Text.Length;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            SName = txtName.Text;
            Gender = cmbGender.SelectedItem.ToString() == "Male" ? "M" : cmbGender.SelectedItem.ToString() == "Female"? "F" : "O";
            Salary = "";
            if (txtSalary.Text.Trim().Contains("$"))
            {
                string[] arr = txtSalary.Text.Split('$');
                foreach (string x in arr)
                {
                    if (x.Trim() != "")
                        Salary = x;
                }
            }
            else
                Salary = txtSalary.Text;


            Shift = cmbShift.SelectedItem.ToString();
            DOB = dtDob.Value;
            HireDate = dtHire.Value;
            Status = cmbStatus.SelectedItem.ToString();
            Tel = txtTel.Text;
            Email = txtEmail.Text;
            Position = cmbPosition.SelectedItem.ToString();
        }

        private void picClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
