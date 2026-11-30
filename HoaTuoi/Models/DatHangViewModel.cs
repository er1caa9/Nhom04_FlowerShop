using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HoaTuoi.Models
{
    public class DatHangViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự")]
        [Display(Name = "Người nhận")]
        public string TenNguoiNhan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 số, bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string SDTNguoiNhan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [StringLength(200, ErrorMessage = "Tối đa 200 ký tự")]
        [Display(Name = "Địa chỉ giao")]
        public string DiaChiGiao { get; set; }

        [StringLength(300, ErrorMessage = "Tối đa 300 ký tự")]
        [Display(Name = "Lời nhắn")]
        public string LoiNhan { get; set; }
    }
}