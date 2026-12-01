using System.ComponentModel.DataAnnotations;

namespace HoaTuoi.Models
{
    // Gắn quy tắc kiểm tra dữ liệu cho entity Hoa (file Hoa.cs do EF sinh ra, không sửa trực tiếp)
    [MetadataType(typeof(HoaMetadata))]
    public partial class Hoa
    {
    }

    public class HoaMetadata
    {
        [Required(ErrorMessage = "Vui lòng nhập tên hoa")]
        [StringLength(150, ErrorMessage = "Tên hoa tối đa 150 ký tự")]
        public string TenHoa { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
        public string MoTa { get; set; }

        [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Đơn giá phải lớn hơn 0")]
        public decimal DonGia { get; set; }

        [StringLength(200, ErrorMessage = "Tên file ảnh tối đa 200 ký tự")]
        public string HinhAnh { get; set; }
    }
}
