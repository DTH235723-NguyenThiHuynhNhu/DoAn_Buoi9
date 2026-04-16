using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanSu.Data;
using static QuanLyNhanSu.Data.BangLuong;
using static QuanLyNhanSu.Data.Luong;
using static QuanLyNhanSu.Data.PhuCapNhanVien;

namespace QuanLyNhanSu.Forms
{
    public partial class frmBangLuong : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        private readonly HelpProvider troGiup = new HelpProvider();
        bool xuLyThem = false;
        int maLuong;
        BindingList<DanhSachBangLuong> danhSachBangLuongs = new BindingList<DanhSachBangLuong>();

        public frmBangLuong()
        {
            InitializeComponent();
            CauHinhTroGiup();
        }

        private void CauHinhTroGiup()
        {
            troGiup.SetShowHelp(cboMaNhanVien, true);
            troGiup.SetHelpString(cboMaNhanVien, "Chọn mã nhân viên cần tính bảng lương.");
            troGiup.SetShowHelp(dtpThoiGian, true);
            troGiup.SetHelpString(dtpThoiGian, "Chọn tháng tính lương, không được lớn hơn ngày hiện tại.");
            troGiup.SetShowHelp(txtSoNgayCong, true);
            troGiup.SetHelpString(txtSoNgayCong, "Số ngày công lấy từ bảng chấm công tháng.");
            troGiup.SetShowHelp(txtTienBaoHiem, true);
            troGiup.SetHelpString(txtTienBaoHiem, "Tiền bảo hiểm được tính theo tỷ lệ bảo hiểm hiện hành.");
            troGiup.SetShowHelp(txtTongLuong, true);
            troGiup.SetHelpString(txtTongLuong, "Tổng lương = Lương chính + Phụ cấp - Bảo hiểm.");
            troGiup.SetShowHelp(btnLuu, true);
            troGiup.SetHelpString(btnLuu, "Lưu bảng lương tháng sau khi đối chiếu dữ liệu.");
        }

        private void BatTatChucNang(bool trangThai)
        {
            btnThem.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            cboMaNhanVien.Enabled = trangThai;
            txtLuongCoBan.Enabled = trangThai;
            txtHeSoLuong.Enabled = trangThai;
            txtTongPhuCap.Enabled = trangThai;
            txtTienBaoHiem.Enabled = trangThai;
            txtSoNgayCong.Enabled = trangThai;
            dtpThoiGian.Enabled = trangThai;
            txtTongLuong.Enabled = trangThai;
            txtHoten.Enabled = false; // luôn readonly
            txtMaLuong.Enabled = trangThai;
        }

