using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class ChucVu
    {
        public int Id { get; set; }
        public string TenChucVu { get; set; }
        public string MoTa { get; set; }

        // Liên kết với nhân viên
        public ICollection<NhanVien> NhanViens { get; set; }

        [NotMapped]
        public class DanhSachChucVu
        {
            public int Id { get; set; }
            public string TenChucVu { get; set; }
            public string MoTa { get; set; }
        }
    }

}
