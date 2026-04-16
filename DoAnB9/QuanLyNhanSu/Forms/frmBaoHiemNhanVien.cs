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
using ClosedXML.Excel;
using QuanLyNhanSu.Data;
using static QuanLyNhanSu.Data.BaoHiemNhanVien;


namespace QuanLyNhanSu.Forms
{
    public partial class frmBaoHiemNhanVien : Form
    {

        private BindingSource bindingSource = new BindingSource();
        QLNSDbContext context = new QLNSDbContext();
        int id;
        BindingList<DanhSachBaoHiemNhanVien> baoHiemNhanVien = new BindingList<DanhSachBaoHiemNhanVien>();

        private static int GetComboSelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is int intValue) return intValue;
            if (int.TryParse(comboBox.SelectedValue?.ToString(), out int parsed)) return parsed;
            return 0;
        }
        public frmBaoHiemNhanVien(int baoHiemNhanVien = 0)
        {
            InitializeComponent();
            id = baoHiemNhanVien;
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            cboMaNhanVien.Enabled = trangThai;
            cboMaBaoHiem.Enabled = trangThai;
            dtpNgapApDung.Enabled = trangThai;
            dtpNgapHetHan.Enabled = trangThai;
            txtMaBaoHiemNhanVien.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
            btnTim.Enabled = !trangThai;
            txtTuKhoa.Enabled = !trangThai;
           
        }


        private void frmBaoHiemNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboMaNhanVien.DataSource = context.NhanViens.ToList();
            cboMaNhanVien.DisplayMember = "Id";
            cboMaNhanVien.ValueMember = "Id";
            cboMaNhanVien.SelectedIndex = -1;
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

            cboMaBaoHiem.DataSource = context.BaoHiems.ToList();
            cboMaBaoHiem.DisplayMember = "Id";
            cboMaBaoHiem.ValueMember = "Id";
            cboMaBaoHiem.SelectedIndex = -1;
            cboMaBaoHiem.SelectedIndexChanged += cboMaBaoHiem_SelectedIndexChanged;

            baoHiemNhanVien = new BindingList<DanhSachBaoHiemNhanVien>(
                context.BaoHiemNhanViens
                    .Include(b => b.NhanVien)
                    .Include(b => b.BaoHiem)
                    .Select(b => new BaoHiemNhanVien.DanhSachBaoHiemNhanVien
                    {
                        Id = b.Id,
                        MaNhanVien = b.NhanVien.Id,
                        HoTen = b.NhanVien.HoTen,
                        MaBaoHiem = b.BaoHiem.Id,
                        TenBaoHiem = b.BaoHiem.TenBaoHiem,
                        TyLeTrich = b.BaoHiem.TyLeTrich,
                        NgayApDung = b.NgayApDung,
                        NgayHetHan = b.NgayHetHan
                    })
                    .ToList()
            );

            bindingSource.DataSource = baoHiemNhanVien;
            dataGridView.DataSource = bindingSource;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.Columns.Clear();


            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Mã BHNV", Name = "colId" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNhanVien", HeaderText = "Mã Nhân Viên", Name = "colMaNhanVien" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", Name = "colHoTen" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBaoHiem", HeaderText = "Mã Bảo Hiểm", Name = "colMaBaoHiem" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBaoHiem", HeaderText = "Tên Bảo Hiểm", Name = "colTenBaoHiem" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TyLeTrich", HeaderText = "Tỷ Lệ Trích", Name = "colTyLeTrich" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayApDung", HeaderText = "Ngày Áp Dụng", Name = "colNgayApDung" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayHetHan", HeaderText = "Ngày Hết Hạn", Name = "colNgayHetHan" });

            // Load ban đầu
            LoadDanhSachBaoHiem();
            
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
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
            if (bindingSource.Current is DanhSachBaoHiemNhanVien item)
            {
                txtMaBaoHiemNhanVien.Text = item.Id.ToString();
                txtHoTen.Text = item.HoTen;
                txtTenBaoHiem.Text = item.TenBaoHiem;
                txtTyLeTrich.Text = item.TyLeTrich.ToString();
                dtpNgapApDung.Value = item.NgayApDung;
                dtpNgapHetHan.Value = item.NgayHetHan;

                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = item.MaNhanVien;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

                cboMaBaoHiem.SelectedIndexChanged -= cboMaBaoHiem_SelectedIndexChanged;
                cboMaBaoHiem.SelectedValue = item.MaBaoHiem;
                cboMaBaoHiem.SelectedIndexChanged += cboMaBaoHiem_SelectedIndexChanged;
            }
        }

        private void ResetControls()
        {
            txtMaBaoHiemNhanVien.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtTenBaoHiem.Text = string.Empty;
            txtTyLeTrich.Text = "0";
            dtpNgapApDung.Value = DateTime.Today;
            dtpNgapHetHan.Value = DateTime.Today;
            cboMaNhanVien.SelectedIndex = -1;
            cboMaBaoHiem.SelectedIndex = -1;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int idToDelete = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);

                var item = context.BaoHiemNhanViens.Find(idToDelete);
                if (item != null)
                {
                    var confirm = MessageBox.Show("Bạn có chắc muốn xóa mục này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirm == DialogResult.Yes)
                    {

                        var baoHiemToDelete = context.BaoHiems.Find(item.BaoHiemId);
                        var luong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == item.NhanVienId);

                        if (luong != null && baoHiemToDelete != null)
                        {
                            // Giảm tổng bảo hiểm của nhân viên trong bảng Bảng Lương
                            luong.TienBaoHiem = Math.Max(0, luong.TienBaoHiem - baoHiemToDelete.TyLeTrich);



                            // Gọi SaveChanges() để lưu thay đổi vào cơ sở dữ liệu
                            context.SaveChanges(); // Lưu ngay tại đây sau khi chỉnh sửa bảng lương
                        }

                        // Xóa bản ghi trong bảng PhuCapNhanVien
                        context.BaoHiemNhanViens.Remove(item);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cập nhật lại danh sách sau khi xóa
                        baoHiemNhanVien = new BindingList<DanhSachBaoHiemNhanVien>(
                            context.BaoHiemNhanViens
                                .Include(b => b.NhanVien)
                                .Include(b => b.BaoHiem)
                                .Select(b => new DanhSachBaoHiemNhanVien
                                {
                                    Id = b.Id,
                                    MaNhanVien = b.NhanVien.Id,
                                    HoTen = b.NhanVien.HoTen,
                                    MaBaoHiem = b.BaoHiem.Id,
                                    TenBaoHiem = b.BaoHiem.TenBaoHiem,
                                    TyLeTrich = b.BaoHiem.TyLeTrich,
                                    NgayApDung = b.NgayApDung,
                                    NgayHetHan = b.NgayHetHan

                                })
                                .ToList()
                        );

                        bindingSource.DataSource = baoHiemNhanVien;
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
                var item = context.BaoHiemNhanViens.Find(idToEdit);

                if (item != null)
                {
                    id = item.Id;
                    cboMaNhanVien.SelectedValue = item.NhanVienId;
                    cboMaBaoHiem.SelectedValue = item.BaoHiemId;
                    dtpNgapApDung.Value = item.NgayApDung;
                    dtpNgapHetHan.Value = item.NgayHetHan;
                    txtMaBaoHiemNhanVien.Text = item.Id.ToString();

                    BatTatChucNang(true);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int maNhanVien = GetComboSelectedId(cboMaNhanVien);
            int maBaoHiem = GetComboSelectedId(cboMaBaoHiem);
            if (maNhanVien <= 0 || maBaoHiem <= 0)
            {
                MessageBox.Show("Vui lòng chọn Mã nhân viên và Mã bảo hiểm đầy đủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayApDung = dtpNgapApDung.Value;
            DateTime ngayHetHan = dtpNgapHetHan.Value;

            if (id == 0) // Thêm mới
            {
                // Kiểm tra trùng phụ cấp cho cùng nhân viên
                bool isDuplicate = context.BaoHiemNhanViens.Any(b => b.NhanVienId == maNhanVien && b.BaoHiemId == maBaoHiem);
                if (isDuplicate)
                {
                    MessageBox.Show("Bảo hiểm này đã được gán cho nhân viên này rồi!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newItem = new BaoHiemNhanVien
                {
                    NhanVienId = maNhanVien,
                    BaoHiemId = maBaoHiem,
                    NgayApDung = ngayApDung,
                    NgayHetHan = ngayHetHan
                };
                context.BaoHiemNhanViens.Add(newItem);

                // Cập nhật bảng Lương (cộng bảo hiểm vào tổng phụ cấp)
                var baoHiem = context.BaoHiems.Find(maBaoHiem);
                var luong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);
                if (luong != null && baoHiem != null)
                {
                    luong.TienBaoHiem = luong.LuongCoBan * baoHiem.TyLeTrich;
                }
            }
            else // Cập nhật
            {
                var existingItem = context.BaoHiemNhanViens.Find(id);
                if (existingItem != null)
                {
                    // Trước khi sửa, cập nhật lại bảng Lương (giảm bảo hiểm cũ)
                    var oldBaoHiem = context.BaoHiems.Find(existingItem.BaoHiemId);
                    var oldLuong = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == existingItem.NhanVienId);
                    if (oldLuong != null && oldBaoHiem != null)
                    {
                        oldLuong.TienBaoHiem -= oldBaoHiem.TyLeTrich * oldLuong.LuongCoBan;
                    }

                    // Cập nhật thông tin BảoHiemNhanVien
                    existingItem.NhanVienId = maNhanVien;
                    existingItem.BaoHiemId = maBaoHiem;
                    existingItem.NgayApDung = ngayApDung;
                    existingItem.NgayHetHan = ngayHetHan;

                    context.Entry(existingItem).State = EntityState.Modified;

                    // Cập nhật lại bảng Lương (thêm bảo hiểm mới)
                    var newBaoHiem = context.BaoHiems.Find(maBaoHiem);
                    var newLuongUpdate = context.BangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);
                    if (newLuongUpdate != null && newBaoHiem != null)
                    {
                        newLuongUpdate.TienBaoHiem = newLuongUpdate.LuongCoBan * newBaoHiem.TyLeTrich;
                    }
                }
            }

            context.SaveChanges();

            MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Cập nhật lại danh sách bảo hiểm nhân viên
            baoHiemNhanVien = new BindingList<DanhSachBaoHiemNhanVien>(context.BaoHiemNhanViens
                .Include(b => b.NhanVien)
                .Include(b => b.BaoHiem)
                .Select(b => new DanhSachBaoHiemNhanVien
                {
                    Id = b.Id,
                    MaNhanVien = b.NhanVien.Id,
                    HoTen = b.NhanVien.HoTen,
                    MaBaoHiem = b.BaoHiem.Id,
                    TenBaoHiem = b.BaoHiem.TenBaoHiem,
                    TyLeTrich = b.BaoHiem.TyLeTrich,
                    NgayApDung = b.NgayApDung,
                    NgayHetHan = b.NgayHetHan
                })
                .ToList());

            bindingSource.DataSource = baoHiemNhanVien;
            dataGridView.DataSource = bindingSource;

            BatTatChucNang(false);
        }

        private void LoadDanhSachBaoHiem()
        {
            context = new QLNSDbContext();
            var list = context.BaoHiemNhanViens
                .Include(b => b.NhanVien)
                .Include(b => b.BaoHiem)
                .Select(b => new DanhSachBaoHiemNhanVien
                {
                    Id = b.Id,
                    MaNhanVien = b.NhanVien.Id,
                    HoTen = b.NhanVien.HoTen,
                    MaBaoHiem = b.BaoHiem.Id,
                    TenBaoHiem = b.BaoHiem.TenBaoHiem,
                    TyLeTrich = b.BaoHiem.TyLeTrich,
                    NgayApDung = b.NgayApDung,
                    NgayHetHan = b.NgayHetHan
                })
                .ToList();

            baoHiemNhanVien = new BindingList<DanhSachBaoHiemNhanVien>(list);
            bindingSource.DataSource = baoHiemNhanVien;
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("BaoHiemNhanVien");
                    for (int col = 0; col < dataGridView.Columns.Count; col++)
                    {
                        worksheet.Cell(1, col + 1).Value = dataGridView.Columns[col].HeaderText;
                    }

                    for (int row = 0; row < dataGridView.Rows.Count; row++)
                    {
                        for (int col = 0; col < dataGridView.Columns.Count; col++)
                        {
                            var cellValue = dataGridView.Rows[row].Cells[col].Value;
                            worksheet.Cell(row + 2, col + 1).Value = cellValue?.ToString() ?? string.Empty;
                        }
                    }

                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Excel Files|*.xlsx";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);

            cboMaNhanVien.SelectedIndex = -1;
            cboMaBaoHiem.SelectedIndex = -1;
            txtHoTen.Text = string.Empty;
            txtTyLeTrich.Text = string.Empty;
            txtTenBaoHiem.Text = string.Empty;
            dtpNgapApDung.Value = DateTime.Now;
            dtpNgapHetHan.Value = DateTime.Now;
            txtMaBaoHiemNhanVien.Text = string.Empty;

            id = 0;
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBaoHiemNhanVien_Load(sender, e);
        }

        private void btnImport_Click(object sender, EventArgs e)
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

                        var existingBaoHiemNhanViens = context.BaoHiemNhanViens.ToList(); // Tải trước danh sách BaoHiemNhanVien
                        var existingBangLuongs = context.BangLuongs.ToList(); // Tải trước bảng lương để tối ưu việc kiểm tra

                        List<BaoHiemNhanVien> baoHiemNhanViensToAdd = new List<BaoHiemNhanVien>();

                        foreach (var row in rows)
                        {
                            try
                            {
                                int maNhanVien = row.Cell(1).GetValue<int>();
                                int maBaoHiem = row.Cell(2).GetValue<int>();
                                DateTime ngayApDung = row.Cell(3).GetValue<DateTime>();
                                DateTime ngayHetHan = row.Cell(4).GetValue<DateTime>();


                                // Kiểm tra trùng lặp BaoHiemNhanVien
                                if (existingBaoHiemNhanViens.Any(x => x.NhanVienId == maNhanVien && x.BaoHiemId == maBaoHiem))
                                    continue;

                                var newItem = new BaoHiemNhanVien
                                {
                                    NhanVienId = maNhanVien,
                                    BaoHiemId = maBaoHiem,
                                    NgayApDung = ngayApDung,
                                    NgayHetHan = ngayHetHan
                                };

                                baoHiemNhanViensToAdd.Add(newItem);

                                // Cập nhật bảng lương
                                var baoHiem = context.BaoHiems.Find(maBaoHiem);
                                var luong = existingBangLuongs.FirstOrDefault(l => l.NhanVienId == maNhanVien);

                                if (luong != null && baoHiem != null)
                                {
                                    luong.TienBaoHiem = luong.LuongCoBan * baoHiem.TyLeTrich;
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Lỗi tại dòng: {row.RowNumber()} - {ex.Message}", "Lỗi Import Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        // Thêm dữ liệu vào cơ sở dữ liệu nếu có
                        if (baoHiemNhanViensToAdd.Any())
                        {
                            context.BaoHiemNhanViens.AddRange(baoHiemNhanViensToAdd);
                        }

                        // Lưu tất cả thay đổi vào cơ sở dữ liệu
                        context.SaveChanges();

                        MessageBox.Show("Import dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Load lại form
                        frmBaoHiemNhanVien_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Có lỗi xảy ra khi mở hoặc đọc file Excel: {ex.Message}", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void btnTim_Click(object sender, EventArgs e)
        {
          
            string tenBaoHiem = txtTuKhoa.Text.Trim().ToLower();

            var query = context.BaoHiemNhanViens
                .Include(bhnv => bhnv.BaoHiem)  
                .Include(bhnv => bhnv.NhanVien) 
                .AsQueryable();

            if (!string.IsNullOrEmpty(tenBaoHiem))
            {
                query = query.Where(bhnv => bhnv.BaoHiem.TenBaoHiem.ToLower().Contains(tenBaoHiem));
            }

            var result = query.Select(bhnv => new
            {
                Id = bhnv.Id,
                MaBaoHiem = bhnv.BaoHiem.Id,
                TenBaoHiem = bhnv.BaoHiem.TenBaoHiem,
                TyLeTrich = bhnv.BaoHiem.TyLeTrich,
                NgayApDung = bhnv.NgayApDung,
                NgayHetHan = bhnv.NgayHetHan,
                MaNhanVien = bhnv.NhanVien.Id,
                HoTen = bhnv.NhanVien.HoTen        // Tên nhân viên
            }).ToList();

            if (result.Any())
            {
                dataGridView.DataSource = result;
                MessageBox.Show("Tìm thấy " + result.Count() + " kết quả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không tìm thấy bảo hiểm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null && int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out int maNV))
            {
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                if (nv != null) txtHoTen.Text = nv.HoTen;
            }
        }

        private void cboMaBaoHiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaBaoHiem.SelectedValue != null && int.TryParse(cboMaBaoHiem.SelectedValue.ToString(), out int maBH))
            {
                var bh = context.BaoHiems.FirstOrDefault(x => x.Id == maBH);
                if (bh != null)
                {
                    txtTenBaoHiem.Text = bh.TenBaoHiem;
                    txtTyLeTrich.Text = bh.TyLeTrich.ToString();
                }
            }
        }
    }
}