        private (decimal tongPhuCap, decimal tienBaoHiem, decimal tongLuong) TinhToanLuong(int nhanVienId, DateTime thoiGian)
        {
            var tongPhuCap = context.PhuCapNhanVien
                .Where(pc => pc.NhanVienId == nhanVienId &&
                             pc.NgayApDung.Month == thoiGian.Month &&
                             pc.NgayApDung.Year == thoiGian.Year)
                .Select(pc => (decimal?)pc.PhuCap.MucPhuCap)
                .Sum() ?? 0;

            decimal luongCoBan = 0;
            float heSoLuong = 1f;
            decimal tienBaoHiem = 0;

            var baoHiemNhanVien = context.BaoHiemNhanViens
                .Include(bh => bh.BaoHiem)
                .FirstOrDefault(bh => bh.NhanVienId == nhanVienId && bh.NgayApDung <= thoiGian && bh.NgayHetHan >= thoiGian);

            // Lấy lương cơ bản và hệ số lương
            luongCoBan = context.Luongs
                .Where(l => l.MaNhanVien == nhanVienId && l.ThangNam <= thoiGian)
                .OrderByDescending(l => l.ThangNam)
                .Select(l => (decimal?)l.LuongCoBan)
                .FirstOrDefault() ?? 0;

            heSoLuong = context.Luongs
                .Where(l => l.MaNhanVien == nhanVienId && l.ThangNam <= thoiGian)
                .OrderByDescending(l => l.ThangNam)
                .Select(l => (float?)l.HeSoLuong)
                .FirstOrDefault() ?? 1f;

            // Tính tiền bảo hiểm nếu có
            if (baoHiemNhanVien != null)
            {
                tienBaoHiem = luongCoBan * (decimal)heSoLuong * (baoHiemNhanVien.BaoHiem.TyLeTrich / 100m);
            }

            // Tính lương chính thức
            decimal luongChinhThuc = luongCoBan * (decimal)heSoLuong;

            // Tính tổng lương
            decimal tongLuong = luongChinhThuc + tongPhuCap - tienBaoHiem;

            Console.WriteLine($"Luong CB: {luongCoBan}, He so: {heSoLuong}, Luong chinh: {luongChinhThuc}, Tong Phu Cap: {tongPhuCap}, Tien Bao Hiem: {tienBaoHiem}, Tong Luong: {tongLuong}");

            return (tongPhuCap, tienBaoHiem, tongLuong);
        }

        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSachBangLuong = context.BangLuongs
                .Where(c => c.ThoiGian.Month == DateTime.Today.Month && c.ThoiGian.Year == DateTime.Today.Year)
                .Select(bl => new
                {
                    bl.Id,
                    bl.NhanVienId,
                    HoTen = bl.NhanVien.HoTen,
                    bl.ThoiGian,
                    bl.LuongCoBan,
                    bl.HeSoLuong,
                    bl.TongPhuCap,
                    TienBaoHiem = bl.TienBaoHiem,
                    bl.SoNgayCong,
                    bl.TongLuong
                }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = danhSachBangLuong;
            dataGridView.DataSource = bindingSource;

            // Gỡ bỏ tất cả DataBindings để tránh crash
            txtMaLuong.DataBindings.Clear();
            txtLuongCoBan.DataBindings.Clear();
            txtHeSoLuong.DataBindings.Clear();
            txtTongPhuCap.DataBindings.Clear();
            txtTienBaoHiem.DataBindings.Clear();
            txtSoNgayCong.DataBindings.Clear();
            txtTongLuong.DataBindings.Clear();
            dtpThoiGian.DataBindings.Clear();

            // Nạp danh sách nhân viên, hiển thị Họ Tên
            var danhSachNV = context.NhanViens.ToList();
            cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
            cboMaNhanVien.DataSource = danhSachNV;
            cboMaNhanVien.DisplayMember = "HoTen";
            cboMaNhanVien.ValueMember = "Id";
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

            // Cấu hình DateTimePicker lọc tháng/năm
            dtpChonThangNam.Format = DateTimePickerFormat.Custom;
            dtpChonThangNam.CustomFormat = "MM/yyyy";
            dtpChonThangNam.ShowUpDown = true;

            // Đăng ký sự kiện SelectionChanged cho DataGridView
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;

            if (cboMaNhanVien.Items.Count > 0)
                cboMaNhanVien.SelectedIndex = 0;
            else
                txtHoten.Text = string.Empty;
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null || xuLyThem) return;
            var row = dataGridView.CurrentRow;

            txtMaLuong.Text = row.Cells["Id"]?.Value?.ToString() ?? "";

            if (int.TryParse(row.Cells["NhanVienId"]?.Value?.ToString(), out int maNV))
            {
                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = maNV;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoten.Text = nv?.HoTen ?? string.Empty;
            }

            if (row.Cells["ThoiGian"]?.Value is DateTime tg)
                dtpThoiGian.Value = tg;

            txtLuongCoBan.Text = row.Cells["LuongCoBan"]?.Value?.ToString() ?? "";
            txtHeSoLuong.Text = row.Cells["HeSoLuong"]?.Value?.ToString() ?? "";
            txtTongPhuCap.Text = row.Cells["TongPhuCap"]?.Value?.ToString() ?? "";
            txtTienBaoHiem.Text = row.Cells["TienBaoHiem"]?.Value?.ToString() ?? "";
            txtSoNgayCong.Text = row.Cells["SoNgayCong"]?.Value?.ToString() ?? "";
            txtTongLuong.Text = row.Cells["TongLuong"]?.Value?.ToString() ?? "";

