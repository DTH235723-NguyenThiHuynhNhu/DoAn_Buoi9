using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class TaiKhoan
{
    [Key]
    public int MaTaiKhoan { get; set; }

    [Required]
    [StringLength(100)]
    public string HoTen { get; set; }

    [Required]
    [StringLength(50)]
    public string TenDangNhap { get; set; }

    [Required]
    [StringLength(100)]
    public string MatKhau { get; set; }

    [StringLength(50)]
    public string QuyenHan { get; set; }  // Ví dụ: "Admin", "User"

    [StringLength(200)]
    public string? GhiChu { get; set; }  // Optional field


    [NotMapped]
    public class DanhSachTaiKhoan
    {
        public int MaTaiKhoan { get; set; }
        public string HoTen { get; set; }
        public string MatKhau { get; set; }
        public string TenDangNhap { get; set; }
        public string GhiChu { get; set; }
    }
}
