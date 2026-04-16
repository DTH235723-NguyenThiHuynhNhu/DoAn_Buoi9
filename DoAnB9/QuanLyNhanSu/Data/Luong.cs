using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class Luong
    {
        [Key]
        public int MaLuong { get; set; }

        [Required]
        [ForeignKey("NhanVien")]
        public int MaNhanVien { get; set; }
     

        [Required]
        public DateTime ThangNam { get; set; }

        [Required]
        public float LuongCoBan { get; set; }

        [Required]
        public float HeSoLuong { get; set; }  // Hệ số lương
       



        // Quan hệ
        public virtual NhanVien NhanVien { get; set; }

        [NotMapped]
        public class DanhSachLuong
        {
            public int MaLuong { get; set; }
            public int MaNhanVien { get; set; }
           
            public DateTime ThangNam { get; set; }
            public float HeSoLuong { get; set; }
            public float LuongCoBan { get; set; }
        }
    }
}
