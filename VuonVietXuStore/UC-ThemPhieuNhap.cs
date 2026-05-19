using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace VuonVietXuStore
{
    public partial class UC_ThemPhieuNhap : UserControl
    {
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["VuonVietXuStore"].ConnectionString);

        public UC_ThemPhieuNhap()
        {
            InitializeComponent();
        }

        private void btnAddSP_Click(object sender, EventArgs e)
        {
            if (txtSP.Text == "" ||
                txtSoLuong.Text == "" ||
                txtGiaNhap.Text == "" ||
                txtNCC.Text == "")
            {
                MessageBox.Show("Nhập đầy đủ dữ liệu");
                return;
            }

            dgvCTPN.Rows.Add(
                txtSP.Text,
                txtSoLuong.Text,
                txtGiaNhap.Text
            );

            txtSP.Clear();
            txtSoLuong.Clear();
            txtGiaNhap.Clear();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                connect.Open();
                decimal tongTien = 0;

                foreach (DataGridViewRow row in dgvCTPN.Rows)
                {
                    if (row.Cells[1].Value == null)
                        continue;

                    int sl = Convert.ToInt32(row.Cells[1].Value);

                    decimal gia = Convert.ToDecimal( row.Cells[2].Value);

                    tongTien += sl * gia;
                }

                string query =
                "INSERT INTO PhieuNhap " +
                "(MaNCC, NgayNhap, TongTien) " +
                "OUTPUT INSERTED.MaPhieuNhap " +
                "VALUES " +
                "(@mancc, @ngay, @tongtien)";

                SqlCommand cmd =  new SqlCommand(query, connect);

                cmd.Parameters.AddWithValue( "@mancc", txtNCC.Text);

                cmd.Parameters.AddWithValue( "@ngay", dtNgayNhap.Value);

                cmd.Parameters.AddWithValue( "@tongtien",  tongTien);

                int maPN =
                    (int)cmd.ExecuteScalar();

                foreach (DataGridViewRow row in dgvCTPN.Rows)
                {
                    if (row.Cells[0].Value == null)
                        continue;

                    string sqlSP =
                    "SELECT MaSP " +
                    "FROM SanPham " +
                    "WHERE TenSP = @tensp";

                    SqlCommand cmdSP = new SqlCommand(sqlSP, connect);

                    cmdSP.Parameters.AddWithValue( "@tensp",row.Cells[0].Value.ToString());

                    object result = cmdSP.ExecuteScalar();

                    if (result == null)
                        continue;

                    int maSP =Convert.ToInt32(result);

                    string sqlCT =
                    "INSERT INTO ChiTietPhieuNhap " +
                    "(MaPhieuNhap, MaSP, SoLuong, GiaNhap) " +
                    "VALUES " +
                    "(@mapn, @masp, @sl, @gia)";

                    SqlCommand cmdCT =new SqlCommand(sqlCT, connect);

                    cmdCT.Parameters.AddWithValue( "@mapn", maPN);

                    cmdCT.Parameters.AddWithValue("@masp",  maSP);

                    cmdCT.Parameters.AddWithValue("@sl", row.Cells[1].Value);

                    cmdCT.Parameters.AddWithValue( "@gia", row.Cells[2].Value);

                    cmdCT.ExecuteNonQuery();

                    string updateKho =
                    "UPDATE SanPham " +
                    "SET SoLuongTon = " +
                    "SoLuongTon + @sl " +
                    "WHERE MaSP = @masp";

                    SqlCommand cmdKho = new SqlCommand(updateKho, connect);

                    cmdKho.Parameters.AddWithValue( "@sl", row.Cells[1].Value);

                    cmdKho.Parameters.AddWithValue( "@masp", maSP);

                    cmdKho.ExecuteNonQuery();
                }
                connect.Close();

                UC_NhapHang uc = new UC_NhapHang();

                uc.Dock = DockStyle.Fill;

                Panel panel = this.Parent as Panel;

                panel.Controls.Clear();

                panel.Controls.Add(uc);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            UC_NhapHang uc = new UC_NhapHang();

            uc.Dock = DockStyle.Fill;

            Panel panel = this.Parent as Panel;

            panel.Controls.Clear();

            panel.Controls.Add(uc);
        }
    }
}