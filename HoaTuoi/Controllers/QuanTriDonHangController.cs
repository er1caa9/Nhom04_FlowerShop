using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HoaTuoi.Models;
using HoaTuoi.Filters;

namespace HoaTuoi.Controllers
{
    [AdminOnly]
    public class QuanTriDonHangController : Controller
    {
        private HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // Bộ trạng thái dùng chung toàn hệ thống (khớp với DEFAULT trong CSDL và lúc khách đặt hàng)
        private static readonly string[] DsTrangThai =
            { "Chờ duyệt", "Đang giao", "Đã giao", "Đã hủy" };

        // GET: QuanTriDonHang
        public ActionResult Index()
        {
            var dsDonHang = db.DonHang
                              .OrderByDescending(d => d.MaDH)
                              .ToList();
            return View(dsDonHang);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult ChiTiet(int id)
        {
            var donHang = db.DonHang.Find(id);
            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Dropdown trạng thái, chọn sẵn trạng thái hiện tại của đơn
            ViewBag.DsTrangThai = new SelectList(DsTrangThai, donHang.TrangThai);
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatTrangThai(int id, string trangThai)
        {
            var donHang = db.DonHang.Find(id);
            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Chỉ nhận trạng thái nằm trong danh sách cho phép
            if (!string.IsNullOrWhiteSpace(trangThai) && DsTrangThai.Contains(trangThai))
            {
                donHang.TrangThai = trangThai;
                db.SaveChanges();
            }

            return RedirectToAction("ChiTiet", new { id = id });
        }

        public ActionResult DoanhThu()
        {
            var dsDonHang = db.DonHang
                .Where(d => d.TrangThai == "Đã giao")
                .ToList();

            var model = new BaoCaoDoanhThuViewModel();
            model.TongDoanhThu = dsDonHang.Sum(d => d.TongTien);

            // Sắp xếp theo ngày (DateTime) TRƯỚC khi đổi sang chuỗi dd/MM/yyyy
            model.DoanhThuTheoNgay = dsDonHang
                .GroupBy(d => d.NgayDat.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => new BaoCaoNgay
                {
                    Ngay = g.Key.ToString("dd/MM/yyyy"),
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .ToList();

            model.DoanhThuTheoThang = dsDonHang
                .GroupBy(d => new
                {
                    Nam = d.NgayDat.Year,
                    Thang = d.NgayDat.Month
                })
                .Select(g => new BaoCaoThang
                {
                    Nam = g.Key.Nam,
                    Thang = g.Key.Thang,
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .ToList();

            return View(model);
        }
    }
}
