using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecotrack_BCCK
{
    public partial class Admin_QLHD : Form
    {
        string connStr = @"Data Source=localhost;Initial Catalog=dbECOTRACK;Integrated Security=True";
        private int selectedUserId = -1;
        private LocalWebServer serverAdmin;
        public Admin_QLHD()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Ẩn form hiện tại
                this.Hide();

                // Quay về form Login
                Login login = new Login();
                login.Show();

                // Đóng form User_HD (tắt luôn server nếu có)
                this.Close();
            }
        }

        private void Admin_QLHD_Load(object sender, EventArgs e)
        {
            dgvThongKe.AutoGenerateColumns = false;
            LoadHoatDong();
            LoadDanhMuc();
        }
        //Load các hoạt động
        private void LoadHoatDong()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            SELECT 
                MaHoatDong,
                TenHoatDong,
                MoTa,
                DanhMuc,
                DiemThuong,
                HoatDong
            FROM HoatDongSongXanh";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false; // QUAN TRỌNG
                dataGridView1.DataSource = dt;


            }
        }

        //Load dữ liệu từ DB
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            SELECT 
                MaHoatDong,
                TenHoatDong,
                DanhMuc,
                DiemThuong,
                CASE WHEN HoatDong = 1 THEN N'Đang hoạt động' ELSE N'Ngừng' END AS TrangThai
            FROM HoatDongSongXanh";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }

            dataGridView1.Columns["MaHoatDong"].HeaderText = "Mã";
            dataGridView1.Columns["TenHoatDong"].HeaderText = "Tên hoạt động";
            dataGridView1.Columns["DanhMuc"].HeaderText = "Danh mục";
            dataGridView1.Columns["DiemThuong"].HeaderText = "Điểm thưởng";
            dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";
        }


        //Dọn dẹp text
        private void ClearText()
        {
            txtMa.Clear();
            txtTenHD.Clear();
            txtMoTa.Clear();
            txtDiemThuong.Clear();
            txtSearch.Clear();
            cbbDanhMuc.SelectedIndex = -1;
        }


        private void tab1_Click(object sender, EventArgs e)
        {

        }

        //Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenHD.Text == "" || txtDiemThuong.Text == "" || cbbDanhMuc.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            INSERT INTO HoatDongSongXanh (TenHoatDong, MoTa, DanhMuc, DiemThuong, HoatDong)
            VALUES (@Ten, @MoTa, @DanhMuc, @Diem, 1)"; // mặc định đang hoạt động

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", txtTenHD.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);
                cmd.Parameters.AddWithValue("@DanhMuc", cbbDanhMuc.Text);
                cmd.Parameters.AddWithValue("@Diem", int.Parse(txtDiemThuong.Text));

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm thành công!");
            LoadHoatDong();
            ClearText();
        }


        //Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            UPDATE HoatDongSongXanh
            SET TenHoatDong=@Ten, MoTa=@MoTa, DanhMuc=@DanhMuc, DiemThuong=@Diem
            WHERE MaHoatDong=@Ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", txtTenHD.Text);
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text);
                cmd.Parameters.AddWithValue("@DanhMuc", cbbDanhMuc.Text);
                cmd.Parameters.AddWithValue("@Diem", int.Parse(txtDiemThuong.Text));
                cmd.Parameters.AddWithValue("@Ma", int.Parse(txtMa.Text));

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sửa thành công!");
            LoadHoatDong();
        }


        //Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "")
            {
                MessageBox.Show("Chọn dòng cần xóa!");
                return;
            }

            if (MessageBox.Show("Xóa hoạt động này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "DELETE FROM HoatDongSongXanh WHERE MaHoatDong=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", int.Parse(txtMa.Text));
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Xóa thành công!");
            LoadHoatDong();
            ClearText();
        }


        private void LoadMoTa(int ma)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT MoTa FROM HoatDongSongXanh WHERE MaHoatDong=@ma", conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                object kq = cmd.ExecuteScalar();
                txtMoTa.Text = kq?.ToString() ?? "";
            }
        }
        private string GetMoTa(int ma)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT MoTa FROM HoatDongSongXanh WHERE MaHoatDong = @ma";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", ma);

                object result = cmd.ExecuteScalar();
                return result == null ? "" : result.ToString();
            }
        }

        //Chọn dòng
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.CurrentRow == null)
                return;

            DataGridViewRow row = dataGridView1.CurrentRow;

            txtMa.Text = row.Cells["MaHoatDong"].Value?.ToString();
            txtTenHD.Text = row.Cells["TenHoatDong"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
            txtDiemThuong.Text = row.Cells["DiemThuong"].Value?.ToString();
            cbbDanhMuc.Text = row.Cells["DanhMuc"].Value?.ToString();
            txtTrangThai.Text = row.Cells["HoatDong"].Value?.ToString();
        }


        //Load danh mục
        private void LoadDanhMuc()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT DISTINCT DanhMuc FROM HoatDongSongXanh WHERE DanhMuc IS NOT NULL";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader rd = cmd.ExecuteReader();

                cbbDanhMuc.Items.Clear();

                while (rd.Read())
                {
                    cbbDanhMuc.Items.Add(rd.GetString(0));
                }
            }
        }

        //Tìm kiểm
        private void Search()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
            SELECT 
                MaHoatDong,
                TenHoatDong,
                MoTa,
                DanhMuc,
                DiemThuong,
                HoatDong
            FROM HoatDongSongXanh
            WHERE TenHoatDong LIKE @search";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
            }
        }

        //Load Thống kê
        private void LoadThongKe()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
        SELECT 
            nd.MaNguoiDung,
            nd.HoTen AS TenNguoiDung,
            SUM(ls.DiemNhanDuoc) AS TongDiem,
            COUNT(ls.MaBanGhi) AS SoHoatDong
        FROM NguoiDung nd
        LEFT JOIN LichSuHoatDong ls 
            ON nd.MaNguoiDung = ls.MaNguoiDung
        WHERE nd.VaiTro = N'Người dùng'
        GROUP BY nd.MaNguoiDung, nd.HoTen
        ORDER BY TongDiem DESC
        ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);               
                dgvThongKe.DataSource = dt;
            }
        }



        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tab2_Click(object sender, EventArgs e)
        {

        }

        private void tabQLHĐ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabQLHĐ.SelectedIndex == 1)
            {
                LoadThongKe();
            }
        }

        //Chọn dòng thống kê
        private void dgvThongKe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;  // Bỏ header
            DataGridViewRow row = dgvThongKe.Rows[e.RowIndex];
            selectedUserId = Convert.ToInt32(row.Cells["MaNguoiDung"].Value);
        }

        //Xóa thống kê
        private void btnXoaa_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1)
            {
                MessageBox.Show("Vui lòng chọn người dùng cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa người dùng này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "DELETE FROM NguoiDung WHERE MaNguoiDung=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ma", selectedUserId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Xóa thành công!");
            selectedUserId = -1;
            LoadThongKe();
        }



        //Xuất báo cáo
        private void btnXuatBaoCao_Click_1(object sender, EventArgs e)
        {
            {
                try
                {
                    // 1. Tạo DataTable đúng tên
                    DataTable dt = new DataTable("ThongKeList");

                    dt.Columns.Add("MaNguoiDung");
                    dt.Columns.Add("HoTen");
                    dt.Columns.Add("TongDiem");
                    dt.Columns.Add("SoHoatDong");

                    // 2. Trường hợp chọn dòng
                    if (dgvThongKe.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dgvThongKe.SelectedRows)
                        {
                            if (!row.IsNewRow)
                            {
                                dt.Rows.Add(
                                    row.Cells["MaNguoiDung"].Value.ToString(),
                                    row.Cells["TenNguoiDung"].Value.ToString(),
                                    row.Cells["TongDiem"].Value.ToString(),
                                    row.Cells["SoHoatDong"].Value.ToString()
                                );
                            }
                        }
                    }
                    else
                    {
                        // 3. Không chọn → xuất toàn bộ
                        foreach (DataGridViewRow row in dgvThongKe.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                dt.Rows.Add(
                                    row.Cells["MaNguoiDung"].Value.ToString(),
                                    row.Cells["TenNguoiDung"].Value.ToString(),
                                    row.Cells["TongDiem"].Value.ToString(),
                                    row.Cells["SoHoatDong"].Value.ToString()
                                );
                            }
                        }
                    }

                    // 4. Xuất file XML

                    string xmlPath = Path.Combine(Application.StartupPath, "thongke.xml");
                    string htmlPath = Path.Combine(Application.StartupPath, "report_admin.html");

                    dt.WriteXml(xmlPath); // QUAN TRỌNG
                    string full = Path.GetFullPath(xmlPath);
                    MessageBox.Show("Đã tạo file thongke.xml!");

                    // 5. Khởi tạo web server
                    if (serverAdmin == null)
                    {
                        serverAdmin = new LocalWebServer("http://localhost:9999/", Application.StartupPath);
                        serverAdmin.Start();
                    }

                    // 6. Mở web
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = "http://localhost:9999/report_admin.html",
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
                }
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}



