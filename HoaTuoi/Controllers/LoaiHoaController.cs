using HoaTuoi.Filters;
using HoaTuoi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    [AdminOnly]
    public class LoaiHoaController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // ===== Danh sách =====
        public ActionResult Index()
        {
            ViewBag.Title = "Quản lý loại hoa";
            return View(db.LoaiHoas.OrderBy(l => l.TenLoai).ToList());
        }

        // ===== Thêm =====
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Title = "Thêm loại hoa";
            return View();
        }

        [HttpPost]
        public ActionResult Create([Bind(Include = "TenLoai")] LoaiHoa model)
        {
            ViewBag.Title = "Thêm loại hoa";

            if (string.IsNullOrWhiteSpace(model.TenLoai))
                ModelState.AddModelError("TenLoai", "Vui lòng nhập tên loại hoa");
            else if (db.LoaiHoas.Any(l => l.TenLoai == model.TenLoai.Trim()))
                ModelState.AddModelError("TenLoai", "Tên loại hoa này đã tồn tại");

            if (!ModelState.IsValid)
                return View(model);

            model.TenLoai = model.TenLoai.Trim();
            db.LoaiHoas.Add(model);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã thêm loại hoa.";
            return RedirectToAction("Index");
        }

        // ===== Sửa =====
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            ViewBag.Title = "Sửa loại hoa";
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var loai = db.LoaiHoas.Find(id);
            if (loai == null) return HttpNotFound();
            return View(loai);
        }

        [HttpPost]
        public ActionResult Edit([Bind(Include = "MaLoai,TenLoai")] LoaiHoa model)
        {
            ViewBag.Title = "Sửa loại hoa";

            if (string.IsNullOrWhiteSpace(model.TenLoai))
                ModelState.AddModelError("TenLoai", "Vui lòng nhập tên loại hoa");
            else if (db.LoaiHoas.Any(l => l.TenLoai == model.TenLoai.Trim() && l.MaLoai != model.MaLoai))
                ModelState.AddModelError("TenLoai", "Tên loại hoa này đã tồn tại");

            if (!ModelState.IsValid)
                return View(model);

            var loai = db.LoaiHoas.Find(model.MaLoai);
            if (loai == null) return HttpNotFound();

            loai.TenLoai = model.TenLoai.Trim();
            db.SaveChanges();

            TempData["ThongBao"] = "Đã cập nhật loại hoa.";
            return RedirectToAction("Index");
        }

        // ===== Xóa (có trang xác nhận) =====
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            ViewBag.Title = "Xóa loại hoa";
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var loai = db.LoaiHoas.Find(id);
            if (loai == null) return HttpNotFound();
            return View(loai);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var loai = db.LoaiHoas.Find(id);
            if (loai == null) return HttpNotFound();

            // Không cho xóa nếu loại này còn hoa (tránh lỗi khóa ngoại)
            if (db.Hoas.Any(h => h.MaLoai == id))
            {
                TempData["Loi"] = "Không thể xóa: loại này vẫn còn hoa.";
                return RedirectToAction("Index");
            }

            db.LoaiHoas.Remove(loai);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã xóa loại hoa.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
