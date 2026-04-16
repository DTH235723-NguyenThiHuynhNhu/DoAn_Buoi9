using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class BaoHiem
    {
        public int Id { get; set; }
        public string TenBaoHiem { get; set; }
        public decimal TyLeTrich { get; set; } // Mức phụ cấp

        // Liên kết với nhân viên
        [NotMapped]
        public class DanhSachBaoHiem
        {
            public int Id { get; set; }
            public string TenBaoHiem { get; set; }
            public decimal TyLeTrich { get; set; }
        }
    }

}
