using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;




namespace HoaTuoi.Models
{
    public class BaoCaoNgay
    {
        public string Ngay { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class BaoCaoThang
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class BaoCaoDoanhThuViewModel
    {
        public decimal TongDoanhThu { get; set; }

        public List<BaoCaoNgay> DoanhThuTheoNgay { get; set; }

        public List<BaoCaoThang> DoanhThuTheoThang { get; set; }
    }
}
