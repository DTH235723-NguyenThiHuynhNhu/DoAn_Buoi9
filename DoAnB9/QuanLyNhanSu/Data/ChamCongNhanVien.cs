using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class ChamCongNhanVien
    {

        public int Id { get; set; }


        public int NhanVienId { get; set; }
        public NhanVien NhanVien { get; set; }



        public DateTime ThangNam { get; set; }

        public int SoNgayCong { get; set; }
        public int SoNgayNghiPhep { get; set; }
        public int SoNgayKhongPhep { get; set; }

        [NotMapped]
        public class DanhSachBangChamCong
        {
            public int Id { get; set; }


            public int MaNhanVien { get; set; }
            public DateTime ThangNam { get; set; }

            public int SoNgayCong { get; set; }
            public int SoNgayNghiPhep { get; set; }
            public int SoNgayKhongPhep { get; set; }
            public string HoTen { get; set; }

        }
    }
}
