using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTTH_05.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [Column("Username")]
        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [Column("Password")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [Display(Name = "Mật khẩu")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Column("HoTen")]
        [Display(Name = "Họ tên")]
        public string? HoTen { get; set; }

        [Column("Role")]
        [Display(Name = "Vai trò")]
        // Mặc định là 'Student' để tránh lỗi dữ liệu null
        public string Role { get; set; } = "Student";

        [NotMapped] // Thuộc tính này không lưu vào DB, chỉ dùng để check lúc Login
        public string UserType { get; set; } = string.Empty;
    }
}
