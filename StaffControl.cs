using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class StaffControl : UserControl
    {
        public StaffControl()
        {
            InitializeComponent();
            //getStaffs();
        }

        private void StaffControl_Load(object sender, EventArgs e)
        {
            cmbFilter.SelectedIndex = 1;
            cmbShift.SelectedIndex = 0;
        }

        public void getStaffs()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblStaffs",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                dgvStaff.Rows.Clear();
                while (dr.Read()) {
                    double salary = double.Parse(dr[6] + "");
                    int id = Convert.ToInt32(dr[0].ToString());
                    DateTime dob = (DateTime)dr[2];
                    DateTime hireDate = (DateTime)dr[9];
                    
                    dgvStaff.Rows.Add(id, dr[1]+"", dob.ToString("dd-MM-yyyy"), dr[3] + "", dr[4] + "", dr[8] + "", dr[5] + "", salary.ToString("#,##.00 $"), dr[7] + "", hireDate.ToString("dd-MM-yyyy") + "", dr[10]+"");
                
                }
                cmd.Dispose();
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeletePopUpFrm dpf = new DeletePopUpFrm("Staff");
            if (Helper.blurBackground(dpf) == DialogResult.Yes)
            {
                deleteStaff();
            }
        }

        private void deleteStaff()
        {
            if (seletedID > 0)
            { 
                    try
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM tblStaffs WHERE SID=" + seletedID + "", DataConnection.DataCon);
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                        getStaffs();
                        dgvStaff.ClearSelection();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
            }
        }

        int seletedID = -1;
        int seletedRow = -1;
        private void dgvStaff_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right) {
                dgvStaff.ClearSelection();
                seletedRow = e.RowIndex;
                seletedID = int.Parse(dgvStaff.Rows[e.RowIndex].Cells[0].Value.ToString());
                dgvStaff.Rows[e.RowIndex].Selected = true;
            
            }
        }

        private void clearForm()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtTel.Text = "";
            cmbPosition.SelectedIndex = -1;
            txtSalary.Text = "";
            cmbGender.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            cmbShift.SelectedIndex = 0;
            dtHire.Value = DateTime.Now;
            dtDob.Value = DateTime.Parse("7/11/1999 7:35 PM");
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() != "" && txtEmail.Text.Trim() != "" && txtSalary.Text.Trim() != "" && txtTel.Text.Trim() != "")
            {
                if (cmbPosition.SelectedIndex == -1)
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Choose Position.");
                    Helper.blurBackground(msd);
                }
                else if (cmbStatus.SelectedIndex == -1)
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Choose Status.");
                    Helper.blurBackground(msd);
                }
                else if (cmbGender.SelectedIndex == -1)
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please Choose Gender.");
                    Helper.blurBackground(msd);
                }
                else
                {
                    double salary = 0;
                    if (txtSalary.Text.Trim().Contains("$"))
                    {
                        string[] arr = txtSalary.Text.Split('$');
                        foreach (string x in arr)
                        {
                            if (x.Trim() != "")
                                salary = Convert.ToDouble(x);
                        }
                    }else
                        salary = double.Parse(txtSalary.Text.Trim());
                    string name = txtName.Text.Trim();
                    string position = cmbPosition.SelectedItem.ToString();
                    char gender = cmbGender.SelectedIndex == 0 ? 'M' : cmbGender.SelectedIndex == 1 ? 'F' : 'O';
                    string shift = cmbShift.SelectedItem.ToString();
                    string tel = txtTel.Text.Trim();
                    string email = txtEmail.Text.Trim();
                    string status = cmbStatus.SelectedItem + "";
                    DateTime dob = dtDob.Value;
                    DateTime hire = dtHire.Value;
                    if (name != "" && shift != "")
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("INSERT INTO tblStaffs VALUES(@SName,@dob,@gender,@tel,@position,@salary,@shift,@email,@hire,@status)", DataConnection.DataCon);
                            cmd.Parameters.AddWithValue("@SName", name);
                            cmd.Parameters.AddWithValue("@dob", dob);
                            cmd.Parameters.AddWithValue("@gender", gender);
                            cmd.Parameters.AddWithValue("@tel", tel);
                            cmd.Parameters.AddWithValue("@email", email);
                            cmd.Parameters.AddWithValue("@hire", hire);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@position", position);
                            cmd.Parameters.AddWithValue("@salary", salary);
                            cmd.Parameters.AddWithValue("@shift", shift);
                            cmd.ExecuteNonQuery();
                            cmd.Dispose();
                            getStaffs();

                            MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "New staff has been added.");
                            Helper.blurBackground(msd);
                            clearForm();
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }

            }
            else
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please fill out this text fields.");
                Helper.blurBackground(msd);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearForm();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditStaffFrm esf = new EditStaffFrm(dgvStaff.Rows[seletedRow]);
            if(Helper.blurBackground(esf) == DialogResult.Yes)
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblStaffs SET sname=@sname,dob=@dob,sex=@sex,tel=@tel,position=@position,salary=@salary,shift=@shift,email=@email,hiredate=@hiredate,status=@status WHERE SID=@id", DataConnection.DataCon);
                    cmd.Parameters.AddWithValue("@id", seletedID);
                    cmd.Parameters.AddWithValue("@sname", esf.SName);
                    cmd.Parameters.AddWithValue("@dob", esf.DOB);
                    cmd.Parameters.AddWithValue("@sex", esf.Gender);
                    cmd.Parameters.AddWithValue("@tel", esf.Tel);
                    cmd.Parameters.AddWithValue("@position", esf.Position);
                    cmd.Parameters.AddWithValue("@salary", esf.Salary.Substring(0, esf.Salary.Length - 2));
                    cmd.Parameters.AddWithValue("@shift", esf.Shift);
                    cmd.Parameters.AddWithValue("@email", esf.Email);
                    cmd.Parameters.AddWithValue("@hiredate", esf.HireDate);
                    cmd.Parameters.AddWithValue("@status", esf.Status);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    getStaffs();
                    dgvStaff.ClearSelection();
                    dgvStaff.Rows[seletedRow].Selected = true;
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "Staff has been updated.");
                    Helper.blurBackground(msd);
                    
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() != "")
            {
                try
                {
                    string query = "SELECT * FROM tblStaffs WHERE sname LIKE '%" + txtSearch.Text.Trim() + "%'";
                    if (cmbFilter.SelectedIndex == 0)
                        query = "SELECT * FROM tblStaffs WHERE sid="+int.Parse(txtSearch.Text.Trim());
                    SqlCommand cmd = new SqlCommand(query, DataConnection.DataCon);
                    SqlDataReader dr = cmd.ExecuteReader();
                    dgvStaff.Rows.Clear();
                    while (dr.Read())
                    {
                        double salary = double.Parse(dr[6] + "");
                        int id = Convert.ToInt32(dr[0].ToString());
                        dgvStaff.Rows.Add(id, dr[1] + "", dr[2] + "", dr[3] + "", dr[4] + "", dr[8] + "", dr[5] + "", salary.ToString("#,##.00 $"), dr[7] + "", dr[9] + "", dr[10] + "");

                    }
                    cmd.Dispose();
                    dr.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                getStaffs();
            }
        }

        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
                getStaffs();
        }
    }
}
