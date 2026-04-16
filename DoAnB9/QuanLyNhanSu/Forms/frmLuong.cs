using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyNhanSu.Data;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

using static QuanLyNhanSu.Data.ChucVu;
using System.Globalization;

namespace QuanLyNhanSu.Forms
{
    public partial class frmluong : Form
    {
        QLNSDbContext context = new QLNSDbContext(); // Sử dụng constructor không tham số
        bool xuLyThem = false;
        int maLuong;
        public frmluong()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            cboMaNhanVien.Enabled = trangThai;
            txtMaLuong.Enabled = trangThai;
            txtHeSoLuong.Enabled = trangThai;
            txtLuongCoBan.Enabled = trangThai;
            dtpThangNam.Enabled = trangThai;
            txtHoTen.Enabled = false; // luôn readonly, tự động điền

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }
        private void frmluong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            var danhSachLuong = context.Luongs
     .Select(l => new
     {
         l.MaLuong,
         l.MaNhanVien,
         HoTen = l.NhanVien.HoTen,
         l.HeSoLuong,
         ThangNam = l.ThangNam.ToString("yyyy-MM"),
         l.LuongCoBan
     }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = danhSachLuong;
            dataGridView.DataSource = bindingSource;

            // Gỡ binding cũ khỏi các textbox để tránh crash
            txtMaLuong.DataBindings.Clear();
            txtHeSoLuong.DataBindings.Clear();
            txtLuongCoBan.DataBindings.Clear();
            dtpThangNam.DataBindings.Clear();

            // Nạp danh sách nhân viên vào ComboBox, hiển thị Họ Tên
            var danhSachNV = context.NhanViens.ToList();
            cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
            cboMaNhanVien.DataSource = danhSachNV;
            cboMaNhanVien.DisplayMember = "HoTen";
            cboMaNhanVien.ValueMember = "Id";
            cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;

            // Đăng ký sự kiện click DataGridView
            dataGridView.SelectionChanged -= dataGridView_SelectionChanged;
            dataGridView.SelectionChanged += dataGridView_SelectionChanged;

            if (cboMaNhanVien.Items.Count > 0)
                cboMaNhanVien.SelectedIndex = 0;
            else
                txtHoTen.Text = string.Empty;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHeSoLuong.Clear();
            if (cboMaNhanVien.Items.Count > 0) cboMaNhanVien.SelectedIndex = 0;
            txtLuongCoBan.Clear();
            txtMaLuong.Clear();


        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLuong.Text))
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa lương cơ bản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!int.TryParse(txtMaLuong.Text, out int id))
                {
                    MessageBox.Show("Mã lương không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Luong l = context.Luongs.Find(id);
                if (l != null)
                {
                    context.Luongs.Remove(l);
                    context.SaveChanges();
                    MessageBox.Show("Xóa lương cơ bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmluong_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy lương cơ bản để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null || xuLyThem) return;
            var row = dataGridView.CurrentRow;

            // Lấy MaLuong từ cột đầu tiên (cột 0 = MaLuong)
            if (int.TryParse(row.Cells[0].Value?.ToString(), out int ml))
            {
                maLuong = ml;
                txtMaLuong.Text = ml.ToString();
            }

            // Tìm và chọn nhân viên trong ComboBox theo MaNhanVien
            if (int.TryParse(row.Cells["MaNhanVien"].Value?.ToString(), out int maNV))
            {
                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = maNV;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoTen.Text = nv?.HoTen ?? string.Empty;
            }

            // Điền hệ số và lương cơ bản
            txtHeSoLuong.Text = row.Cells["HeSoLuong"].Value?.ToString() ?? "";
            txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value?.ToString() ?? "";

            // Điền tháng năm
            if (DateTime.TryParseExact(row.Cells["ThangNam"].Value?.ToString(), "yyyy-MM",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime thangNam))
            {
                dtpThangNam.Value = thangNam;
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

            // Lấy MaLuong từ dòng đang chọn
            maLuong = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value);

            // Điền dữ liệu từ dòng được chọn vào form
            var row = dataGridView.CurrentRow;
            txtMaLuong.Text = maLuong.ToString();
            txtMaLuong.Enabled = false;

            if (int.TryParse(row.Cells["MaNhanVien"].Value?.ToString(), out int maNV))
            {
                cboMaNhanVien.SelectedIndexChanged -= cboMaNhanVien_SelectedIndexChanged;
                cboMaNhanVien.SelectedValue = maNV;
                cboMaNhanVien.SelectedIndexChanged += cboMaNhanVien_SelectedIndexChanged;
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoTen.Text = nv?.HoTen ?? string.Empty;
            }

            txtHeSoLuong.Text = row.Cells["HeSoLuong"].Value?.ToString() ?? "";
            txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value?.ToString() ?? "";

            if (DateTime.TryParseExact(row.Cells["ThangNam"].Value?.ToString(), "yyyy-MM",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime thangNam))
            {
                dtpThangNam.Value = thangNam;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!float.TryParse(txtHeSoLuong.Text, out float heSoLuong) ||
        !float.TryParse(txtLuongCoBan.Text, out float luongCoBan))
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ!");
                return;
            }

            if (!int.TryParse(cboMaNhanVien.SelectedValue?.ToString(), out int maNhanVien) || maNhanVien <= 0)
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên hợp lệ!");
                return;
            }
            if (heSoLuong <= 0 || luongCoBan <= 0)
            {
                MessageBox.Show("Hệ số lương và lương cơ bản phải lớn hơn 0.");
                return;
            }
            DateTime thangNam = ValidationHelper.FirstDayOfMonth(dtpThangNam.Value);

            if (xuLyThem)
            {
                bool trung = context.Luongs.Any(l =>
                    l.MaNhanVien == maNhanVien &&
                    l.ThangNam.Month == thangNam.Month &&
                    l.ThangNam.Year == thangNam.Year);
                if (trung)
                {
                    MessageBox.Show("Đã tồn tại bảng lương của nhân viên này trong tháng!");
                    return;
                }

                Luong luong = new Luong
                {
                    MaNhanVien = maNhanVien,
                    HeSoLuong = heSoLuong,
                    LuongCoBan = luongCoBan,
                    ThangNam = thangNam
                };

                context.Luongs.Add(luong);
                context.SaveChanges();
            }
            else
            {
                if (!int.TryParse(txtMaLuong.Text, out int maLuong))
                {
                    MessageBox.Show("Mã lương không hợp lệ!");
                    return;
                }

                var luong = context.Luongs.Find(maLuong);
                if (luong != null)
                {
                    bool trung = context.Luongs.Any(l =>
                        l.MaLuong != maLuong &&
                        l.MaNhanVien == maNhanVien &&
                        l.ThangNam.Month == thangNam.Month &&
                        l.ThangNam.Year == thangNam.Year);
                    if (trung)
                    {
                        MessageBox.Show("Đã tồn tại bảng lương của nhân viên này trong tháng!");
                        return;
                    }

                    luong.MaNhanVien = maNhanVien;
                    luong.HeSoLuong = heSoLuong;
                    luong.LuongCoBan = luongCoBan;
                    luong.ThangNam = thangNam;
                    context.SaveChanges();
                }
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BatTatChucNang(false);
            frmluong_Load(sender, e);
        }

        private void cboMaNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaNhanVien.SelectedValue != null && int.TryParse(cboMaNhanVien.SelectedValue.ToString(), out int maNV))
            {
                var nv = context.NhanViens.FirstOrDefault(x => x.Id == maNV);
                txtHoTen.Text = nv?.HoTen ?? string.Empty;
            }
            else
            {
                txtHoTen.Text = string.Empty;
            }
        }



        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmluong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("BangLuong");

                            // Header
                            worksheet.Cell(1, 1).Value = "Mã lương";
                            worksheet.Cell(1, 2).Value = "Mã nhân viên";
                            worksheet.Cell(1, 3).Value = "Họ tên";
                            worksheet.Cell(1, 4).Value = "Hệ số lương";
                            worksheet.Cell(1, 5).Value = "Lương cơ bản";
                            worksheet.Cell(1, 6).Value = "Tháng năm";

                            // Dữ liệu
                            var danhSach = context.Luongs.Include(l => l.NhanVien).ToList();
                            for (int i = 0; i < danhSach.Count; i++)
                            {
                                var l = danhSach[i];
                                worksheet.Cell(i + 2, 1).Value = l.MaLuong;
                                worksheet.Cell(i + 2, 2).Value = l.MaNhanVien;
                                worksheet.Cell(i + 2, 3).Value = l.NhanVien.HoTen;
                                worksheet.Cell(i + 2, 4).Value = l.HeSoLuong;
                                worksheet.Cell(i + 2, 5).Value = l.LuongCoBan;
                                worksheet.Cell(i + 2, 6).Value = l.ThangNam.ToString("yyyy-MM");
                            }

                            worksheet.Columns().AdjustToContents(); // Tự động giãn cột

                            workbook.SaveAs(sfd.FileName);
                            MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
                    }
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook(ofd.FileName))
                        {
                            var worksheet = workbook.Worksheets.First();
                            var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Bỏ dòng tiêu đề

                            foreach (var row in rows)
                            {
                                try
                                {
                                    // Đọc các cột dữ liệu
                                    int maNV = int.Parse(row.Cell(2).GetString());
                                    float heSo = float.Parse(row.Cell(4).GetString());
                                    float luongCoBan = float.Parse(row.Cell(5).GetString());
                                    if (heSo <= 0 || luongCoBan <= 0)
                                    {
                                        MessageBox.Show($"Lỗi dòng {row.RowNumber()}: Hệ số lương và lương cơ bản phải lớn hơn 0", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        continue;
                                    }

                                    // Kiểm tra và xử lý ngày tháng (tháng-năm)
                                    DateTime thangNam;
                                    var cell6 = row.Cell(6); // Cột "Tháng năm"

                                    // Kiểm tra giá trị ô trống hoặc không hợp lệ
                                    if (cell6.IsEmpty() || string.IsNullOrWhiteSpace(cell6.GetString()))
                                    {
                                        MessageBox.Show($"Lỗi dòng {row.RowNumber()}: Ô ngày tháng trống", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        continue; // Bỏ qua dòng này nếu ô ngày tháng trống
                                    }

                                    // Xử lý chuỗi "MMM-yy" (ví dụ: "Apr-24")
                                    if (DateTime.TryParseExact(cell6.GetString(), "MMM-yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out thangNam))
                                    {
                                        // Nếu là chuỗi kiểu "Apr-24", lấy ngày đầu tháng
                                        thangNam = new DateTime(thangNam.Year, thangNam.Month, 1);
                                    }
                                    else if (cell6.DataType == XLDataType.Number)
                                    {
                                        // Nếu giá trị là số đại diện cho ngày tháng (ví dụ: 45383)
                                        thangNam = DateTime.FromOADate(cell6.GetDouble());
                                    }
                                    else
                                    {
                                        MessageBox.Show($"Lỗi dòng {row.RowNumber()}: Không thể chuyển đổi ngày từ '{cell6.Value}'", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        continue; // Bỏ qua dòng này nếu ngày không hợp lệ
                                    }

                                    // Tạo đối tượng Luong và thêm vào cơ sở dữ liệu
                                    Luong l = new Luong
                                    {
                                        MaNhanVien = maNV,
                                        HeSoLuong = heSo,
                                        LuongCoBan = luongCoBan,
                                        ThangNam = new DateTime(thangNam.Year, thangNam.Month, 1)
                                    };

                                    bool daTonTai = context.Luongs.Any(x =>
                                        x.MaNhanVien == maNV &&
                                        x.ThangNam.Month == l.ThangNam.Month &&
                                        x.ThangNam.Year == l.ThangNam.Year);
                                    if (!daTonTai)
                                    {
                                        context.Luongs.Add(l);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Lỗi dòng {row.RowNumber()}: {ex.Message}", "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }

                            // Lưu thay đổi vào cơ sở dữ liệu
                            context.SaveChanges();
                            MessageBox.Show("Import thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Load lại dữ liệu (nếu cần)
                            frmluong_Load(sender, e);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi import: " + ex.Message, "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