            if (int.TryParse(txtMaLuong.Text, out int ml)) maLuong = ml;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            DateTime thoiGianChon = dtpChonThangNam.Value;
            int thang = thoiGianChon.Month;
            int nam = thoiGianChon.Year;

            var danhSachBangLuong = context.BangLuongs
                .Where(bl => bl.ThoiGian.Month == thang && bl.ThoiGian.Year == nam)
                .Select(bl => new
                {
                    bl.Id,
                    bl.NhanVienId,
                    HoTen = bl.NhanVien.HoTen,
                    bl.ThoiGian,
                    bl.LuongCoBan,
                    bl.HeSoLuong,
                    bl.TongPhuCap,
                    TienBaoHiem = bl.TienBaoHiem,
                    bl.SoNgayCong,
                    bl.TongLuong
                }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = danhSachBangLuong;
            dataGridView.DataSource = bindingSource;

            // Đăng ký lại sự kiện SelectionChanged sau khi lọc
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;

            // Xóa dữ liệu trong textbox nếu không có kết quả
            if (danhSachBangLuong.Count == 0)
            {
                txtMaLuong.Text = "";
                txtLuongCoBan.Text = "";
                txtHeSoLuong.Text = "";
                txtTongPhuCap.Text = "";
                txtTienBaoHiem.Text = "";
                txtSoNgayCong.Text = "";
                txtTongLuong.Text = "";
                txtHoten.Text = "";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtMaLuong.Text = "";
            if (cboMaNhanVien.Items.Count > 0) cboMaNhanVien.SelectedIndex = 0;
            txtLuongCoBan.Text = "";
            txtHeSoLuong.Text = "";
            txtTongPhuCap.Text = "";
            txtTienBaoHiem.Text = "";
            txtSoNgayCong.Text = "";
            txtTongLuong.Text = "";
            dtpThoiGian.Value = DateTime.Now;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLuong.Text))
            {
                MessageBox.Show("Vui lòng chọn một bảng lương để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtMaLuong.Text);
            var bangLuong = context.BangLuongs.FirstOrDefault(x => x.Id == id);
            if (bangLuong != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa bảng lương này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    context.BangLuongs.Remove(bangLuong);
                    context.SaveChanges();
                    MessageBox.Show("Xóa thành công");
                    frmBangLuong_Load(sender, e);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);

            var row = dataGridView.CurrentRow;
            txtMaLuong.Text = row.Cells["Id"]?.Value?.ToString() ?? "";
            txtMaLuong.Enabled = false;

            if (int.TryParse(row.Cells["NhanVienId"]?.Value?.ToString(), out int maNV))
            {
                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = maNV;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoten.Text = nv?.HoTen ?? string.Empty;
            }

            if (row.Cells["ThoiGian"]?.Value is DateTime tg)
                dtpThoiGian.Value = tg;

            txtLuongCoBan.Text = row.Cells["LuongCoBan"]?.Value?.ToString() ?? "";
            txtHeSoLuong.Text = row.Cells["HeSoLuong"]?.Value?.ToString() ?? "";
            txtTongPhuCap.Text = row.Cells["TongPhuCap"]?.Value?.ToString() ?? "";
            txtTienBaoHiem.Text = row.Cells["TienBaoHiem"]?.Value?.ToString() ?? "";
            txtSoNgayCong.Text = row.Cells["SoNgayCong"]?.Value?.ToString() ?? "";
            txtTongLuong.Text = row.Cells["TongLuong"]?.Value?.ToString() ?? "";

            if (int.TryParse(txtMaLuong.Text, out int ml)) maLuong = ml;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(cboMaNhanVien.SelectedValue?.ToString(), out int maNV) || maNV <= 0)
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên hợp lệ!");
                return;
            }
            if (dtpThoiGian.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Thời gian bảng lương không được lớn hơn ngày hiện tại!");
                return;
            }
            DateTime thoiGianTinhLuong = ValidationHelper.FirstDayOfMonth(dtpThoiGian.Value);

