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
using static QuanLyNhanSu.Data.PhuCapNhanVien;
using ClosedXML.Excel;
using System.Security.Cryptography;
using System.Globalization;
using static QuanLyNhanSu.Data.ChamCongNhanVien;

namespace QuanLyNhanSu.Forms
{
    public partial class frmPhuCapNhanVien : Form
    {
        private BindingSource bindingSource = new BindingSource();
        QLNSDbContext context = new QLNSDbContext();
        int id;
        BindingList<DanhSachPhuCapNhanVien> phuCapNhanVien = new BindingList<DanhSachPhuCapNhanVien>();

        private static int GetComboSelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is NhanVien nv) return nv.Id;
            if (comboBox.SelectedItem is PhuCap pc) return pc.Id;
            if (comboBox.SelectedValue is int intValue) return intValue;
            if (int.TryParse(comboBox.SelectedValue?.ToString(), out int parsed)) return parsed;
            return 0;
        }

        public frmPhuCapNhanVien(int maPhuCapNhanVien = 0)
        {
            InitializeComponent();
            id = maPhuCapNhanVien;
        }

        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            cboMaNhanVien.Enabled = trangThai;
            cboMaPhuCap.Enabled = trangThai;
            dtpNgapApDung.Enabled = trangThai;
            txtMaPhuCapNhanVien.Enabled = trangThai;

            btnAdd.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPhuCapNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboMaNhanVien.DataSource = context.NhanViens.ToList();
            cboMaNhanVien.DisplayMember = "Id"; // Hiển thị Mã nhân viên 1, 2, 3...
            cboMaNhanVien.ValueMember = "Id";
            cboMaNhanVien.SelectedIndex = -1;
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

            cboMaPhuCap.DataSource = context.PhuCaps.ToList();
            cboMaPhuCap.DisplayMember = "Id"; // Hiển thị Mã phụ cấp 1, 2, 3...
            cboMaPhuCap.ValueMember = "Id";
            cboMaPhuCap.SelectedIndex = -1;

            phuCapNhanVien = new BindingList<DanhSachPhuCapNhanVien>(
                context.PhuCapNhanVien
                    .Include(p => p.NhanVien)
                    .Include(p => p.PhuCap)
                     .Where(c => c.NgayApDung.Month == DateTime.Today.Month && c.NgayApDung.Year == DateTime.Today.Year)
                    .Select(p => new DanhSachPhuCapNhanVien
                    {
                        Id = p.Id,
                        MaNV = p.NhanVien.Id,
                        HoTen = p.NhanVien.HoTen,
                        MaPhuCap = p.PhuCap.Id,
                        TenPhuCap = p.PhuCap.TenPhuCap,
                        MucPhuCap = p.PhuCap.MucPhuCap.ToString(),
                        NgayApDung = p.NgayApDung
                    })
                    .ToList()
            );

            bindingSource.DataSource = phuCapNhanVien;
            dataGridView.DataSource = bindingSource;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.Columns.Clear();

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Mã Phụ Cấp NV", Name = "colId" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNV", HeaderText = "Mã Nhân Viên", Name = "colMaNV" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", Name = "colHoTen" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaPhuCap", HeaderText = "Mã Phụ Cấp", Name = "colMaPhuCap" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenPhuCap", HeaderText = "Tên Phụ Cấp", Name = "colTenPhuCap" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MucPhuCap", HeaderText = "Mức Phụ Cấp", Name = "colMucPhuCap" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayApDung", HeaderText = "Ngày Áp Dụng", Name = "colNgayApDung" });

            // Load ban đầu
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
            XemPhuCapTheoThang(DateTime.Today);
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;

            if (bindingSource.Count > 0) DisplaySelectedData();
            else ResetControls();
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["colId"].Value != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);
                DisplaySelectedData();
            }
        }

        private void DisplaySelectedData()
        {
            if (bindingSource.Current is DanhSachPhuCapNhanVien item)
            {
                txtMaPhuCapNhanVien.Text = item.Id.ToString();
                txtHoTen.Text = item.HoTen;
                txtTenPhuCap.Text = item.TenPhuCap;
                txtMucPhuCap.Text = item.MucPhuCap;
                dtpNgapApDung.Value = item.NgayApDung;

                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = item.MaNV;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

                cboMaPhuCap.SelectedIndexChanged -= cboMaPhuCap_SelectedIndexChanged;
                cboMaPhuCap.SelectedValue = item.MaPhuCap;
                cboMaPhuCap.SelectedIndexChanged += cboMaPhuCap_SelectedIndexChanged;
            }
        }

        private void ResetControls()
        {
            txtMaPhuCapNhanVien.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtTenPhuCap.Text = string.Empty;
            txtMucPhuCap.Text = "0";
            dtpNgapApDung.Value = DateTime.Today;
            cboMaNhanVien.SelectedIndex = -1;
            cboMaPhuCap.SelectedIndex = -1;
        }

        private void cboMaPhuCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaPhuCap.SelectedItem is PhuCap pc)
            {
                txtTenPhuCap.Text = pc.TenPhuCap;
                txtMucPhuCap.Text = pc.MucPhuCap.ToString();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int idToDelete = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);

                var item = context.PhuCapNhanVien.Find(idToDelete);
                if (item != null)
                {
                    var confirm = MessageBox.Show("Bạn có chắc muốn xóa mục này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirm == DialogResult.Yes)
                    {
                        // Trước khi xóa, cập nhật bảng Bảng Lương (giảm tổng phụ cấp)
                        var phuCapToDelete = context.PhuCaps.Find(item.PhuCapId);
                        var luong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == item.NhanVienId);

                        if (luong != null && phuCapToDelete != null)
                        {
                            // Giảm tổng phụ cấp của nhân viên trong bảng Bảng Lương
                            luong.TongPhuCap = (luong.TongPhuCap ?? 0m) - phuCapToDelete.MucPhuCap;

                            // Gọi SaveChanges() để lưu thay đổi vào cơ sở dữ liệu
                            context.SaveChanges(); // Lưu ngay tại đây sau khi chỉnh sửa bảng lương
                        }

                        // Xóa bản ghi trong bảng PhuCapNhanVien
                        context.PhuCapNhanVien.Remove(item);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cập nhật lại danh sách sau khi xóa
                        phuCapNhanVien = new BindingList<DanhSachPhuCapNhanVien>(
                            context.PhuCapNhanVien
                                .Include(p => p.NhanVien)
                                .Include(p => p.PhuCap)
                                .Select(p => new DanhSachPhuCapNhanVien
                                {
                                    Id = p.Id,
                                    MaNV = p.NhanVien.Id,
                                    HoTen = p.NhanVien.HoTen,
                                    MaPhuCap = p.PhuCap.Id,
                                    TenPhuCap = p.PhuCap.TenPhuCap,
                                    MucPhuCap = p.PhuCap.MucPhuCap.ToString(),
                                    NgayApDung = p.NgayApDung
                                })
                                .ToList()
                        );

                        bindingSource.DataSource = phuCapNhanVien;
                        dataGridView.DataSource = bindingSource;
                    }
                }
            }


        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int idToEdit = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);
                var item = context.PhuCapNhanVien.Find(idToEdit);

                if (item != null)
                {
                    id = item.Id;
                    cboMaNhanVien.SelectedValue = item.NhanVienId;
                    cboMaPhuCap.SelectedValue = item.PhuCapId;
                    dtpNgapApDung.Value = item.NgayApDung;
                    txtMaPhuCapNhanVien.Text = item.Id.ToString();

                    BatTatChucNang(true);
                }
            }
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            int maNhanVien = GetComboSelectedId(cboMaNhanVien);
            if (maNhanVien <= 0)
            {
                MessageBox.Show("Vui lòng chọn Nhân viên hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maPhuCap = GetComboSelectedId(cboMaPhuCap);
            if (maPhuCap <= 0)
            {
                MessageBox.Show("Vui lòng chọn Phụ cấp hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayApDung = dtpNgapApDung.Value;

            if (id == 0) // Thêm mới
            {
                // Kiểm tra trùng: cùng nhân viên + cùng phụ cấp + cùng tháng/năm ngày áp dụng
                bool hasPhuCapThisMonth = context.PhuCapNhanVien
                    .Any(p => p.NhanVienId == maNhanVien
                           && p.PhuCapId == maPhuCap
                           && p.NgayApDung.Month == ngayApDung.Month
                           && p.NgayApDung.Year == ngayApDung.Year);

                if (hasPhuCapThisMonth)
                {
                    MessageBox.Show("Phụ cấp này đã được gán cho nhân viên này trong tháng này rồi!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newItem2 = new PhuCapNhanVien
                {
                    NhanVienId = maNhanVien,
                    PhuCapId = maPhuCap,
                    NgayApDung = ngayApDung
                };
                context.PhuCapNhanVien.Add(newItem2);

                // Cập nhật bảng Lương
                var luong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);
                var phuCap = context.PhuCaps.Find(maPhuCap);
                if (luong != null && phuCap != null)
                {
                    luong.TongPhuCap = (luong.TongPhuCap ?? 0m) + phuCap.MucPhuCap;
                }

                context.SaveChanges();
                MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // Cập nhật
            {
                var existingItem = context.PhuCapNhanVien.Find(id);
                if (existingItem != null)
                {
                    bool duplicatedInMonth = context.PhuCapNhanVien.Any(p =>
                        p.Id != existingItem.Id &&
                        p.NhanVienId == maNhanVien &&
                        p.PhuCapId == maPhuCap &&
                        p.NgayApDung.Month == ngayApDung.Month &&
                        p.NgayApDung.Year == ngayApDung.Year);

                    if (duplicatedInMonth)
                    {
                        MessageBox.Show("Phụ cấp này đã được gán cho nhân viên này trong tháng này rồi!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var oldPhuCap = context.PhuCaps.Find(existingItem.PhuCapId);
                    var oldLuong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == existingItem.NhanVienId);
                    if (oldLuong != null && oldPhuCap != null)
                        oldLuong.TongPhuCap = (oldLuong.TongPhuCap ?? 0m) - oldPhuCap.MucPhuCap;

                    existingItem.NhanVienId = maNhanVien;
                    existingItem.PhuCapId = maPhuCap;
                    existingItem.NgayApDung = ngayApDung;
                    context.Entry(existingItem).State = EntityState.Modified;

                    var newPhuCap = context.PhuCaps.Find(maPhuCap);
                    var newLuong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);
                    if (newLuong != null && newPhuCap != null)
                        newLuong.TongPhuCap = (newLuong.TongPhuCap ?? 0m) + newPhuCap.MucPhuCap;
                }

                context.SaveChanges();
                MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Reload lại dữ liệu - tạo context mới TRƯỚC khi gọi XemPhuCapTheoThang
            context = new QLNSDbContext();
            XemPhuCapTheoThang(dtpThangNam.Value);
            BatTatChucNang(false);
            id = 0;
        }


        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhuCapNhanVien_Load(sender, e);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "PhuCapNhanVien.xlsx"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Phụ Cấp Nhân Viên");

                            // Thêm tiêu đề
                            worksheet.Cell(1, 1).Value = "Mã Phụ Cấp NV";
                            worksheet.Cell(1, 2).Value = "Mã Nhân Viên";
                            worksheet.Cell(1, 3).Value = "Họ Tên";
                            worksheet.Cell(1, 4).Value = "Mã Phụ Cấp";
                            worksheet.Cell(1, 5).Value = "Tên Phụ Cấp";
                            worksheet.Cell(1, 6).Value = "Mức Phụ Cấp";
                            worksheet.Cell(1, 7).Value = "Ngày Áp Dụng";

                            int row = 2;
                            foreach (DanhSachPhuCapNhanVien item in phuCapNhanVien)
                            {
                                worksheet.Cell(row, 1).Value = item.Id;
                                worksheet.Cell(row, 2).Value = item.MaNV;
                                worksheet.Cell(row, 3).Value = item.HoTen;
                                worksheet.Cell(row, 4).Value = item.MaPhuCap;
                                worksheet.Cell(row, 5).Value = item.TenPhuCap;
                                worksheet.Cell(row, 6).Value = item.MucPhuCap;
                                worksheet.Cell(row, 7).Value = item.NgayApDung.ToString("dd/MM/yyyy");
                                row++;
                            }

                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);

            cboMaNhanVien.SelectedIndex = -1;
            cboMaPhuCap.SelectedIndex = -1;
            txtHoTen.Text = string.Empty;
            txtTenPhuCap.Text = string.Empty;
            txtMucPhuCap.Text = string.Empty;
            dtpNgapApDung.Value = DateTime.Now;
            txtMaPhuCapNhanVien.Text = string.Empty;

            id = 0;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập tên phụ cấp cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ketQua = context.PhuCapNhanVien
                .Include(p => p.NhanVien)
                .Include(p => p.PhuCap)
                .Where(p => p.PhuCap.TenPhuCap.ToLower().Contains(tuKhoa))
                .Select(p => new DanhSachPhuCapNhanVien
                {
                    Id = p.Id,
                    MaNV = p.NhanVien.Id,
                    HoTen = p.NhanVien.HoTen,
                    MaPhuCap = p.PhuCap.Id,
                    TenPhuCap = p.PhuCap.TenPhuCap,
                    MucPhuCap = p.PhuCap.MucPhuCap.ToString(),
                    NgayApDung = p.NgayApDung
                }).ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phụ cấp phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            phuCapNhanVien = new BindingList<DanhSachPhuCapNhanVien>(ketQua);
            bindingSource.DataSource = phuCapNhanVien;
            dataGridView.DataSource = bindingSource;
        }

        private void btmImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        var worksheet = workbook.Worksheet(1); // lấy sheet đầu tiên
                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // bỏ dòng tiêu đề

                        var existingPhuCapNhanViens = context.PhuCapNhanVien.ToList(); // Tải trước danh sách
                        var existingBangLuongs = context.BangLuongs.ToList(); // Tải trước bảng lương

                        List<PhuCapNhanVien> phuCapNhanViensToAdd = new List<PhuCapNhanVien>();

                        foreach (var row in rows)
                        {
                            try
                            {
                                int maNhanVien = row.Cell(2).GetValue<int>();
                                int maPhuCap = row.Cell(4).GetValue<int>();
                                DateTime ngayApDung = row.Cell(7).GetValue<DateTime>();

                                if (existingPhuCapNhanViens.Any(x =>
                                        x.NhanVienId == maNhanVien &&
                                        x.PhuCapId == maPhuCap &&
                                        x.NgayApDung.Month == ngayApDung.Month &&
                                        x.NgayApDung.Year == ngayApDung.Year))
                                    continue;

                                var newItem = new PhuCapNhanVien
                                {
                                    NhanVienId = maNhanVien,
                                    PhuCapId = maPhuCap,
                                    NgayApDung = ngayApDung
                                };

                                phuCapNhanViensToAdd.Add(newItem);

                                // Cập nhật bảng lương
                                var phuCap = context.PhuCaps.Find(maPhuCap);
                                var luong = existingBangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);

                                if (luong != null && phuCap != null)
                                {
                                    luong.TongPhuCap = (luong.TongPhuCap ?? 0m) + phuCap.MucPhuCap;
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Lỗi tại dòng: {row.RowNumber()} - {ex.Message}", "Lỗi Import Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        // Thêm vào DB
                        if (phuCapNhanViensToAdd.Any())
                            context.PhuCapNhanVien.AddRange(phuCapNhanViensToAdd);

                        context.SaveChanges();

                        MessageBox.Show("Import dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 🔽 Load dữ liệu hiển thị lên DataGridView
                        var danhSach = context.PhuCapNhanVien
                            .Include(p => p.NhanVien)
                            .Include(p => p.PhuCap)
                            .Select(p => new
                            {
                                p.Id,
                                MaNhanVien = p.NhanVienId,
                                HoTen = p.NhanVien.HoTen,
                                MaPhuCap = p.PhuCapId,
                                TenPhuCap = p.PhuCap.TenPhuCap,
                                MucPhuCap = p.PhuCap.MucPhuCap,
                                NgayApDung = p.NgayApDung
                            })
                            .ToList();

                        dataGridView.DataSource = null;
                        dataGridView.AutoGenerateColumns = true;
                        dataGridView.DataSource = danhSach;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Có lỗi xảy ra khi mở hoặc đọc file Excel: {ex.Message}", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void dtpThangNam_ValueChanged(object sender, EventArgs e)
        {
            XemPhuCapTheoThang(dtpThangNam.Value);
        }
        private void XemPhuCapTheoThang(DateTime thangNam)
        {
            context = new QLNSDbContext();
            var list = context.PhuCapNhanVien
                .Include(p => p.NhanVien)
                .Include(p => p.PhuCap)
                .Where(p => p.NgayApDung.Month == thangNam.Month && p.NgayApDung.Year == thangNam.Year)
                .Select(p => new DanhSachPhuCapNhanVien
                {
                    Id = p.Id,
                    MaNV = p.NhanVien.Id,
                    HoTen = p.NhanVien.HoTen,
                    MaPhuCap = p.PhuCap.Id,
                    TenPhuCap = p.PhuCap.TenPhuCap,
                    MucPhuCap = p.PhuCap.MucPhuCap.ToString(),
                    NgayApDung = p.NgayApDung
                })
                .ToList();

            phuCapNhanVien = new BindingList<DanhSachPhuCapNhanVien>(list);
            bindingSource.DataSource = phuCapNhanVien;

            if (list.Count == 0) ResetControls();
            else DisplaySelectedData();
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            // Ghi log nếu cần
            Console.WriteLine($"Lỗi tại dòng {e.RowIndex}, cột {e.ColumnIndex}: {e.Exception.Message}");
        }
        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null && int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out int maNV))
            {
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                if (nv != null) txtHoTen.Text = nv.HoTen;
            }
        }
    }
}