using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanSu.Data
{
    public class BangLuong
    {
        public int Id { get; set; }

        public int NhanVienId { get; set; }
        public NhanVien NhanVien { get; set; }

        public DateTime ThoiGian { get; set; }  // Month + Year

        public decimal LuongCoBan { get; set; }
        public float HeSoLuong { get; set; }

        public decimal? TongPhuCap { get; set; }
       
        public decimal TienBaoHiem { get; set; }

        public int SoNgayCong { get; set; }
        public decimal TongLuong { get; set; }

        // Method to calculate salary
        public void TinhLuongTuDong(QLNSDbContext db)
        {
            var thang = ThoiGian.Month;
            var nam = ThoiGian.Year;

            // Calculate total allowances
            TongPhuCap = CalculateTotalAllowances(db, thang, nam);

           

            // Calculate the number of working days for the employee
            SoNgayCong = GetWorkingDays(db, thang, nam);

            // Calculate the total insurance rate
            TienBaoHiem = CalculateInsurance(db);

            // Calculate total salary
            TongLuong = CalculateTotalSalary();
        }
        
        private decimal CalculateTotalAllowances(QLNSDbContext db, int thang, int nam)
        {
            return db.PhuCapNhanVien
                .Where(p => p.NhanVienId == NhanVienId
                         && p.NgayApDung.Month == thang
                         && p.NgayApDung.Year == nam)
                .Sum(p => p.PhuCap.MucPhuCap);
        }

      

       
        private int GetWorkingDays(QLNSDbContext db, int thang, int nam)
        {
            var record = db.ChamCongNhanViens
                .FirstOrDefault(c => c.NhanVienId == NhanVienId
                                  && c.ThangNam.Month == thang
                                  && c.ThangNam.Year == nam);
            return record?.SoNgayCong ?? 0;  // Default to 0 if no record found
        }

        private decimal CalculateInsurance(QLNSDbContext db)
        {
            var tongTyLeTrich = db.BaoHiemNhanViens
                .Where(b => b.NhanVienId == NhanVienId
                         && b.NgayApDung <= ThoiGian
                         && (b.NgayHetHan == null || b.NgayHetHan >= ThoiGian))
                .Include(b => b.BaoHiem)
                .Sum(b => b.BaoHiem.TyLeTrich);
            return LuongCoBan * (decimal)tongTyLeTrich;
        }

        private decimal CalculateTotalSalary()
        {
            return ((LuongCoBan * (decimal)HeSoLuong) / 26 * SoNgayCong)
                        + (TongPhuCap ?? 0m)
                        - TienBaoHiem;
        }
    }

    // Move DanhSachBangLuong outside of BangLuong class for better separation
    public class DanhSachBangLuong
    {
        public int Id { get; set; }
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime ThoiGian { get; set; }
        public string ThangNam => ThoiGian.ToString("MM/yyyy");

        public decimal LuongCoBan { get; set; }
        public float HeSoLuong { get; set; }

        public decimal? TongPhuCap { get; set; }
        
        
        public decimal TienBaoHiem { get; set; }
        public int SoNgayCong { get; set; }

        public decimal TongLuong { get; set; }
    }
}
