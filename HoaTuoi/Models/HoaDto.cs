using System.ComponentModel.DataAnnotations;

namespace HoaTuoi.Models
{
    // Dữ liệu trao đổi qua API (không trả thẳng entity EF để tránh lỗi vòng lặp JSON)
    public class HoaDto
    {
        public int MaHoa { get; set; }

        [Required(ErrorMessage = "Tên hoa không được để trống")]
        [StringLength(150, ErrorMessage = "Tên hoa tối đa 150 ký tự")]
        public string TenHoa { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
        public string MoTa { get; set; }

        [Range(1, 1000000000, ErrorMessage = "Đơn giá phải lớn hơn 0")]
        public decimal DonGia { get; set; }

        [StringLength(200)]
        public string HinhAnh { get; set; }

        [Required(ErrorMessage = "Mã loại là bắt buộc")]
        public int MaLoai { get; set; }

        // Chỉ dùng khi trả về (GET)
        public string TenLoai { get; set; }
    }
}
