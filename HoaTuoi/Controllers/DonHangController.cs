using HoaTuoi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HoaTuoi.Filters;
namespace HoaTuoi.Controllers
{
    [DangNhapRequired]
    public class DonHangController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        private int MaKHHienTai()
        {
            return (int)Session["MaKH"];
        }

        private List<GioHangItem> LayGio()
        {
            return Session["GioHang"] as List<GioHangItem>;
        }

        // ===== Đặt hàng =====
        [HttpGet]
        public ActionResult DatHang()
        {
            var gio = LayGio();
            if (gio == null || gio.Count == 0)
            {
                TempData["Loi"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang");
            }

            // Điền sẵn thông tin từ tài khoản
            var kh = db.KhachHang.Find(MaKHHienTai());
            var model = new DatHangViewModel
            {
                TenNguoiNhan = kh.TenKH,
                SDTNguoiNhan = kh.SDT,
                DiaChiGiao = kh.DiaChi
            };
            ViewBag.Title = "Đặt hàng";
            ViewBag.Gio = gio;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(DatHangViewModel model)
        {
            var gio = LayGio();
            if (gio == null || gio.Count == 0)
            {
                TempData["Loi"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang");
            }

            ViewBag.Title = "Đặt hàng";
            ViewBag.Gio = gio;
            if (!ModelState.IsValid)
                return View(model);

            // Lấy giá từ CSDL (không tin giá trong Session)
            var ids = gio.Select(x => x.MaHoa).ToList();
            var dsHoa = db.Hoa.Where(h => ids.Contains(h.MaHoa)).ToList();

            var dh = new DonHang
            {
                MaKH = MaKHHienTai(),
                NgayDat = DateTime.Now,
                TenNguoiNhan = model.TenNguoiNhan,
                SDTNguoiNhan = model.SDTNguoiNhan,
                DiaChiGiao = model.DiaChiGiao,
                LoiNhan = model.LoiNhan,
                TrangThai = "Chờ duyệt"
            };

            decimal tong = 0;
            foreach (var item in gio)
            {
                var hoa = dsHoa.FirstOrDefault(h => h.MaHoa == item.MaHoa);
                if (hoa == null) continue;   // hoa đã bị xóa khỏi shop
                dh.ChiTietDonHang.Add(new ChiTietDonHang
                {
                    MaHoa = hoa.MaHoa,
                    SoLuong = item.SoLuong,
                    DonGia = hoa.DonGia
                });
                tong += hoa.DonGia * item.SoLuong;
            }

            if (dh.ChiTietDonHang.Count == 0)
            {
                TempData["Loi"] = "Các sản phẩm trong giỏ không còn tồn tại.";
                return RedirectToAction("Index", "GioHang");
            }

            dh.TongTien = tong;
            db.DonHang.Add(dh);
            db.SaveChanges();

            Session.Remove("GioHang");
            return RedirectToAction("CamOn", new { id = dh.MaDH });
        }

        public ActionResult CamOn(int id)
        {
            int maKH = MaKHHienTai();
            var dh = db.DonHang.FirstOrDefault(d => d.MaDH == id && d.MaKH == maKH);
            if (dh == null) return HttpNotFound();
            ViewBag.Title = "Đặt hàng thành công";
            return View(dh);
        }

        // ===== Lịch sử đơn của khách =====
        public ActionResult LichSu()
        {
            ViewBag.Title = "Đơn hàng của tôi";
            int maKH = MaKHHienTai();
            var ds = db.DonHang.Where(d => d.MaKH == maKH)
                               .OrderByDescending(d => d.MaDH)
                               .ToList();
            return View(ds);
        }

        public ActionResult ChiTiet(int id)
        {
            int maKH = MaKHHienTai();
            var dh = db.DonHang.FirstOrDefault(d => d.MaDH == id && d.MaKH == maKH);  // chỉ xem đơn của mình
            if (dh == null) return HttpNotFound();
            ViewBag.Title = "Đơn hàng #" + dh.MaDH;
            return View(dh);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}