using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Forms
{
    public partial class frmNhanVien : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        private readonly HelpProvider troGiup = new HelpProvider();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Path.Combine(Application.StartupPath, "..\\..\\..\\Images");
        private const int TuoiToiThieu = 21;

        public frmNhanVien()
        {
            InitializeComponent();
            CauHinhTroGiup();
        }
        private void CauHinhTroGiup()
        {
            troGiup.SetShowHelp(txtHoTen, true);
            troGiup.SetHelpString(txtHoTen, "Nhập họ tên nhân viên (ít nhất 3 ký tự).");
            troGiup.SetShowHelp(dtpNgaySinh, true);
            troGiup.SetHelpString(dtpNgaySinh, "Nhân viên phải từ 21 tuổi trở lên.");
            troGiup.SetShowHelp(dtpNgayVaoLam, true);
            troGiup.SetHelpString(dtpNgayVaoLam, "Ngày vào làm phải từ mốc đủ 21 tuổi.");
            troGiup.SetShowHelp(txtCCCD, true);
            troGiup.SetHelpString(txtCCCD, "CCCD gồm đúng 12 chữ số.");
            troGiup.SetShowHelp(txtDienThoai, true);
            troGiup.SetHelpString(txtDienThoai, "Số điện thoại hợp lệ từ 10 đến 11 chữ số.");
            troGiup.SetShowHelp(btnLuu, true);
            troGiup.SetHelpString(btnLuu, "Lưu thông tin nhân viên sau khi kiểm tra dữ liệu.");
        }

        private void BatTatChucNang(bool enable)
        {
            foreach (Control ctrl in Controls)
                if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker || ctrl is PictureBox)
                    ctrl.Enabled = enable;

            btnLuu.Enabled = enable;
            btnHuyBo.Enabled = enable;
            btnThem.Enabled = !enable;
            btnSua.Enabled = !enable;
            btnXoa.Enabled = !enable;
            btnThoat.Enabled = !enable;
            txtTim.Enabled = !enable;
            btnTim.Enabled = !enable;

            txtCCCD.Enabled = enable;
            txtDiaChi.Enabled = enable;
            txtDienThoai.Enabled = enable;
            txtGioiTinh.Enabled = enable;
            txtHoTen.Enabled = enable;
            txtMaNV.Enabled = enable;
            txtPath.Enabled = enable;
            cboChucVu.Enabled = enable;
            cboPhongBan.Enabled = enable;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            var nvList = context.NhanViens.Include(n => n.ChucVu).Include(n => n.PhongBan).Select(nv => new
            {
                nv.Id,
                nv.HoTen,
                nv.NgaySinh,
                nv.GioiTinh,
                nv.CMND,
                nv.NgayVaoLam,
                nv.DiaChi,
                nv.SoDienThoai,
                nv.HinhAnh,
                PhongBan = nv.PhongBan.TenPhongBan,
                nv.PhongBanId,
                ChucVu = nv.ChucVu.TenChucVu,
                nv.ChucVuId
            }).ToList();

            var binding = new BindingSource { DataSource = nvList };
            dataGridView.DataSource = binding;

            BindControl(txtMaNV, "Text", binding, "Id");
            BindControl(txtHoTen, "Text", binding, "HoTen");
            BindControl(txtDiaChi, "Text", binding, "DiaChi");
            BindControl(txtDienThoai, "Text", binding, "SoDienThoai");
            BindControl(txtCCCD, "Text", binding, "CMND");
            BindControl(txtGioiTinh, "Text", binding, "GioiTinh");
            BindControl(dtpNgaySinh, "Value", binding, "NgaySinh");
            BindControl(dtpNgayVaoLam, "Value", binding, "NgayVaoLam");

            BindCombo(cboPhongBan, context.PhongBans.ToList(), "TenPhongBan", "Id", binding, "PhongBanId");
            BindCombo(cboChucVu, context.ChucVus.ToList(), "TenChucVu", "Id", binding, "ChucVuId");



            picHinhAnh.DataBindings.Clear();
            var imgBinding = new Binding("ImageLocation", binding, "HinhAnh", true);
            imgBinding.Format += (s, ev) => ev.Value = Path.Combine(imagesFolder, ev.Value.ToString());
            picHinhAnh.DataBindings.Add(imgBinding);


            txtPath.DataBindings.Clear();
            var pathBinding = new Binding("Text", binding, "HinhAnh", true);
            pathBinding.Format += (s, ev) =>
            {
                if (ev.Value != null)
                    ev.Value = Path.Combine(imagesFolder, ev.Value.ToString());
            };
            txtPath.DataBindings.Add(pathBinding);



        }

        void BindControl(Control ctrl, string prop, object source, string data)
        {
            ctrl.DataBindings.Clear();
            ctrl.DataBindings.Add(prop, source, data);
        }

        void BindCombo(ComboBox combo, object source, string display, string value, object bindSource, string bindField)
        {
            combo.DataSource = source;
            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataBindings.Clear();
            combo.DataBindings.Add("SelectedValue", bindSource, bindField);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            foreach (Control ctrl in Controls)
                if (ctrl is TextBox) ((TextBox)ctrl).Clear();
            txtCCCD.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtGioiTinh .Clear();
            txtHoTen.Clear();
            txtMaNV.Clear();
            txtPath.Clear();
            
            dtpNgaySinh.Value = dtpNgayVaoLam.Value = DateTime.Today;
            cboChucVu.SelectedIndex = cboPhongBan.SelectedIndex = -1;
            picHinhAnh.Image = null;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xoá nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var nv = context.NhanViens.Find(Convert.ToInt32(txtMaNV.Text));
                if (nv != null)
                {

                    context.NhanViens.Remove(nv);
                    context.SaveChanges();


                    MessageBox.Show("Xóa chức vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    frmNhanVien_Load(sender, e);
                }
                else
                {

                    MessageBox.Show("Không tìm thấy nhân viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(txtMaNV.Text);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (cboPhongBan.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPhongBan.Focus();
                return;
            }
            if (cboChucVu.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboChucVu.Focus();
                return;
            }
            if (!KiemTraDuLieuNhanVien())
            {
                return;
            }

            string tenHinh = string.Empty;
            if (!string.IsNullOrWhiteSpace(txtPath.Text) && File.Exists(txtPath.Text))
            {
                tenHinh = Path.GetFileName(txtPath.Text);
                var path = Path.Combine(imagesFolder, tenHinh);
                if (!File.Exists(path)) File.Copy(txtPath.Text, path);
            }

            if (xuLyThem)
            {
                context.NhanViens.Add(new NhanVien
                {
                    HoTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = txtGioiTinh.Text,
                    CMND = txtCCCD.Text,
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    DiaChi = txtDiaChi.Text,
                    SoDienThoai = txtDienThoai.Text,
                    HinhAnh = tenHinh,
                    PhongBanId = (int)cboPhongBan.SelectedValue,
                    ChucVuId = (int)cboChucVu.SelectedValue
                });
            }
            else
            {
                var nv = context.NhanViens.Find(id);
                if (nv != null)
                {
                    nv.HoTen = txtHoTen.Text;
                    nv.NgaySinh = dtpNgaySinh.Value;
                    nv.GioiTinh = txtGioiTinh.Text;
                    nv.CMND = txtCCCD.Text;
                    nv.NgayVaoLam = dtpNgayVaoLam.Value;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.SoDienThoai = txtDienThoai.Text;
                    if (!string.IsNullOrEmpty(tenHinh))
                    {
                        nv.HinhAnh = tenHinh;
                    }
                    nv.PhongBanId = (int)cboPhongBan.SelectedValue;
                    nv.ChucVuId = (int)cboChucVu.SelectedValue;
                }
            }

            try
            {
                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                frmNhanVien_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e) => frmNhanVien_Load(sender, e);

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        private void txtPath_TextChanged(object sender, EventArgs e)
        {
            picHinhAnh.Image = File.Exists(txtPath.Text) ? Image.FromFile(txtPath.Text) : null;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                // Lấy đường dẫn ảnh từ giá trị trong cột
                string path = e.Value.ToString();

                // Kiểm tra nếu đường dẫn hợp lệ và file tồn tại
                if (File.Exists(path))
                {
                    // Chuyển đường dẫn thành hình ảnh và gán cho cell
                    e.Value = Image.FromFile(path);
                }
                else
                {
                    // Nếu không có ảnh, đặt giá trị cell là null
                    e.Value = null;
                }
            }

        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            if (!btnLuu.Enabled) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png" })
                if (ofd.ShowDialog() == DialogResult.OK) txtPath.Text = ofd.FileName;
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                var nvList = context.NhanViens.Include(n => n.ChucVu).Include(n => n.PhongBan).ToList();

                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("NhanVien");
                    int row = 1;

                    // Tiêu đề
                    ws.Cell(row, 1).Value = "Mã NV";
                    ws.Cell(row, 2).Value = "Họ Tên";
                    ws.Cell(row, 3).Value = "Ngày Sinh";
                    ws.Cell(row, 4).Value = "Giới Tính";
                    ws.Cell(row, 5).Value = "CCCD";
                    ws.Cell(row, 6).Value = "Ngày Vào Làm";
                    ws.Cell(row, 7).Value = "Địa Chỉ";
                    ws.Cell(row, 8).Value = "SĐT";
                    ws.Cell(row, 9).Value = "Phòng Ban";
                    ws.Cell(row, 10).Value = "Chức Vụ";
                    ws.Cell(row, 11).Value = "Hình Ảnh";

                    row++;

                    foreach (var nv in nvList)
                    {
                        ws.Cell(row, 1).Value = nv.Id;
                        ws.Cell(row, 2).Value = nv.HoTen;
                        ws.Cell(row, 3).Value = nv.NgaySinh.ToShortDateString();
                        ws.Cell(row, 4).Value = nv.GioiTinh;
                        ws.Cell(row, 5).Value = nv.CMND;
                        ws.Cell(row, 6).Value = nv.NgayVaoLam.ToShortDateString();
                        ws.Cell(row, 7).Value = nv.DiaChi;
                        ws.Cell(row, 8).Value = nv.SoDienThoai;
                        ws.Cell(row, 9).Value = nv.PhongBan?.TenPhongBan;
                        ws.Cell(row, 10).Value = nv.ChucVu?.TenChucVu;

                        // Thêm hình ảnh nếu có
                        string imgPath = Path.Combine(imagesFolder, nv.HinhAnh ?? "");
                        if (File.Exists(imgPath))
                        {
                            var image = ws.AddPicture(imgPath)
                                .MoveTo(ws.Cell(row, 11))
                                .Scale(0.2); // thu nhỏ
                        }

                        row++;
                    }

                    // Auto fit các cột (trừ cột hình)
                    for (int i = 1; i <= 10; i++)
                        ws.Column(i).AdjustToContents();

                    // Lưu file
                    SaveFileDialog sfd = new SaveFileDialog
                    {
                        Filter = "Excel Files|*.xlsx",
                        Title = "Xuất danh sách nhân viên",
                        FileName = "DanhSachNhanVien.xlsx"
                    };

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }


        private void btnTim_Click(object sender, EventArgs e)
        {
            string hoTen = txtTim.Text.Trim();

            var query = context.NhanViens
                .Include(nv => nv.PhongBan)
                .Include(nv => nv.ChucVu)
                .AsQueryable();

            if (!string.IsNullOrEmpty(hoTen))
            {
                query = query.Where(nv => nv.HoTen.ToLower().Contains(hoTen.ToLower()));
            }

            var result = query.Select(nv => new
            {
                nv.Id,
                nv.HoTen,
                nv.NgaySinh,
                nv.GioiTinh,
                nv.CMND,
                nv.NgayVaoLam,
                nv.DiaChi,
                nv.SoDienThoai,
                nv.HinhAnh,
                PhongBan = nv.PhongBan.TenPhongBan,
                nv.PhongBanId,
                ChucVu = nv.ChucVu.TenChucVu,
                nv.ChucVuId
            }).ToList();

            if (result.Any())
            {
                dataGridView.DataSource = result;
                MessageBox.Show("Tìm thấy " + result.Count + " kết quả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmNhanVien_Load(sender, e); // load lại danh sách
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Files|*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook(ofd.FileName))
                        {
                            var ws = workbook.Worksheet(1);
                            var rows = ws.RangeUsed().RowsUsed().Skip(1); // Bỏ dòng tiêu đề

                            foreach (var row in rows)
                            {
                                string hoTen = row.Cell(2).GetString();
                                DateTime ngaySinh = DateTime.Parse(row.Cell(3).GetString());
                                string gioiTinh = row.Cell(4).GetString();
                                string cmnd = row.Cell(5).GetString();
                                DateTime ngayVaoLam = DateTime.Parse(row.Cell(6).GetString());
                                string diaChi = row.Cell(7).GetString();
                                string sdt = row.Cell(8).GetString();
                                string tenPhongBan = row.Cell(9).GetString();
                                string tenChucVu = row.Cell(10).GetString();
                                string hinhAnh = row.Cell(11).GetString();

                                // Tìm ID Phòng ban và Chức vụ
                                var phongBan = context.PhongBans.FirstOrDefault(p => p.TenPhongBan == tenPhongBan);
                                var chucVu = context.ChucVus.FirstOrDefault(c => c.TenChucVu == tenChucVu);

                                if (phongBan == null || chucVu == null)
                                {
                                    MessageBox.Show($"Không tìm thấy phòng ban/chức vụ tại dòng: {row.RowNumber()}");
                                    continue;
                                }
                        if (!KiemTraTuoiNhanVien(ngaySinh, ngayVaoLam))
                        {
                            MessageBox.Show($"Dòng {row.RowNumber()}: Nhân viên phải từ {TuoiToiThieu} tuổi trở lên và ngày vào làm phải sau sinh nhật {TuoiToiThieu} tuổi.");
                            continue;
                        }


                                var nv = new NhanVien
                                {
                                    HoTen = hoTen,
                                    NgaySinh = ngaySinh,
                                    GioiTinh = gioiTinh,
                                    CMND = cmnd,
                                    NgayVaoLam = ngayVaoLam,
                                    DiaChi = diaChi,
                                    SoDienThoai = sdt,
                                    PhongBanId = phongBan.Id,
                                    ChucVuId = chucVu.Id,
                                    HinhAnh = hinhAnh
                                };

                                context.NhanViens.Add(nv);
                            }


                            context.SaveChanges();
                            MessageBox.Show("Import thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmNhanVien_Load(sender, e);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi import: " + ex.Message);
                    }
                }
            }
        }

        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            
        }

        private bool KiemTraDuLieuNhanVien()
        {
            string hoTen = txtHoTen.Text.Trim();
            if (hoTen.Length < 3)
            {
                ValidationHelper.ShowWarning("Họ tên phải có ít nhất 3 ký tự.");
                txtHoTen.Focus();
                return false;
            }

            DateTime ngaySinh = dtpNgaySinh.Value.Date;
            DateTime ngayVaoLam = dtpNgayVaoLam.Value.Date;
            if (!KiemTraTuoiNhanVien(ngaySinh, ngayVaoLam))
            {
                ValidationHelper.ShowWarning($"Nhân viên phải từ {TuoiToiThieu} tuổi trở lên và ngày vào làm phải sau sinh nhật {TuoiToiThieu} tuổi.");
                dtpNgaySinh.Focus();
                return false;
            }

            string cccd = txtCCCD.Text.Trim();
            if (!ValidationHelper.IsValidCccd(cccd))
            {
                ValidationHelper.ShowWarning("CCCD phải gồm đúng 12 chữ số.");
                txtCCCD.Focus();
                return false;
            }

            string soDienThoai = txtDienThoai.Text.Trim();
            if (!ValidationHelper.IsValidPhone(soDienThoai))
            {
                ValidationHelper.ShowWarning("Số điện thoại phải từ 10-11 chữ số.");
                txtDienThoai.Focus();
                return false;
            }

            return true;
        }

        private bool KiemTraTuoiNhanVien(DateTime ngaySinh, DateTime ngayVaoLam)
        {
            DateTime mocTuoiToiThieu = ngaySinh.AddYears(TuoiToiThieu);
            return mocTuoiToiThieu < DateTime.Today && ngayVaoLam >= mocTuoiToiThieu;
        }
    }

}
