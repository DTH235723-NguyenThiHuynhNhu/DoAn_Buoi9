using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanSu.Data;
using static QuanLyNhanSu.Data.ChamCong;
using static QuanLyNhanSu.Data.ChamCongNhanVien;

namespace QuanLyNhanSu.Forms
{
    public partial class frmBangChamCong : Form
    {
        private BindingSource bindingSource = new BindingSource();
        QLNSDbContext context = new QLNSDbContext();
        int id;
        BindingList<DanhSachBangChamCong> bangChamCong = new BindingList<DanhSachBangChamCong>();
        public frmBangChamCong(int bangChamCong = 0)
        {

            InitializeComponent();
            id = bangChamCong;
        }
        private void BatTatChucNang(bool trangThai)
        {
            //btnLuu.Enabled = trangThai;
            //btnHuyBo.Enabled = trangThai;
            cboMaNhanVien.Enabled = trangThai;
            //dtpGioVao.Enabled = trangThai;
            //dtpGioRa.Enabled = trangThai;
            //dtpNgayLam.Enabled = trangThai;
            //txtGhiChu.Enabled = trangThai;
            //cboTrangThai.Enabled = trangThai;

            //btnAdd.Enabled = !trangThai;
            //btnSua.Enabled = !trangThai;
            //btnXoa.Enabled = !trangThai;
        }
        private void frmBangChamCong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // Load nhân viên vào ComboBox
            cboMaNhanVien.DataSource = context.NhanViens.ToList();
            cboMaNhanVien.DisplayMember = "Id";
            cboMaNhanVien.ValueMember = "Id";

            // Lọc dữ liệu bảng chấm công theo tháng năm hiện tại
            bangChamCong = new BindingList<DanhSachBangChamCong>(
                context.ChamCongNhanViens
                    .Include(c => c.NhanVien)
                    .Where(c => c.ThangNam.Month == DateTime.Today.Month && c.ThangNam.Year == DateTime.Today.Year)
                    .Select(c => new DanhSachBangChamCong
                    {
                        Id = c.Id,
                        MaNhanVien = c.NhanVien.Id,
                        HoTen = c.NhanVien.HoTen,
                        ThangNam = c.ThangNam,
                        SoNgayCong = c.SoNgayCong,
                        SoNgayKhongPhep = c.SoNgayKhongPhep,
                        SoNgayNghiPhep = c.SoNgayNghiPhep
                    })
                    .ToList()
            );

            // Cấu hình lại DataGridView
            dataGridView.AutoGenerateColumns = false;
            dataGridView.Columns.Clear();

            // Gán trước cho bindingSource rồi mới gán cho DataGridView
            bindingSource.DataSource = bangChamCong;
            dataGridView.DataSource = bindingSource;

            // Cấu hình các cột cho DataGridView
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Mã bảng chấm công", Name = "colId" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNhanVien", HeaderText = "Mã Nhân Viên" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên" });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThangNam",
                HeaderText = "Tháng Năm",
                Name = "colThangNam",
                ValueType = typeof(DateTime),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "MM/yyyy"
                }
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoNgayCong", HeaderText = "Số Ngày Công" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoNgayNghiPhep", HeaderText = "Nghỉ Có Phép" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoNgayKhongPhep", HeaderText = "Nghỉ Không Phép" });

