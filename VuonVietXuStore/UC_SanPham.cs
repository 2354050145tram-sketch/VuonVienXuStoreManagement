using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VuonVietXuStore
{
    public partial class UC_SanPham : UserControl
    {
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["VuonVietXuStore"].ConnectionString);
        public UC_SanPham()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                var connStr = ConfigurationManager.ConnectionStrings["VuonVietXuStore"];

                if (connStr != null)
                {
                    connect = new SqlConnection(connStr.ConnectionString);

                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            string query =
            "SELECT " +
            "sp.MaSP, " +
            "sp.TenSP, " +
            "dm.TenDanhMuc, " +
            "sp.SoLuongTon, " +
            "sp.GiaNhap, " +
            "sp.GiaBan " +
            "FROM SanPham sp " +
            "JOIN DanhMuc dm " +
            "ON sp.MaDanhMuc = dm.MaDanhMuc";

            SqlDataAdapter adapter =
                new SqlDataAdapter(query, connect);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dgvSanPham.DataSource = dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            UC_ThemSP uc = new UC_ThemSP();

            uc.Dock = DockStyle.Fill;

            Panel panel = this.Parent as Panel;

            if (panel != null)
            {
                panel.Controls.Clear();
                panel.Controls.Add(uc);
            }
        }

        private void UC_SanPham_Load(object sender, EventArgs e)
        {
            dgvSanPham.RowHeadersVisible = false;

            foreach (DataGridViewColumn col in dgvSanPham.Columns)
            {
                col.Frozen = false;
            }

            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();

            btnDelete.Name = "Delete";

            btnDelete.HeaderText = "";

            btnDelete.Text = "🗑";

            btnDelete.UseColumnTextForButtonValue = true;

            dgvSanPham.Columns.Add(btnDelete);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string query = "SELECT * FROM SanPham " +  "WHERE TenSP LIKE @ten";

            SqlDataAdapter adapter =  new SqlDataAdapter(query, connect);

            adapter.SelectCommand.Parameters.AddWithValue( "@ten", "%" + txtSearch.Text + "%");

            DataTable dt =  new DataTable();

            adapter.Fill(dt);

            dgvSanPham.DataSource = dt;
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

                UC_SuaSP uc = new UC_SuaSP(Convert.ToInt32( row.Cells["MaSP"].Value),

                        row.Cells["TenSP"].Value.ToString(),

                        Convert.ToInt32( row.Cells["SoLuongTon"].Value),

                        Convert.ToDecimal( row.Cells["GiaNhap"] .Value),

                        Convert.ToDecimal( row.Cells["GiaBan"].Value)
                    );

                uc.Dock = DockStyle.Fill;

                Panel panel = this.Parent as Panel;

                panel.Controls.Clear();

                panel.Controls.Add(uc);
            }
        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSanPham.Columns[e.ColumnIndex].Name == "Delete")
            {
                int maSP = Convert.ToInt32( dgvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value);

                DialogResult result =
                    MessageBox.Show( "Xóa sản phẩm?","Thông báo", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    connect.Open();

                    string query =
                    "DELETE FROM SanPham " +
                    "WHERE MaSP = @id";

                    SqlCommand cmd = new SqlCommand(query, connect);

                    cmd.Parameters.AddWithValue("@id", maSP);

                    cmd.ExecuteNonQuery();

                    connect.Close();

                    LoadData();
                }
            }
        }
    }
}
