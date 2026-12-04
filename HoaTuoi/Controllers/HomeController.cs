using HoaTuoi.Models;
using System.Linq;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    public class HomeController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        public ActionResult Index()
        {
            ViewBag.Title = "Trang chủ";

            var noiBat = db.Hoa
                .OrderByDescending(h => h.ChiTietDonHang
                    .Where(ct => ct.DonHang.TrangThai == "Đã giao")
                    .Sum(ct => (int?)ct.SoLuong) ?? 0)
                .ThenByDescending(h => h.MaHoa)
                .Take(4)
                .ToList();

            ViewBag.DsLoai = db.LoaiHoa
                .OrderBy(l => l.MaLoai)
                .ToList();

            ViewBag.HoaTheoLoai = db.Hoa
                .OrderByDescending(h => h.MaHoa)
                .ToList()
                .GroupBy(h => h.MaLoai)
                .ToDictionary(g => g.Key, g => g.Take(4).ToList());

            return View(noiBat);
        }

        public ActionResult About()
        {
            ViewBag.Title = "Giới thiệu";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Title = "Liên hệ";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}