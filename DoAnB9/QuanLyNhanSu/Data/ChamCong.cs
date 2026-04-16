using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class ChamCong
    {
       
        public int Id { get; set; }


        public int NhanVienId { get; set; }
        public NhanVien NhanVien { get; set; }


        public DateTime Ngay { get; set; }

        public string TrangThai { get; set; } // "Có mặt", "Nghỉ phép", "Làm thêm"...

        public DateTime? GioVao { get; set; }
        public DateTime? GioRa { get; set; }

     
        public string? GhiChu { get; set; }
        [NotMapped]
        public class DanhSachChamCong
        {
            public int Id { get; set; }
           

            public int MaNhanVien { get; set; }
            public DateTime Ngay { get; set; }
            public string TrangThai { get; set; }
            public DateTime? GioVao { get; set; }
            public DateTime? GioRa { get; set; }
            public string? GhiChu { get; set; }
            public string HoTen { get; set; }
        }

    }
}
