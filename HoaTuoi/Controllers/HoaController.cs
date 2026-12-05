using HoaTuoi.Models;
using System.Linq;
using System.Web.Mvc;

namespace HoaTuoi.Controllers
{
    public class HoaController : Controller
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // GET: Hoa?tuKhoa=...&maLoai=...
        public ActionResult Index(string tuKhoa, int? maLoai)
        {
            ViewBag.Title = "Cửa hàng";

            var ds = db.Hoa.AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = ds.Where(h => h.TenHoa.Contains(tuKhoa));
            if (maLoai.HasValue)
                ds = ds.Where(h => h.MaLoai == maLoai.Value);

            ViewBag.DsLoai = db.LoaiHoa.ToList();
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaLoai = maLoai;
            return View(ds.OrderBy(h => h.MaHoa).ToList());
        }

        // GET: Hoa/Details/5
        public ActionResult Details(int id)
        {
            var hoa = db.Hoa.Find(id);
            if (hoa == null) return HttpNotFound();
            ViewBag.Title = hoa.TenHoa;
            return View(hoa);

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
