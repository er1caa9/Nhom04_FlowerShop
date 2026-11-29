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

            if (string.IsNullOrWhiteSpace(trangThai))
            {
                return RedirectToAction("ChiTiet", new { id = id });
            }

            donHang.TrangThai = trangThai;
            db.SaveChanges();

            return RedirectToAction("ChiTiet", new { id = id });
        }


        public ActionResult DoanhThu()
        {
            var dsDonHang = db.DonHang
                .Where(d => d.TrangThai == "Đã giao")
                .ToList();

            var model = new BaoCaoDoanhThuViewModel();

            model.TongDoanhThu = dsDonHang.Sum(d => d.TongTien);

            model.DoanhThuTheoNgay = dsDonHang
                .GroupBy(d => d.NgayDat.Date)
                .Select(g => new BaoCaoNgay
                {
                    Ngay = g.Key.ToString("dd/MM/yyyy"),
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderByDescending(x => x.Ngay)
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
