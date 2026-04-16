using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Reporting.WinForms;
using QuanLyNhanSu.Data;
using static QuanLyNhanSu.Reports.QLNSDataSet;

namespace QuanLyNhanSu.Reports
{
    public partial class ThongKe : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        BangLuongDataSet.BieuDoBangLuongDataTable bieuDoBangLuongDataTable = new BangLuongDataSet.BieuDoBangLuongDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public ThongKe()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var danhSachLuong = context.BangLuongs
        .GroupBy(r => new
        {
            r.NhanVienId,
            ThangNam = new DateTime(r.ThoiGian.Year, r.ThoiGian.Month, 1)
        })
        .Select(g => new
        {
            g.Key.NhanVienId,
            g.Key.ThangNam,
            TongLuong = g.Sum(x => x.TongLuong)
        })
        .ToList();

            bieuDoBangLuongDataTable.Clear();

            // Thêm dữ liệu vào DataTable
            foreach (var item in danhSachLuong)
            {
                bieuDoBangLuongDataTable.AddBieuDoBangLuongRow(
                    item.NhanVienId,
                    item.TongLuong,  // decimal
                    item.ThangNam  // String hoặc DateTime, tùy theo yêu cầu RDLC
                );
            }

            // Tạo và cấu hình nguồn dữ liệu cho ReportViewer
            ReportDataSource reportDataSource = new ReportDataSource
            {
                Name = "BangLuongDataSet",  // Tên DataSet trong RDLC
                Value = bieuDoBangLuongDataTable  // DataTable chứa dữ liệu
            };

            // Xóa các nguồn dữ liệu cũ và thêm nguồn dữ liệu mới
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);

            // Đặt đường dẫn báo cáo RDLC
            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptThongKe.rdlc");

            // Thiết lập chế độ hiển thị báo cáo
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            // Làm mới báo cáo
            reportViewer.RefreshReport();
        }
    }
    
}
