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
    public partial class Login : Form
    {
        string connStr = @"Data Source=localhost;Initial Catalog=dbECOTRACK;Integrated Security=True";
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Thông báo");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT MaNguoiDung, HoTen, VaiTro
                    FROM NguoiDung
                    WHERE TenDangNhap = @user AND MatKhau = @pass
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", txtTenDangNhap.Text);
                cmd.Parameters.AddWithValue("@pass", txtMatKhau.Text);

                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    int maNguoiDung = rd.GetInt32(0);
                    string hoTen = rd.GetString(1);
                    string vaiTro = rd.GetString(2);

                    MessageBox.Show("Đăng nhập thành công!");

                    this.Hide();

                    if (vaiTro == "Quản trị viên")
                    {
                        Admin_QLHD ad = new Admin_QLHD();
                        ad.Show();
                    }
                    else
                    {
                        User_HD userForm = new User_HD(maNguoiDung, hoTen);
                        userForm.Show();
                    }
                }

                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi");
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {
            txtTenDangNhap.TextAlign = HorizontalAlignment.Center;
            txtTenDangNhap.Font = new Font("Segoe UI", 14);
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {
          
            txtMatKhau.TextAlign = HorizontalAlignment.Center;
            txtMatKhau.Font = new Font("Segoe UI", 14);


        }
    }
}
