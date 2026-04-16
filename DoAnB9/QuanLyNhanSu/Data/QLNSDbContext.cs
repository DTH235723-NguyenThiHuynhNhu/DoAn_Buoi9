using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyNhanSu.Data
{
    public class QLNSDbContext : DbContext
    {
        // Constructor mặc định (quan trọng cho EF Core khi migration)
        public QLNSDbContext() { }

        // Constructor cho khi truyền options (nếu dùng DI)
        public QLNSDbContext(DbContextOptions<QLNSDbContext> options) : base(options) { }

        // Cấu hình kết nối CSDL
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.\\SQLEXPRESS;Database=QuanLyNhanSu;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=60;",
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )
                );
            }
        }


        // DbSet cho các bảng — thêm bảng nào thì liệt kê ở đây
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<PhuCap> PhuCaps { get; set; }
        public DbSet<BaoHiem> BaoHiems { get; set; }
        public DbSet<ChamCong> ChamCongs { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<BangLuong> BangLuongs { get; set; }
        public DbSet<Luong> Luongs { get; set; }
        public DbSet<PhuCapNhanVien> PhuCapNhanVien { get; set; }
        public DbSet<BaoHiemNhanVien> BaoHiemNhanViens { get; set; }
        public DbSet<ChamCongNhanVien> ChamCongNhanViens { get; set; }

        public static void Seed(QLNSDbContext context)
        {
            context.Database.EnsureCreated();
            if (!context.TaiKhoans.Any(t => t.TenDangNhap == "admin"))
            {
                var admin = new TaiKhoan
                {
                    HoTen = "Administrator",
                    TenDangNhap = "admin",
                    MatKhau = BC.HashPassword("123"),
                    QuyenHan = "Admin"
                };
                context.TaiKhoans.Add(admin);
                context.SaveChanges();
            }
        }



    }
}


