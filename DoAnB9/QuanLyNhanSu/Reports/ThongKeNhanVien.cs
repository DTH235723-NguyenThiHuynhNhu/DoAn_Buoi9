using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting;
using Microsoft.Reporting.WinForms;
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Reports
{
    public partial class ThongKeNhanVien : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        QLNSDataSet.ThongKeNhanVienDataTable thongKeNhanVienDataTable = new QLNSDataSet.ThongKeNhanVienDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public ThongKeNhanVien()
        {
            InitializeComponent();
           
        }

        private void ThongKeNhanVien_Load(object sender, EventArgs e)
        {
            var danhSachNhanVien = context.NhanViens.Select(r => new NhanVien
            {
                Id = r.Id,
                HoTen = r.HoTen,
                NgaySinh = r.NgaySinh,
                GioiTinh = r.GioiTinh,
                CMND = r.CMND,
                NgayVaoLam = r.NgayVaoLam,
                DiaChi = r.DiaChi,
                SoDienThoai = r.SoDienThoai,
                HinhAnh = r.HinhAnh,
                PhongBanId = r.PhongBan.Id,
                ChucVuId=r.ChucVu.Id
            }).ToList();
            thongKeNhanVienDataTable.Clear();
            foreach (var row in danhSachNhanVien)
            {
                thongKeNhanVienDataTable.AddThongKeNhanVienRow(row.Id,
                row.HoTen,
                row.NgaySinh,
                row.GioiTinh,
                row.CMND,
                row.NgayVaoLam,
                row.DiaChi,
                row.SoDienThoai,
                row.HinhAnh,
                row.PhongBanId,
                row.ChucVuId);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "QLNSDataSet";
            reportDataSource.Value = thongKeNhanVienDataTable;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeNhanVien.rdlc");
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }
    }
        
  
}
    