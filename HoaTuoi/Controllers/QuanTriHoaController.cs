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
    public class QuanTriHoaController : Controller
    {
        private HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // GET: QuanTriHoa
        public ActionResult Index()
        {
            var dsHoa = db.Hoa
                          .OrderByDescending(h => h.MaHoa)
                          .ToList();

            return View(dsHoa);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }

        // GET: QuanTriHoa/Create
        public ActionResult Create()
        {
            ViewBag.MaLoai = new SelectList(db.LoaiHoa, "MaLoai", "TenLoai");
            return View();
        }

        // POST: QuanTriHoa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Hoa hoa)
        {
            if (ModelState.IsValid)
            {
                db.Hoa.Add(hoa);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MaLoai = new SelectList(
                db.LoaiHoa, "MaLoai", "TenLoai", hoa.MaLoai);

            return View(hoa);
        }


        // GET: QuanTriHoa/Edit/5
        public ActionResult Edit(int id)
        {
            Hoa hoa = db.Hoa.Find(id);

            if (hoa == null)
            {
                return HttpNotFound();
            }

            ViewBag.MaLoai = new SelectList(
                db.LoaiHoa, "MaLoai", "TenLoai", hoa.MaLoai);

            return View(hoa);
        }

        // POST: QuanTriHoa/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Hoa hoa)
        {
            if (ModelState.IsValid)
            {
                db.Entry(hoa).State =
                    System.Data.Entity.EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MaLoai = new SelectList(
                db.LoaiHoa, "MaLoai", "TenLoai", hoa.MaLoai);

            return View(hoa);
        }

        // GET: QuanTriHoa/Details/5
        public ActionResult Details(int id)
        {
            Hoa hoa = db.Hoa.Find(id);

            if (hoa == null)
            {
                return HttpNotFound();
            }

            return View(hoa);
        }

        // GET: QuanTriHoa/Delete/5
        public ActionResult Delete(int id)
        {
            Hoa hoa = db.Hoa.Find(id);

            if (hoa == null)
            {
                return HttpNotFound();
            }

            return View(hoa);
        }

        // POST: QuanTriHoa/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Hoa hoa = db.Hoa.Find(id);

            if (hoa == null)
            {
                return HttpNotFound();
            }

            // Hoa đã nằm trong đơn hàng thì không xóa được (tránh lỗi khóa ngoại)
            if (db.ChiTietDonHang.Any(c => c.MaHoa == id))
            {
                TempData["Loi"] = "Không thể xóa \"" + hoa.TenHoa + "\" vì hoa này đã có trong đơn hàng.";
                return RedirectToAction("Index");
            }

            db.Hoa.Remove(hoa);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