            // Xóa và gán binding chỉ khi có dữ liệu
            if (bindingSource.Count > 0)
            {
                txtMaChamCong.DataBindings.Clear();
                txtMaChamCong.DataBindings.Add("Text", bindingSource, "Id", false, DataSourceUpdateMode.Never);

                txtHoTen.DataBindings.Clear();
                txtHoTen.DataBindings.Add("Text", bindingSource, "HoTen", false, DataSourceUpdateMode.Never);

                txtSoNgayCong.DataBindings.Clear();
                txtSoNgayCong.DataBindings.Add("Text", bindingSource, "SoNgayCong", false, DataSourceUpdateMode.Never);

                // dtpThangNam đã bị xóa, không cần binding ở đây


                txtKhongPhep.DataBindings.Clear();
                txtKhongPhep.DataBindings.Add("Text", bindingSource, "SoNgayKhongPhep", false, DataSourceUpdateMode.Never);

                txtCoPhep.DataBindings.Clear();
                txtCoPhep.DataBindings.Add("Text", bindingSource, "SoNgayNghiPhep", false, DataSourceUpdateMode.Never);
            }
            else
            {
                // Nếu không có dữ liệu thì xóa các binding hiện có và làm trống các control
                txtMaChamCong.DataBindings.Clear(); txtMaChamCong.Text = "";
                txtHoTen.DataBindings.Clear(); txtHoTen.Text = "";
                txtSoNgayCong.DataBindings.Clear(); txtSoNgayCong.Text = "0";
                // dtpThangNam.DataBindings.Clear(); dtpThangNam.Value = DateTime.Today; // Đã xóa

                txtKhongPhep.DataBindings.Clear(); txtKhongPhep.Text = "0";
                txtCoPhep.DataBindings.Clear(); txtCoPhep.Text = "0";
            }

