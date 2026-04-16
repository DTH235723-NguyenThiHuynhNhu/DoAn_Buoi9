using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu.Data
{
    public class NhanVien
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string CMND { get; set; }
        public DateTime NgayVaoLam { get; set; }

        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }

        public string? HinhAnh { get; set; }

        // Liên kết với các bảng khác
        public int PhongBanId { get; set; }
        public PhongBan PhongBan { get; set; }
        public int ChucVuId { get; set; }
        public ChucVu ChucVu { get; set; }

        [NotMapped]
        public class DanhSachNhanVien
        {
            public int ID { get; set; }
            public string HoTen { get; set; }
            public DateTime NgaySinh { get; set; } // Thêm
            public string GioiTinh { get; set; }
            public DateTime NgayVaoLam { get; set; } // Thêm
            public string CMND { get; set; }
            public string DiaChi { get; set; }
            public string SoDienThoai { get; set; }
            public string? HinhAnh { get; set; }

            public string PhongBan { get; set; }   // Tên phòng ban
            public int PhongBanId { get; set; }    // ✔ ID phòng ban (THÊM VÀO)

            public string ChucVu { get; set; }     // Tên chức vụ
            public int ChucVuId { get; set; }      // ✔ ID chức vụ (THÊM VÀO)

          
            public ICollection<NhanVien> NhanViens { get; set; }

        }
    }
}