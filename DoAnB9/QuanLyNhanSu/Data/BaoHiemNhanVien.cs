using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanSu.Data
{
    public class BaoHiemNhanVien
    {
        public int Id { get; set; }

        public int NhanVienId { get; set; }
        public NhanVien NhanVien { get; set; }

        public int BaoHiemId { get; set; }
        public BaoHiem BaoHiem { get; set; }

      

        public DateTime NgayApDung { get; set; }
        public DateTime NgayHetHan { get; set; }

        [NotMapped]
        public class DanhSachBaoHiemNhanVien
        {
            public int Id { get; set; }

            public int MaNhanVien { get; set; }
            public string HoTen { get; set; }

            public int MaBaoHiem { get; set; }
            public string TenBaoHiem { get; set; }
            public BaoHiem BaoHiem { get; set; }

            public decimal TyLeTrich { get; set; }

            public DateTime NgayApDung { get; set; }
            public DateTime NgayHetHan { get; set; }
        }
    }
}
