using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class PhuCap
    {
        public int Id { get; set; }
        public string TenPhuCap { get; set; }
        public decimal MucPhuCap { get; set; } // Mức phụ cấp

        // Liên kết với nhân viên
        [NotMapped]
        public class DanhSachPhuCap
        {
            public int Id { get; set; }
            public string TenPhuCap { get; set; }
            public decimal MucPhuCap { get; set; }
        }
    }

}