            // Lấy thông tin lương cơ bản, hệ số lương từ bảng Luong
            var luongNhanVien = context.Luongs
                .Where(l => l.MaNhanVien == maNV && l.ThangNam <= thoiGianTinhLuong)
                .OrderByDescending(l => l.ThangNam)
                .FirstOrDefault();

            if (luongNhanVien == null)
            {
                MessageBox.Show("Không tìm thấy thông tin lương của nhân viên!");
                return;
            }

            // Lấy số ngày công từ bảng ChamCong
            var bangChamCong = context.ChamCongNhanViens
                .FirstOrDefault(bcc => bcc.NhanVienId == maNV &&
                                       bcc.ThangNam.Month == thoiGianTinhLuong.Month &&
                                       bcc.ThangNam.Year == thoiGianTinhLuong.Year);

            if (bangChamCong == null)
            {
                MessageBox.Show("Không tìm thấy thông tin chấm công của nhân viên!");
                return;
            }

            decimal luongCoBan = (decimal)luongNhanVien.LuongCoBan;
            float heSoLuong = luongNhanVien.HeSoLuong;
            int soNgayCong = bangChamCong.SoNgayCong;

            if (luongCoBan <= 0 || heSoLuong <= 0 || soNgayCong < 0)
            {
                MessageBox.Show("Dữ liệu lương/chấm công không hợp lệ để tính bảng lương.");
                return;
            }

            var (tongPhuCap, tienBaoHiem, tongLuong) = TinhToanLuong(maNV, thoiGianTinhLuong);
            if (tongLuong < 0)
            {
                MessageBox.Show("Tổng lương âm, vui lòng kiểm tra lại dữ liệu lương và bảo hiểm.");
                return;
            }

            if (xuLyThem)
            {
                bool daTonTai = context.BangLuongs.Any(x =>
                    x.NhanVienId == maNV &&
                    x.ThoiGian.Month == thoiGianTinhLuong.Month &&
                    x.ThoiGian.Year == thoiGianTinhLuong.Year);
                if (daTonTai)
                {
                    MessageBox.Show("Bảng lương tháng này của nhân viên đã tồn tại.");
                    return;
                }

                var bangLuong = new BangLuong
                {
                    NhanVienId = maNV,
                    ThoiGian = thoiGianTinhLuong,
                    LuongCoBan = luongCoBan,
                    HeSoLuong = heSoLuong,
                    TongPhuCap = tongPhuCap,
                    TienBaoHiem = tienBaoHiem,
                    SoNgayCong = soNgayCong,
                    TongLuong = tongLuong
                };
                context.BangLuongs.Add(bangLuong);
            }
            else
            {
                int id = int.Parse(txtMaLuong.Text);
                var bangLuong = context.BangLuongs.FirstOrDefault(x => x.Id == id);
                if (bangLuong != null)
                {
                    bool daTonTai = context.BangLuongs.Any(x =>
                        x.Id != id &&
                        x.NhanVienId == maNV &&
                        x.ThoiGian.Month == thoiGianTinhLuong.Month &&
                        x.ThoiGian.Year == thoiGianTinhLuong.Year);
                    if (daTonTai)
                    {
                        MessageBox.Show("Bảng lương tháng này của nhân viên đã tồn tại.");
                        return;
                    }

                    bangLuong.NhanVienId = maNV;
                    bangLuong.ThoiGian = thoiGianTinhLuong;
                    bangLuong.LuongCoBan = luongCoBan;
                    bangLuong.HeSoLuong = heSoLuong;
                    bangLuong.TongPhuCap = tongPhuCap;
                    bangLuong.TienBaoHiem = tienBaoHiem;
                    bangLuong.SoNgayCong = soNgayCong;
                    bangLuong.TongLuong = tongLuong;
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu thành công");
            BatTatChucNang(false);
            frmBangLuong_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBangLuong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null && int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out int maNV))
            {
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoten.Text = nv?.HoTen ?? string.Empty;
            }
            else
            {
                txtHoten.Text = string.Empty;
            }
        }
    }
}
