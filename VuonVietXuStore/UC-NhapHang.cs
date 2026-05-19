using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VuonVietXuStore
{
    public partial class UC_NhapHang : UserControl
    {
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["VuonVietXuStore"].ConnectionString);

        private bool isLoaded = false;

        public UC_NhapHang()
        {
            InitializeComponent();

            this.Load += UC_NhapHang_Load;
        }
        private void UC_NhapHang_Load(object sender, EventArgs e)
        {
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT MaPhieuNhap, NgayNhap, TongTien FROM PhieuNhap";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridView1.DataSource = dt;

            isLoaded = true;

            if (dataGridView1.Columns["TongTien"] != null)
            {
                dataGridView1.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void LoadUC(UserControl uc)
        {
            Control parent = this;

            while (parent != null && !(parent is Panel))
            {
                parent = parent.Parent;
            }

            Panel panel = parent as Panel;

            if (panel != null)
            {
                panel.Controls.Clear();

                uc.Dock = DockStyle.Fill;

                panel.Controls.Add(uc);

                uc.BringToFront();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoadUC(new UC_ThemPhieuNhap());
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!isLoaded) return;

            if (e.RowIndex < 0) return;

            if (dataGridView1.Rows[e.RowIndex].Cells["MaPhieuNhap"].Value == null)
                return;

            int maPN = Convert.ToInt32( dataGridView1.Rows[e.RowIndex].Cells["MaPhieuNhap"].Value);

            LoadUC(new UC_CTPN(maPN));
        }
    }
}