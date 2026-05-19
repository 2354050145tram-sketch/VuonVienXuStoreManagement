using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VuonVietXuStore
{
    public partial class UC_ThemSP : UserControl
    {
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["VuonVietXuStore"].ConnectionString);

        public UC_ThemSP()
        {
            InitializeComponent();

            LoadDanhMuc();
        }

        private void LoadDanhMuc()
        {
            string query =
                "SELECT MaDanhMuc, TenDanhMuc " +
                "FROM DanhMuc";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connect);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            cboDanhMuc.DataSource = dt;

            cboDanhMuc.DisplayMember = "TenDanhMuc";

            cboDanhMuc.ValueMember = "MaDanhMuc";

            cboDanhMuc.SelectedIndex = -1;
        }
        private void btnSave_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                connect.Open();

                string query =
                "INSERT INTO SanPham " +
                "(" +
                "TenSP, " +
                "MaDanhMuc, " +
                "SoLuongTon, " +
                "GiaNhap, " +
                "GiaBan" +
                ") " +
                "VALUES " +
                "(" +
                "@tensp, " +
                "@madm, " +
                "@soluong, " +
                "@gianhap, " +
                "@giaban" +
                ")";

                SqlCommand cmd = new SqlCommand(query, connect);

                cmd.Parameters.AddWithValue("@tensp",txtSP.Text);

                cmd.Parameters.AddWithValue( "@madm", cboDanhMuc.SelectedValue);

                cmd.Parameters.AddWithValue( "@soluong", int.Parse(txtSoLuong.Text));

                cmd.Parameters.AddWithValue( "@gianhap",decimal.Parse(txtGiaNhap.Text));

                cmd.Parameters.AddWithValue( "@giaban", decimal.Parse(txtGiaBan.Text));

                cmd.ExecuteNonQuery();

                connect.Close();

                UC_SanPham uc = new UC_SanPham();

                uc.Dock = DockStyle.Fill;

                Panel panel = this.Parent as Panel;

                if (panel != null)
                {
                    panel.Controls.Clear();
                    panel.Controls.Add(uc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click( object sender, EventArgs e)
        {
            UC_SanPham uc = new UC_SanPham();

            uc.Dock = DockStyle.Fill;

            Panel panel = this.Parent as Panel;

            if (panel != null)
            {
                panel.Controls.Clear();
                panel.Controls.Add(uc);
            }
        }
    }
}