using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanSu.Data
{
    public class LichSuDangNhap
    {
        [Key]
        public int Id { get; set; }

        public int MaTaiKhoan { get; set; }
        
        [ForeignKey("MaTaiKhoan")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        public DateTime ThoiGianDangNhap { get; set; }
        public DateTime? ThoiGianDangXuat { get; set; }
    }
}
