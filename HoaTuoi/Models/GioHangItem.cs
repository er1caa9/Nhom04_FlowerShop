using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace HoaTuoi.Models
{
    public class GioHangItem
    {
        public int MaHoa { get; set; }
        public string TenHoa { get; set; }
        public string HinhAnh { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get { return DonGia * SoLuong; } }
    }
}