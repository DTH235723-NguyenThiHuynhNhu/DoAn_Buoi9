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

using static QuanLyNhanSu.Data.NhanVien; // hoặc namespace chứa class NhanVien và ChamCong


namespace QuanLyNhanSu.Forms
{
    public partial class frmChamCong : Form
    {
        private BindingSource bindingSource = new BindingSource();
        private readonly HelpProvider troGiup = new HelpProvider();
        QLNSDbContext context = new QLNSDbContext();
        int id;
        BindingList<DanhSachChamCong> chamCong = new BindingList<DanhSachChamCong>();
        public frmChamCong(int chamCong = 0)
        {
            InitializeComponent();
            id = chamCong;
            CauHinhTroGiup();

        }
        private void CauHinhTroGiup()
        {
            troGiup.SetShowHelp(cboMaNhanVien, true);
            troGiup.SetHelpString(cboMaNhanVien, "Chọn nhân viên cần chấm công.");
            troGiup.SetShowHelp(cboTrangThai, true);
            troGiup.SetHelpString(cboTrangThai, "Chọn trạng thái: Có mặt, Nghỉ có phép, Nghỉ không phép.");
            troGiup.SetShowHelp(dtpGioVao, true);
            troGiup.SetHelpString(dtpGioVao, "Khi có mặt, giờ vào phải nhỏ hơn giờ ra.");
            troGiup.SetShowHelp(dtpGioRa, true);
            troGiup.SetHelpString(dtpGioRa, "Khi có mặt, giờ ra phải lớn hơn giờ vào.");
            troGiup.SetShowHelp(txtGhiChu, true);
            troGiup.SetHelpString(txtGhiChu, "Nhập lý do khi chọn trạng thái nghỉ.");
            troGiup.SetShowHelp(btnLuu, true);
            troGiup.SetHelpString(btnLuu, "Lưu dữ liệu chấm công sau khi kiểm tra hợp lệ.");
        }
        private void BatTatChucNang(bool trangThai)
        {
            
            cboMaNhanVien.Enabled = trangThai;
            dtpGioVao.Enabled = trangThai;
            dtpGioRa.Enabled = trangThai;
            dtpNgayLam.Enabled = trangThai;
            txtGhiChu.Enabled = trangThai;
            cboTrangThai.Enabled = trangThai;
            txtMaChamCong.Enabled = trangThai;



        }
        private void frmChamCong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dtpChonNgay.Value = DateTime.Today;
            dtpNgayLam.Value = DateTime.Today;

            cboMaNhanVien.DataSource = context.NhanViens.ToList();
            cboMaNhanVien.DisplayMember = "Id"; // Hiển thị Mã nhân viên (1, 2, 3...)
            cboMaNhanVien.ValueMember = "Id";
            cboMaNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaNhanVien.SelectedIndex = -1;
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;


            cboTrangThai.DataSource = new List<string> { "Có mặt", "Nghỉ có phép", "Nghỉ không phép" };
            cboTrangThai.SelectedIndex = -1;


            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;

            chamCong = new BindingList<DanhSachChamCong>(
            context.ChamCongs
            .Include(c => c.NhanVien)
            .Where(c => c.Ngay.Date == DateTime.Today) // LỌC ngày hôm nay
            .Select(c => new DanhSachChamCong
            {
                Id = c.Id,
                MaNhanVien = c.NhanVien.Id,
                HoTen = c.NhanVien.HoTen,
                Ngay = c.Ngay,
                GioVao = c.GioVao,
                GioRa = c.GioRa,
                TrangThai = c.TrangThai ?? "Có mặt",
                GhiChu = c.GhiChu
            })
        .ToList()
);

            bindingSource.DataSource = chamCong;
            dataGridView.DataSource = bindingSource;
            dataGridView.AutoGenerateColumns = false;

