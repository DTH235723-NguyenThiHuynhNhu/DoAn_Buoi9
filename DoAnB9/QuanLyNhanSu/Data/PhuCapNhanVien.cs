using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class PhuCapNhanVien
    {
        public int Id { get; set; }

        public int NhanVienId { get; set; }
        public NhanVien NhanVien { get; set; }

        public int PhuCapId { get; set; }
        public PhuCap PhuCap { get; set; }

        public DateTime NgayApDung { get; set; }

        [NotMapped]
        public class DanhSachPhuCapNhanVien
        {
            public int Id { get; set; }
            public DateTime NgayApDung { get; set; }

            public int MaNV {  get; set; }
            public int MaPhuCap { get; set; }
            public string TenPhuCap { get; set; }
            public string MucPhuCap { get; set; }
           
            public string HoTen { get; set; }
        }

    }

}
