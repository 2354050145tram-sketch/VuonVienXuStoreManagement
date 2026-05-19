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
using System.Configuration;

namespace VuonVietXuStore
{
    public partial class Form1 : Form
    {
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["VuonVietXuStore"].ConnectionString);
        public Form1()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
        }

        public bool checkConnection()
        {
            if (connect.State == ConnectionState.Closed)
            {
                return true;
            }
            else
                return false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (checkConnection())
            {

                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM users WHERE username= @usern AND password= @pass";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count > 0)
                        {
                            NhapHang nh = new NhapHang();
                            nh.Show();

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Sai ten tai khoan hoac mat khau!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ket noi that bai: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }

        private bool isShowPassword = false;

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (isShowPassword)
            {
                txtPassword.UseSystemPasswordChar = true;
                pictureBox1.Image = Properties.Resources.eyeclose;
                isShowPassword = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
                pictureBox1.Image = Properties.Resources.Eye;
                isShowPassword = true;
            }
        }
    }
}

