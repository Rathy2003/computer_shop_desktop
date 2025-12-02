using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerShopFinal
{
    public partial class LoginFrm : RoundedForm
    {
        public LoginFrm()
        {
            InitializeComponent();
        }
        private void chShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (username != "" && password != "")
            {
                try
                {
                    DataConnection.connectDatabase(".", "computershop_db", "sa", "123456");
                    SqlCommand cmd = new SqlCommand("SELECT name,email,photo,role,UID FROM tblUsers WHERE (email=@email OR name=@email) AND password=HashBytes('SHA1', @password)",DataConnection.DataCon);
                    cmd.Parameters.AddWithValue("email", username);
                    cmd.Parameters.AddWithValue("password", password);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read()) {
                        DataConnection.Username = dr[0].ToString();
                        DataConnection.Role  = dr[3].ToString();
                        DataConnection.Profile = Helper.convertByteToImage((byte[])dr[2]);
                        DataConnection.UserID = int.Parse(dr[4] + "");
                        dr.Close();
                        cmd.Dispose();
                        this.Hide();
                        Helper.LoginFrm = this;
                        new MainFrm().Show();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Username or Email or Password");
                        dr.Close();
                        cmd.Dispose();
                    }
                    
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            else
            {
                MessageBox.Show("Please Enter Username or Email and Password.");
            }

        }
    }
}
