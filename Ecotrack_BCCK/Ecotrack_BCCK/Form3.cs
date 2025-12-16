using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using static Ecotrack_BCCK.UC_ItemHoatDong;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Ecotrack_BCCK
{
    public partial class User_HD : Form
    {
        private string connStr = @"Data Source=localhost;Initial Catalog=dbECOTRACK;Integrated Security=True";

        // Web server để chạy web báo cáo
        private LocalWebServer server;
        private int userId;
        private string userName;

        public User_HD(int id, string name)
        {
            InitializeComponent();
            userId = id;
            userName = name;
        }
        public User_HD()
        {
            InitializeComponent();
        }


        private void User_HD_Load(object sender, EventArgs e)
        {
            lblTenNguoiDung.Text = userName;  
            LoadHoatDong();
            LoadLichSu();
        }

        //  LOAD DANH SÁCH HOẠT ĐỘNG
        private void LoadHoatDong()
        {
            flowHD.Controls.Clear();

            string sql = "SELECT MaHoatDong, TenHoatDong, MoTa, DanhMuc, DiemThuong FROM HoatDongSongXanh";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    UC_ItemHoatDong item = new UC_ItemHoatDong();

                    item.SetData(
                        rd.GetInt32(0),
                        rd.GetString(1),
                        rd.IsDBNull(2) ? "" : rd.GetString(2),
                        rd.IsDBNull(3) ? "" : rd.GetString(3),
                        rd.GetInt32(4)
                    );

                    item.HoanThanh += Item_HoanThanh;

                    item.Margin = new Padding(5);
                    flowHD.Controls.Add(item);
                }
            }
        }

        //  LOAD LỊCH SỬ (KHI VÀO TAB)

        private void LoadLichSu()
        {
            flowTK.Controls.Clear();

            string sql =
            @"
                SELECT hd.TenHoatDong, ls.NgayHoanThanh, ls.DiemNhanDuoc
                FROM LichSuHoatDong ls
                JOIN HoatDongSongXanh hd ON hd.MaHoatDong = ls.MaHoatDong
                WHERE ls.MaNguoiDung = 2
                ORDER BY ls.NgayHoanThanh DESC
            ";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    UC_LichSu item = new UC_LichSu();

                    item.SetData(
                        rd.GetString(0),
                        rd.GetDateTime(1),
                        rd.GetInt32(2)
                    );

                    item.Margin = new Padding(5);

                    flowTK.Controls.Add(item);
                }
            }
        }


        //  XỬ LÝ HOÀN THÀNH HOẠT ĐỘNG

        private void Item_HoanThanh(object sender, HoanThanhEventArgs e)
        {
            UC_LichSu ls = new UC_LichSu();

            ls.SetData(e.Ten, e.Ngay, e.Diem);

            ls.Margin = new Padding(5);

            flowTK.Controls.Add(ls);
        }


        //  XUẤT BÁO CÁO → LOCALHOST

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                // 1) Tạo DataTable
                DataTable dt = new DataTable();
                dt.TableName = "Table";
                dt.Columns.Add("Ten");
                dt.Columns.Add("Ngay");
                dt.Columns.Add("Diem");

                foreach (Control c in flowTK.Controls)
                {
                    if (c is UC_LichSu uc)
                    {
                        dt.Rows.Add(
                            uc.Ten,
                            uc.Ngay.ToString("yyyy-MM-dd HH:mm:ss"),
                            uc.Diem
                        );
                    }
                }


                // 2) Lưu XML
                string xmlPath = Path.Combine(Application.StartupPath, "lichsu.xml");
                dt.WriteXml(xmlPath);

                // 3) Đảm bảo report.html tồn tại
                string reportPath = Path.Combine(Application.StartupPath, "report.html");
                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("Không tìm thấy file report.html!", "Lỗi");
                    return;
                }

                // 4) KHỞI ĐỘNG LOCALHOST (1 lần duy nhất)
                if (server == null)
                {
                    server = new LocalWebServer("http://localhost:8888/", Application.StartupPath);
                    server.Start();
                }

                // 5) Mở trình duyệt qua localhost
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = "http://localhost:8888/report.html",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message);
            }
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

    }
}


