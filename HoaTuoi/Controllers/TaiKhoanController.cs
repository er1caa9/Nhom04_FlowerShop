using HoaTuoi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    public class TaiKhoanController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // Mã hóa mật khẩu bằng SHA256 (chữ HOA, khớp với dữ liệu mẫu trong file .sql)
        public static string BamMatKhau(string matKhau)
        {
            using (var sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                return System.BitConverter.ToString(b).Replace("-", "");
            }
        }

        // ===== Đăng ký =====
        [HttpGet]
        public ActionResult DangKy()
        {
            ViewBag.Title = "Đăng ký";
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(DangKyViewModel model)
        {
            ViewBag.Title = "Đăng ký";

            if (db.KhachHangs.Any(k => k.Email == model.Email))
                ModelState.AddModelError("Email", "Email này đã được đăng ký");

            if (!ModelState.IsValid)
                return View(model);

            var kh = new KhachHang
            {
                TenKH = model.TenKH,
                Email = model.Email,
                MatKhau = BamMatKhau(model.MatKhau),
                SDT = model.SDT,
                DiaChi = model.DiaChi,
                VaiTro = "KhachHang"
            };
            db.KhachHangs.Add(kh);
            db.SaveChanges();

            TempData["ThongBao"] = "Đăng ký thành công, mời bạn đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        // ===== Đăng nhập =====
        [HttpGet]
        public ActionResult DangNhap(string returnUrl)
        {
            ViewBag.Title = "Đăng nhập";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(DangNhapViewModel model, string returnUrl)
        {
            ViewBag.Title = "Đăng nhập";
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            string mk = BamMatKhau(model.MatKhau);
            var kh = db.KhachHangs.FirstOrDefault(k => k.Email == model.Email && k.MatKhau == mk);

            if (kh == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            Session["MaKH"] = kh.MaKH;
            Session["TenKH"] = kh.TenKH;
            Session["VaiTro"] = kh.VaiTro;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ===== Đăng xuất =====
        public ActionResult DangXuat()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}