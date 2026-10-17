using HoaTuoi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    public class HomeController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        public ActionResult Index()
        {
            ViewBag.Title = "Trang chủ";
            // 8 hoa mới nhất
            var ds = db.Hoas.OrderByDescending(h => h.MaHoa).Take(8).ToList();
            return View(ds);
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
