using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }


        int selectedRow = -1;
        bool isHaveImage = false;
        public void getUsers()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblUsers",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                dgvUsers.Rows.Clear();
                while (dr.Read()) { 
                    string id = dr[0].ToString();
                    string name = dr[1].ToString();
                    string email = dr[2].ToString();
                    string role = dr[4].ToString();
                    byte[] photo = (byte[])dr[5];
                    dgvUsers.Rows.Add(id,name,email,role,Helper.convertByteToImage(photo));
                }
                cmd.Dispose();
                dr.Close();
                dgvUsers.ClearSelection();
            }
            catch (SqlException ex) {

                MessageBox.Show(ex.Message);
            }
        }

        private bool checkUsername(string username)
        {
            bool isExist = false;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT UID FROM tblusers WHERE lower(name)='"+username.ToLower()+"'",DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    isExist = true;
                }
                dr.Close();
                cmd.Dispose();
            }catch(SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return isExist;
        }

        private bool checkEmail (string email)
        {
            bool isExist = false;
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT UID FROM tblusers WHERE lower(email)='" + email.ToLower() + "'", DataConnection.DataCon);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    isExist = true;
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return isExist;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            Image userprofile = picUser.Image;
            if (username != "" && email != "" && password != "")
            {
                if (isHaveImage)
                {
                    if (!checkUsername(username))
                    {
                        if (!checkEmail(email))
                        {
                            try
                            {
                                SqlCommand cmd = new SqlCommand("INSERT INTO tblUsers (name,email,password,role,photo) VALUES(@name,@email,HashBytes('SHA1',@password),@role,@photo)", DataConnection.DataCon);
                                cmd.Parameters.AddWithValue("@name", username);
                                cmd.Parameters.AddWithValue("@email", email);
                                cmd.Parameters.AddWithValue("@password", password);
                                cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@photo", Helper.convertImageToByte(userprofile));
                                cmd.ExecuteNonQuery();
                                cmd.Dispose();
                                getUsers();
                                MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "User has been added.");
                                Helper.blurBackground(msd);
                                clear();
                            }
                            catch (SqlException ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        else
                        {
                            MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "This Email Address already exist.");
                            Helper.blurBackground(msd);
                        }
                    }
                    else
                    {
                        MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "This Username already exist.");
                        Helper.blurBackground(msd);
                    }
                }
                else
                {
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Please choose image.");
                    Helper.blurBackground(msd);
                }
            }
            else
            {
                MessageDiaglogFrm msd = new MessageDiaglogFrm("error", "Text fields can't be null.");
                Helper.blurBackground(msd);
            }
        }

        private void clear()
        {
            txtUserName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = 1;
            if (isHaveImage)
            {
                picUser.Image = Properties.Resources.images;
                isHaveImage = false;
            }

        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex>=0)
                selectedRow = e.RowIndex;
        }

        private void dgvUsers_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                selectedRow = e.RowIndex;
                dgvUsers.Rows[e.RowIndex].Selected = true;
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditUserFrm euf = new EditUserFrm(dgvUsers.Rows[selectedRow]);
            int id = int.Parse(dgvUsers.Rows[selectedRow].Cells[0].Value.ToString());
            if(Helper.blurBackground(euf) == DialogResult.OK)
            {
                try
                {
                    string sql = "UPDATE tblUsers SET name=@name,email=@email,role=@role,photo=@photo WHERE uid="+id;
                    if (euf.IsChangePassword)
                        sql = "UPDATE tblUsers SET name=@name,email=@email,password=HashBytes('SHA1',@password),role=@role,photo=@photo WHERE uid=" + id;
                    SqlCommand cmd = new SqlCommand(sql,DataConnection.DataCon);
                    cmd.Parameters.AddWithValue("@name", euf.Username);
                    cmd.Parameters.AddWithValue("@email", euf.Email);
                    if(euf.IsChangePassword)
                        cmd.Parameters.AddWithValue("@password", euf.Password);
                    cmd.Parameters.AddWithValue("@role", euf.Role);
                    cmd.Parameters.AddWithValue("@photo", Helper.convertImageToByte(euf.Profile));
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    getUsers();
                    MessageDiaglogFrm msd = new MessageDiaglogFrm("success", "User has been updated.");
                    Helper.blurBackground(msd);
                    dgvUsers.Rows[selectedRow].Selected = true;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //DialogResult dr = MessageBox.Show("Are You Really Want To Delete This User..?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            DeletePopUpFrm dpf = new DeletePopUpFrm("User");
            if(Helper.blurBackground(dpf) == DialogResult.Yes)
            {
                try
                {
                    int id = int.Parse(dgvUsers.Rows[selectedRow].Cells[0].Value.ToString());
                    string sql = "DELETE FROM tblUsers WHERE uid=" + id;
                    SqlCommand cmd = new SqlCommand(sql, DataConnection.DataCon);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    getUsers();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void picUser_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Filter = "Images File | *.jpg;*.jpeg;*.png";
            DialogResult dr = of.ShowDialog();
            if (dr == DialogResult.OK) { 
                picUser.Image = Image.FromFile(of.FileName);
                isHaveImage = true;
            }
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 1;
        }
    }
}
