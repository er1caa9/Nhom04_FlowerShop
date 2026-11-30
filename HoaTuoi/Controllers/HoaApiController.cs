using HoaTuoi.Models;
using System.Linq;
using System.Net;
using System.Web.Http;

namespace HoaTuoi.Controllers
{
    // API: /api/hoa
    [RoutePrefix("api/hoa")]
    public class HoaApiController : ApiController
    {
        HoaTuoiDBEntities1 db = new HoaTuoiDBEntities1();

        // GET api/hoa                    -> tất cả hoa
        // GET api/hoa?tuKhoa=hồng&maLoai=1 -> tìm kiếm / lọc theo loại
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(string tuKhoa = null, int? maLoai = null)
        {
            var ds = db.Hoa.AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = ds.Where(h => h.TenHoa.Contains(tuKhoa));
            if (maLoai.HasValue)
                ds = ds.Where(h => h.MaLoai == maLoai.Value);

            var kq = ds.OrderBy(h => h.MaHoa)
                       .Select(h => new HoaDto
                       {
                           MaHoa = h.MaHoa,
                           TenHoa = h.TenHoa,
                           MoTa = h.MoTa,
                           DonGia = h.DonGia,
                           HinhAnh = h.HinhAnh,
                           MaLoai = h.MaLoai,
                           TenLoai = h.LoaiHoa.TenLoai
                       }).ToList();
            return Ok(kq);
        }

        // GET api/hoa/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var dto = db.Hoa.Where(h => h.MaHoa == id)
                            .Select(h => new HoaDto
                            {
                                MaHoa = h.MaHoa,
                                TenHoa = h.TenHoa,
                                MoTa = h.MoTa,
                                DonGia = h.DonGia,
                                HinhAnh = h.HinhAnh,
                                MaLoai = h.MaLoai,
                                TenLoai = h.LoaiHoa.TenLoai
                            }).FirstOrDefault();

            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // POST api/hoa   (body JSON)  -> thêm hoa mới
        [HttpPost]
        [Route("")]
        public IHttpActionResult Post(HoaDto dto)
        {
            if (dto == null) return BadRequest("Dữ liệu gửi lên không hợp lệ");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!db.LoaiHoa.Any(l => l.MaLoai == dto.MaLoai))
                return BadRequest("Mã loại không tồn tại");

            var hoa = new Hoa
            {
                TenHoa = dto.TenHoa,
                MoTa = dto.MoTa,
                DonGia = dto.DonGia,
                HinhAnh = dto.HinhAnh,
                MaLoai = dto.MaLoai
            };
            db.Hoa.Add(hoa);
            db.SaveChanges();

            dto.MaHoa = hoa.MaHoa;
            return Created("api/hoa/" + hoa.MaHoa, dto);   // 201 Created
        }

        // PUT api/hoa/5  (body JSON)  -> sửa hoa
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, HoaDto dto)
        {
            if (dto == null) return BadRequest("Dữ liệu gửi lên không hợp lệ");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var hoa = db.Hoa.Find(id);
            if (hoa == null) return NotFound();
            if (!db.LoaiHoa.Any(l => l.MaLoai == dto.MaLoai))
                return BadRequest("Mã loại không tồn tại");

            hoa.TenHoa = dto.TenHoa;
            hoa.MoTa = dto.MoTa;
            hoa.DonGia = dto.DonGia;
            hoa.HinhAnh = dto.HinhAnh;
            hoa.MaLoai = dto.MaLoai;
            db.SaveChanges();

            dto.MaHoa = id;
            return Ok(dto);
        }

        // DELETE api/hoa/5  -> xóa hoa
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var hoa = db.Hoa.Find(id);
            if (hoa == null) return NotFound();

            // Hoa đã có trong đơn hàng thì không xóa được (tránh lỗi khóa ngoại)
            if (db.ChiTietDonHang.Any(c => c.MaHoa == id))
                return Content(HttpStatusCode.Conflict, "Hoa đã có trong đơn hàng, không thể xóa");

            db.Hoa.Remove(hoa);
            db.SaveChanges();
            return StatusCode(HttpStatusCode.NoContent);   // 204
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