            // Gán sự kiện xem tháng năm
            dtpXemThangNam.ValueChanged -= dtpXemThangNam_ValueChanged;
            dtpXemThangNam.ValueChanged += dtpXemThangNam_ValueChanged;
            dtpXemThangNam.Value = DateTime.Today;
        }
        private void LoadDanhSachBangChamCong()
        {
            var danhSach = context.ChamCongs
                .Include(c => c.NhanVien)
                .Where(c => c.Ngay.Month == DateTime.Today.Month && c.Ngay.Year == DateTime.Today.Year)
                .GroupBy(c => new { c.NhanVienId, c.NhanVien.HoTen })
                .Select(g => new DanhSachBangChamCong
                {
                    MaNhanVien = g.Key.NhanVienId,
                    HoTen = g.Key.HoTen,
                    SoNgayCong = g.Count(x => x.TrangThai == "Có mặt"),
                    SoNgayNghiPhep = g.Count(x => x.TrangThai == "Nghỉ có phép"),
                    SoNgayKhongPhep = g.Count(x => x.TrangThai == "Nghỉ không phép")
                })
                .ToList();

            dataGridView.DataSource = danhSach;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var thangNam = new DateTime(dtpXemThangNam.Value.Year, dtpXemThangNam.Value.Month, 1);

            // Xóa các bản ghi cũ nếu cần cập nhật lại
            var danhSachCu = context.ChamCongNhanViens
                .Where(c => c.ThangNam.Month == thangNam.Month && c.ThangNam.Year == thangNam.Year)
                .ToList();

            context.ChamCongNhanViens.RemoveRange(danhSachCu);
            context.SaveChanges();

            // Lấy danh sách mới
            var danhSach = context.ChamCongs
                .Include(c => c.NhanVien)
                .Where(c => c.Ngay.Month == thangNam.Month && c.Ngay.Year == thangNam.Year)
                .GroupBy(c => new { c.NhanVienId, c.NhanVien.HoTen })
                .Select(g => new ChamCongNhanVien
                {
                    NhanVienId = g.Key.NhanVienId,
                    ThangNam = thangNam,
                    SoNgayCong = g.Count(x => x.TrangThai == "Có mặt"),
                    SoNgayNghiPhep = g.Count(x => x.TrangThai == "Nghỉ có phép"),
                    SoNgayKhongPhep = g.Count(x => x.TrangThai == "Nghỉ không phép")
                })
                .ToList();

            context.ChamCongNhanViens.AddRange(danhSach);
            context.SaveChanges();

            MessageBox.Show("Cập nhật thành công!");
            frmBangChamCong_Load(null, null);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraBangChamCongThang(out int maNhanVien, out DateTime thangNam, out int soNgayCong, out int soNgayKhongPhep, out int soNgayNghiPhep))
            {
                return;
            }

            // Lấy thông tin từ các textbox, combobox và datetimepicker
            var newChamCong = new ChamCongNhanVien
            {
                NhanVienId = maNhanVien,
                ThangNam = thangNam,
                SoNgayCong = soNgayCong,
                SoNgayKhongPhep = soNgayKhongPhep,
                SoNgayNghiPhep = soNgayNghiPhep,
            };

            bool daTonTai = context.ChamCongNhanViens.Any(c =>
                c.NhanVienId == maNhanVien &&
                c.ThangNam.Month == thangNam.Month &&
                c.ThangNam.Year == thangNam.Year);
            if (daTonTai)
            {
                MessageBox.Show("Đã tồn tại bảng chấm công tháng cho nhân viên này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm mới vào database
            context.ChamCongNhanViens.Add(newChamCong);
            context.SaveChanges();

            // Cập nhật lại danh sách
            LoadDanhSachBangChamCong();
            MessageBox.Show("Lưu thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current != null)
            {
                var currentRecord = (DanhSachBangChamCong)bindingSource.Current;

                // Tìm bản ghi cần xóa từ database
                var chamCong = context.ChamCongNhanViens.FirstOrDefault(c => c.Id == currentRecord.Id);

                if (chamCong != null)
                {
                    context.ChamCongNhanViens.Remove(chamCong);
                    context.SaveChanges();

                    // Cập nhật lại danh sách
                    LoadDanhSachBangChamCong();
                    MessageBox.Show("Xóa thành công!");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void XemBangChamCongTheoThang(DateTime thangNam)
        {
            bangChamCong = new BindingList<DanhSachBangChamCong>(
                context.ChamCongNhanViens
                .Include(c => c.NhanVien)
                .Where(c => c.ThangNam.Month == thangNam.Month && c.ThangNam.Year == thangNam.Year)
                .Select(c => new DanhSachBangChamCong
                {
                    Id = c.Id,
                    MaNhanVien = c.NhanVien.Id,
                    HoTen = c.NhanVien.HoTen,
                    ThangNam = c.ThangNam,
                    SoNgayCong = c.SoNgayCong,
                    SoNgayKhongPhep = c.SoNgayKhongPhep,
                    SoNgayNghiPhep = c.SoNgayNghiPhep
                })
                .ToList()
            );

            bindingSource.DataSource = bangChamCong;
        }

        private void dtpXemThangNam_ValueChanged(object sender, EventArgs e)
        {
            XemBangChamCongTheoThang(dtpXemThangNam.Value);
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            // Ghi log nếu cần
            Console.WriteLine($"Lỗi tại dòng {e.RowIndex}, cột {e.ColumnIndex}: {e.Exception.Message}");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private bool KiemTraBangChamCongThang(out int maNhanVien, out DateTime thangNam, out int soNgayCong, out int soNgayKhongPhep, out int soNgayNghiPhep)
        {
            maNhanVien = 0;
            thangNam = new DateTime(dtpXemThangNam.Value.Year, dtpXemThangNam.Value.Month, 1);
            soNgayCong = 0;
            soNgayKhongPhep = 0;
            soNgayNghiPhep = 0;

            if (cboMaNhanVien.SelectedValue == null || !int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out maNhanVien))
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaNhanVien.Focus();
                return false;
            }

            if (!int.TryParse(txtSoNgayCong.Text, out soNgayCong) ||
                !int.TryParse(txtKhongPhep.Text, out soNgayKhongPhep) ||
                !int.TryParse(txtCoPhep.Text, out soNgayNghiPhep))
            {
                MessageBox.Show("Số ngày công/nghỉ phải là số nguyên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (soNgayCong < 0 || soNgayKhongPhep < 0 || soNgayNghiPhep < 0)
            {
                MessageBox.Show("Số ngày công/nghỉ không được âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int tongNgay = soNgayCong + soNgayKhongPhep + soNgayNghiPhep;
            int soNgayTrongThang = DateTime.DaysInMonth(thangNam.Year, thangNam.Month);
            if (tongNgay > soNgayTrongThang)
            {
                MessageBox.Show("Tổng ngày công + nghỉ không được vượt số ngày trong tháng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
