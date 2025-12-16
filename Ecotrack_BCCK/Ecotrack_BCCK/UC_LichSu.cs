using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecotrack_BCCK
{
    public partial class UC_LichSu : UserControl
    {
        public string Ten { get; set; }
        public DateTime Ngay { get; set; }
        public int Diem { get; set; }

        public UC_LichSu()
        {
            InitializeComponent();
        }

        private void UC_LichSu_Load(object sender, EventArgs e)
        {

        }
        public void SetData(string ten, DateTime ngay, int diem)
        {
            // GẮN PROPERTY ĐỂ XUẤT XML ĐÚNG
            Ten = ten;
            Ngay = ngay;
            Diem = diem;

            // GẮN LÊN UI
            lblTen.Text = ten;
            lblNgay.Text = ngay.ToString("dd/MM/yyyy HH:mm");
            lblDiem.Text = "+" + diem + " điểm";
        }

    }
}
