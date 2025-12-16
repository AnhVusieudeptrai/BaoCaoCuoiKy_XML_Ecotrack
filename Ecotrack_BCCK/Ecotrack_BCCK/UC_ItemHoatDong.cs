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

namespace Ecotrack_BCCK
{
    public partial class UC_ItemHoatDong : UserControl
    {
        public class HoanThanhEventArgs : EventArgs
        {
            public string Ten { get; set; }
            public DateTime Ngay { get; set; }
            public int Diem { get; set; }
        }

        public event EventHandler<HoanThanhEventArgs> HoanThanh;

        private string connStr = @"Data Source=localhost;Initial Catalog = dbECOTRACK; Integrated Security = True";
        public int MaHoatDong { get; set; }
        public UC_ItemHoatDong()
        {
            InitializeComponent();
            lblTrangThai.Visible = false;
        }

        private void UC_ItemHoatDong_Load(object sender, EventArgs e)
        {

        }

        public void SetTrangThaiHoanThanh()
        {
            btnHoanThanh.Visible = false;
            lblTrangThai.Text = "Đã hoàn thành";
            lblTrangThai.ForeColor = Color.Green;
            lblTrangThai.Visible = true;

            this.BackColor = Color.FromArgb(230, 255, 230);
        }

        public void SetData(int ma, string ten, string mota, string danhmuc, int diem)
        {
            MaHoatDong = ma;
            lblTen.Text = ten;
            lblMoTa.Text = mota;
            lblDanhMuc.Text = danhmuc;
            lblDiem.Text = "+" + diem + " điểm";
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_DangKyHoatDong", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaNguoiDung", 2);
                cmd.Parameters.AddWithValue("@MaHoatDong", MaHoatDong);
                cmd.Parameters.AddWithValue("@GhiChu", DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Bạn đã hoàn thành hoạt động!", "Thông báo");
            //ĐỔI TRẠNG THÁI SAU KHI BẤM OK
            btnHoanThanh.Visible = false;      // Ẩn nút
            lblTrangThai.Visible = true;       // Hiện label
            lblTrangThai.Text = "Đã hoàn thành";
            lblTrangThai.ForeColor = Color.Green;
            SetTrangThaiHoanThanh();

            // Gửi dữ liệu lên Form
            HoanThanh?.Invoke(
                this,
                new HoanThanhEventArgs
                {
                    Ten = lblTen.Text,
                    Ngay = DateTime.Now,
                    Diem = int.Parse(lblDiem.Text.Replace("+", "").Replace(" điểm", ""))
                }
            );
        }


    }
}

