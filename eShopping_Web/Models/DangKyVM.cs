using System;
using System.ComponentModel.DataAnnotations;

namespace eShopping_Web.Models
{
    public class DangKyVM
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; }

        [Required]
        public DateTime NgaySinh { get; set; }

        [Required]
        public string CMND { get; set; }

        [Required]
        public string DiaChi { get; set; }

        [Required]
        public string DienThoai { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string TenDangNhap { get; set; }

        [Required]
        public string MatKhau { get; set; }
    }
}