            dataGridView.Columns.Clear();

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Mã chấm công", Name = "colId" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaNhanVien", HeaderText = "Mã Nhân Viên", Name = "colMaNhanVien" });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", Name = "colHoTen" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ngay", HeaderText = "Ngày", Name = "colNgay" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioVao", HeaderText = "Giờ vào", Name = "colGioVao" });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioRa", HeaderText = "Giờ ra", Name = "colGioRa" });

            var colTrangThai = new DataGridViewComboBoxColumn();
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.DataSource = new List<string> { "Có mặt", "Nghỉ có phép", "Nghỉ không phép" };
            dataGridView.Columns.Add(colTrangThai);

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú", Name = "colGhiChu" });


            // Không dùng DataBinding tự động để tránh lỗi khi danh sách trống
            dataGridView.DataError += new DataGridViewDataErrorEventHandler(dataGridView_DataError);
            
            // Tạm thời tắt sự kiện để không bị trigger khi load
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
            LoadDanhSachChamCong();
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;
            
            // Hiển thị dữ liệu dòng đầu tiên nếu có
            if (bindingSource.Count > 0)
            {
                DisplaySelectedData();
            }



        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);

            // Nếu đang có dòng được chọn → chế độ SỬA
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["colId"].Value != null)
            {
                int selectedId = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);
                id = selectedId;

                var currentItem = bindingSource.Current as DanhSachChamCong;
                if (currentItem != null)
                {
                    cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                    cboMaNhanVien.SelectedValue = currentItem.MaNhanVien;
                    cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

                    cboTrangThai.SelectedIndexChanged -= cboTrangThai_SelectedIndexChanged;
                    cboTrangThai.SelectedItem = currentItem.TrangThai;
                    cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;

                    txtHoTen.Text = currentItem.HoTen;
                    txtGhiChu.Text = currentItem.GhiChu;
                    dtpNgayLam.Value = currentItem.Ngay;
                    dtpGioVao.Value = currentItem.GioVao ?? DateTime.Now;
                    dtpGioRa.Value = currentItem.GioRa ?? DateTime.Now;
                    txtMaChamCong.Text = currentItem.Id.ToString();
                }
            }
            else
            {
                // Không có dòng chọn → chế độ THÊM MỚI
                id = 0;
                cboMaNhanVien.SelectedIndex = -1;
                cboTrangThai.SelectedIndex = -1;
                txtHoTen.Text = string.Empty;
                txtGhiChu.Text = string.Empty;
                dtpNgayLam.Value = DateTime.Now;
                dtpGioRa.Value = DateTime.Now;
                dtpGioVao.Value = DateTime.Now;
                txtMaChamCong.Text = string.Empty;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string trangThai = cboTrangThai.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(trangThai))
                {
                    MessageBox.Show("Vui lòng chọn trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboTrangThai.Focus();
                    return;
                }
                if (!new List<string> { "Có mặt", "Nghỉ có phép", "Nghỉ không phép" }.Contains(trangThai))
                {
                    MessageBox.Show("Trạng thái không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy Id nhân viên an toàn (ưu tiên SelectedValue, fallback Text)
                int nhanVienId = 0;
                bool hopLeNhanVien = false;
                if (cboMaNhanVien.SelectedItem is NhanVien nv)
                {
                    nhanVienId = nv.Id;
                    hopLeNhanVien = nhanVienId > 0;
                }
                else
                {
                    hopLeNhanVien = int.TryParse(cboMaNhanVien.SelectedValue?.ToString(), out nhanVienId) && nhanVienId > 0;
                }
                if (!hopLeNhanVien)
                {
                    MessageBox.Show("Vui lòng chọn mã nhân viên hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaNhanVien.Focus();
                    return;
                }
                if (!context.NhanViens.Any(x => x.Id == nhanVienId))
                {
                    MessageBox.Show("Mã nhân viên không tồn tại trong hệ thống. Vui lòng chọn lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaNhanVien.Focus();
                    return;
                }
                DateTime ngayLam = dtpNgayLam.Value.Date;
                DateTime? gioVao = null;
                DateTime? gioRa = null;

                if (!KiemTraDuLieuChamCong(trangThai, out gioVao, out gioRa))
                {
                    return;
                }
                // DB hiện tại đang ràng buộc GioVao/GioRa NOT NULL,
                // nên cần đảm bảo luôn có giá trị để tránh lỗi SaveChanges.
                gioVao ??= ngayLam;
                gioRa ??= ngayLam;

                if (id == 0)
                {
                    // Kiểm tra trùng chấm công
                    bool daChamCong = context.ChamCongs.Any(c => c.NhanVienId == nhanVienId && c.Ngay == ngayLam);
                    if (daChamCong)
                    {
                        MessageBox.Show("Nhân viên đã chấm công ngày này rồi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    ChamCong newChamCong = new ChamCong
                    {
                        NhanVienId = nhanVienId,
                        Ngay = ngayLam,
                        GioVao = gioVao,
                        GioRa = gioRa,
                        TrangThai = trangThai,
                        GhiChu = txtGhiChu.Text
                    };

                    context.ChamCongs.Add(newChamCong);
                    context.SaveChanges();
                    MessageBox.Show("Thêm chấm công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Sửa
                {
                    var chamCongUpdate = context.ChamCongs.FirstOrDefault(c => c.Id == id);
                    if (chamCongUpdate != null)
                    {
                        // Kiểm tra trùng khi sửa (ngoại trừ chính bản ghi đang sửa)
                        bool trungDuLieu = context.ChamCongs.Any(c => c.Id != id && c.NhanVienId == nhanVienId && c.Ngay == ngayLam);
                        if (trungDuLieu)
                        {
                            MessageBox.Show("Đã tồn tại chấm công cho nhân viên này vào ngày này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        chamCongUpdate.NhanVienId = nhanVienId;
                        chamCongUpdate.Ngay = ngayLam;
                        chamCongUpdate.GioVao = gioVao;
                        chamCongUpdate.GioRa = gioRa;
                        chamCongUpdate.TrangThai = trangThai;
                        chamCongUpdate.GhiChu = txtGhiChu.Text;

                        context.SaveChanges();
                        MessageBox.Show("Cập nhật chấm công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                dtpChonNgay.Value = ngayLam;
                LoadDanhSachChamCong();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                string chiTiet = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Không thể lưu chấm công.\nChi tiết: " + chiTiet, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private bool KiemTraDuLieuChamCong(string trangThai, out DateTime? gioVao, out DateTime? gioRa)
        {
            gioVao = null;
            gioRa = null;

            if (trangThai == "Có mặt")
            {
                gioVao = dtpGioVao.Value;
                gioRa = dtpGioRa.Value;

                if (gioVao.Value >= gioRa.Value)
                {
                    ValidationHelper.ShowWarning("Giờ vào phải nhỏ hơn giờ tan làm.");
                    dtpGioVao.Focus();
                    return false;
                }
            }

            if ((trangThai == "Nghỉ có phép" || trangThai == "Nghỉ không phép") && string.IsNullOrWhiteSpace(txtGhiChu.Text))
            {
                ValidationHelper.ShowWarning("Vui lòng nhập ghi chú lý do nghỉ.");
                txtGhiChu.Focus();
                return false;
            }

            return true;
        }
        private void LoadDanhSachChamCong()
        {
            context = new QLNSDbContext();
            DateTime loc = dtpChonNgay.Value.Date;
            var list = context.ChamCongs
                    .Include(c => c.NhanVien)
                    .Where(c => c.Ngay.Date == loc)
                    .Select(c => new DanhSachChamCong
                    {
                        Id = c.Id,
                        MaNhanVien = c.NhanVien.Id,
                        HoTen = c.NhanVien.HoTen,
                        Ngay = c.Ngay,
                        GioVao = c.GioVao,
                        GioRa = c.GioRa,
                        TrangThai = c.TrangThai,
                        GhiChu = c.GhiChu
                    })
                    .ToList();

            chamCong = new BindingList<DanhSachChamCong>(list);
            bindingSource.DataSource = chamCong;
            
            if (list.Count == 0)
            {
                ResetControls();
            }
            else
            {
                DisplaySelectedData();
            }
        }
        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTrangThai.SelectedItem != null)
            {
                if (cboTrangThai.SelectedItem.ToString() == "Nghỉ có phép" || cboTrangThai.SelectedItem.ToString() == "Nghỉ không phép")
                {
                    dtpGioVao.Enabled = false;
                    dtpGioRa.Enabled = false;
                    dtpNgayLam.Enabled = false;
                }
                else
                {
                    dtpGioVao.Enabled = true;
                    dtpGioRa.Enabled = true;
                    dtpNgayLam.Enabled = true;
                }
            }
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is ArgumentException)
            {
                MessageBox.Show("Giá trị không hợp lệ trong ComboBox.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            e.ThrowException = false;
        }
        private void LoadDanhSachChamCong(DateTime ngay)
        {
            var danhSach = context.ChamCongs
                .Include(c => c.NhanVien)
                .Where(c => c.Ngay.Date == ngay.Date)
                .Select(c => new DanhSachChamCong
                {
                    Id = c.Id,
                    MaNhanVien = c.NhanVien.Id,
                    HoTen = c.NhanVien.HoTen,
                    Ngay = c.Ngay,
                    GioVao = c.GioVao,
                    GioRa = c.GioRa,
                    TrangThai = c.TrangThai,
                    GhiChu = c.GhiChu
                })
                .ToList();

            chamCong = new BindingList<DanhSachChamCong>(danhSach);
            bindingSource.DataSource = chamCong;

            if (danhSach.Count == 0)
            {
                ResetControls();
            }
            else
            {
                DisplaySelectedData();
            }
        }
        private void DisplaySelectedData()
        {
            if (bindingSource.Current is DanhSachChamCong item)
            {
                txtMaChamCong.Text = item.Id.ToString();
                txtHoTen.Text = item.HoTen;
                txtGhiChu.Text = item.GhiChu;
                dtpNgayLam.Value = item.Ngay;
                dtpGioVao.Value = item.GioVao ?? DateTime.Now;
                dtpGioRa.Value = item.GioRa ?? DateTime.Now;

                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = item.MaNhanVien;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

                cboTrangThai.SelectedIndexChanged -= cboTrangThai_SelectedIndexChanged;
                cboTrangThai.SelectedItem = item.TrangThai;
                cboTrangThai_SelectedIndexChanged(null, null); // Cập nhật trạng thái Enabled của ô giờ
                cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            }
        }

        private void ResetControls()
        {
            txtMaChamCong.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            dtpNgayLam.Value = DateTime.Now;
            dtpGioVao.Value = DateTime.Now;
            dtpGioRa.Value = DateTime.Now;
            cboMaNhanVien.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
        }


        private void dtpChonNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSachChamCong(dtpChonNgay.Value.Date);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmChamCong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["colId"].Value != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colId"].Value);
                DisplaySelectedData();
            }
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null && int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out int maNV))
            {
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                if (nv != null)
                {
                    txtHoTen.Text = nv.HoTen;
                }
            }
        }
    }
}
