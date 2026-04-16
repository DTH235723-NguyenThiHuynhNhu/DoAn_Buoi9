using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Reports
{
    public partial class ThongKeLuong : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        LuongDataSet.BaoCaoLuongDataTable baoCaoLuongDataTable = new LuongDataSet.BaoCaoLuongDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public ThongKeLuong()
        {
            InitializeComponent();
        }

        private void ThongKeLuong_Load(object sender, EventArgs e)
        {
            dtpThangNam.Checked = false;
            NapNhanVienVaoComboBox();
            TaiBaoCao(null, null);
        }

        private void NapNhanVienVaoComboBox()
        {
            var dsNhanVien = context.NhanViens
                .Select(nv => new
                {
                    nv.Id,
                    TenHienThi = $"{nv.Id} - {nv.HoTen}"
                })
                .OrderBy(x => x.Id)
                .ToList();

            dsNhanVien.Insert(0, new { Id = 0, TenHienThi = "-- Tất cả nhân viên --" });
            cboNhanVien.DataSource = dsNhanVien;
            cboNhanVien.DisplayMember = "TenHienThi";
            cboNhanVien.ValueMember = "Id";
            cboNhanVien.SelectedIndex = 0;
        }

        private void TaiBaoCao(DateTime? thangNam, int? nhanVienId)
        {
            var query = context.BangLuongs.AsQueryable();
            if (thangNam.HasValue)
            {
                query = query.Where(r => r.ThoiGian.Month == thangNam.Value.Month && r.ThoiGian.Year == thangNam.Value.Year);
            }
            if (nhanVienId.HasValue)
            {
                query = query.Where(r => r.NhanVienId == nhanVienId.Value);
            }

            var danhSachBangLuong = query.Select(r => new DanhSachBangLuong
            {
                Id = r.Id,
                MaNV=r.NhanVienId,
                HoTen = r.NhanVien.HoTen,
                ThoiGian = r.ThoiGian,
                HeSoLuong = r.HeSoLuong,
                LuongCoBan = r.LuongCoBan,
                TongPhuCap = r.TongPhuCap,
                TienBaoHiem = r.TienBaoHiem,
                SoNgayCong = r.SoNgayCong,
                TongLuong = r.TongLuong,
                
            }).ToList();
            baoCaoLuongDataTable.Clear();
            foreach (var row in danhSachBangLuong)
            {
                baoCaoLuongDataTable.AddBaoCaoLuongRow(
                 row.Id,
                 row.MaNV,
                 row.HoTen,
                row.ThoiGian, 
                 row.HeSoLuong.ToString(),
                 row.LuongCoBan.ToString(),
                 row.TongPhuCap?.ToString() ?? "0", // nullable decimal
                 row.TienBaoHiem.ToString(),
                 row.SoNgayCong.ToString(),
                 row.TongLuong.ToString()
 );



            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "LuongDataSet";
            reportDataSource.Value = baoCaoLuongDataTable;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeLuong.rdlc");
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
            Text = TaoTieuDeBaoCao(thangNam, nhanVienId);
        }

        private string TaoTieuDeBaoCao(DateTime? thangNam, int? nhanVienId)
        {
            string tieuDe = "ThongKeLuong";
            if (thangNam.HasValue)
            {
                tieuDe += $" - Tháng {thangNam.Value:MM/yyyy}";
            }

            if (nhanVienId.HasValue)
            {
                tieuDe += $" - Mã NV: {nhanVienId.Value}";
            }

            return tieuDe;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            int? maNhanVien = null;
            if (cboNhanVien.SelectedValue != null && int.TryParse(cboNhanVien.SelectedValue.ToString(), out int id) && id > 0)
            {
                maNhanVien = id;
            }

            DateTime? thangNam = dtpThangNam.Checked
                ? new DateTime(dtpThangNam.Value.Year, dtpThangNam.Value.Month, 1)
                : null;

            TaiBaoCao(thangNam, maNhanVien);
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            cboNhanVien.SelectedIndex = 0;
            dtpThangNam.Checked = false;
            TaiBaoCao(null, null);
        }
    }
}
