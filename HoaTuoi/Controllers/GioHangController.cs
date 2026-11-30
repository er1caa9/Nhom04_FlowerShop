using HoaTuoi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    public class GioHangController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // Lấy giỏ hàng từ Session (chưa có thì tạo mới)
        private List<GioHangItem> LayGio()
        {
            var gio = Session["GioHang"] as List<GioHangItem>;
            if (gio == null)
            {
                gio = new List<GioHangItem>();
                Session["GioHang"] = gio;
            }
            return gio;
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Giỏ hàng";
            return View(LayGio());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(int id, int soLuong = 1)
        {
            var hoa = db.Hoa.Find(id);
            if (hoa == null) return HttpNotFound();
            if (soLuong < 1) soLuong = 1;

            var gio = LayGio();
            var item = gio.FirstOrDefault(x => x.MaHoa == id);
            if (item == null)
            {
                gio.Add(new GioHangItem
                {
                    MaHoa = hoa.MaHoa,
                    TenHoa = hoa.TenHoa,
                    HinhAnh = hoa.HinhAnh,
                    DonGia = hoa.DonGia,
                    SoLuong = soLuong
                });
            }
            else
            {
                item.SoLuong += soLuong;   // cùng loại hoa thì cộng dồn
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(int id, int soLuong)
        {
            var gio = LayGio();
            var item = gio.FirstOrDefault(x => x.MaHoa == id);
            if (item != null)
            {
                if (soLuong < 1) gio.Remove(item);
                else item.SoLuong = soLuong;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var gio = LayGio();
            gio.RemoveAll(x => x.MaHoa == id);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}