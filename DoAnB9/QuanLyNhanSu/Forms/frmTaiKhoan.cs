using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;
using QuanLyNhanSu.Data;

namespace QuanLyNhanSu.Forms
{
    public partial class frmTaiKhoan : Form
    {
        QLNSDbContext context = new QLNSDbContext(); // Sử dụng constructor không tham số
        bool xuLyThem = false;
        int maTaiKhoan;
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            txtMaTaiKhoan.Enabled = trangThai;
            txtHoTen.Enabled = trangThai;
            txtTenDangNhap.Enabled = trangThai;
            txtMatKhau.Enabled = trangThai;
            cboQuyenHan.Enabled = trangThai;
            txtGhiChu.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtMaTaiKhoan.Clear();
            txtMaTaiKhoan.Enabled = false;

            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;
            txtGhiChu.Clear();

            txtHoTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                int id = Convert.ToInt32(txtMaTaiKhoan.Text);


                TaiKhoan tk = context.TaiKhoans.Find(id);

                if (tk != null)
                {

                    context.TaiKhoans.Remove(tk);
                    context.SaveChanges();


                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    frmTaiKhoan_Load(sender, e);
                }
                else
                {

                    MessageBox.Show("Không tìm thấy tài khoản để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            maTaiKhoan = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value); // nếu cột Id là cột đầu tiên

            txtMaTaiKhoan.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                TaiKhoan tk = new TaiKhoan
                {
                    HoTen = txtHoTen.Text,
                    TenDangNhap = txtTenDangNhap.Text,
                    MatKhau = BC.HashPassword(txtMatKhau.Text),
                    QuyenHan = cboQuyenHan.Text,
                    GhiChu = txtGhiChu.Text

                };
                context.TaiKhoans.Add(tk);
            }
            else
            {
                TaiKhoan tk = context.TaiKhoans.Find(maTaiKhoan);
                if (tk != null)
                {
                    tk.HoTen = txtHoTen.Text;
                    tk.TenDangNhap = txtTenDangNhap.Text;
                    tk.MatKhau = BC.HashPassword(txtMatKhau.Text);

                    tk.QuyenHan = cboQuyenHan.Text;
                    tk.GhiChu = txtGhiChu.Text;
                    context.TaiKhoans.Update(tk);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmTaiKhoan_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTaiKhoan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSach = context.TaiKhoans
        .Select(t => new
        {
            MaTaiKhoan = t.MaTaiKhoan,
            HoTen = t.HoTen,
            TenDangNhap = t.TenDangNhap,
            MatKhau = t.MatKhau,
            QuyenHan = t.QuyenHan,
            GhiChu = t.GhiChu
        }).ToList();
            List<TaiKhoan> DanhSachTaiKhoan = context.TaiKhoans.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DanhSachTaiKhoan;

            txtMaTaiKhoan.DataBindings.Clear();
            txtMaTaiKhoan.DataBindings.Add("Text", bindingSource, "MaTaiKhoan", false, DataSourceUpdateMode.Never);

            txtHoTen.DataBindings.Clear();
            txtHoTen.DataBindings.Add("Text", bindingSource, "HoTen", false, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", false, DataSourceUpdateMode.Never);

            txtMatKhau.DataBindings.Clear();
            txtMatKhau.DataBindings.Add("Text", bindingSource, "MatKhau", false, DataSourceUpdateMode.Never);


            txtGhiChu.DataBindings.Clear();
            txtGhiChu.DataBindings.Add("Text", bindingSource, "GhiChu", false, DataSourceUpdateMode.Never);

            // Danh sách quyền hạn cố định
            List<string> dsQuyenHan = new List<string> { "Admin", "User" };
            cboQuyenHan.DataSource = dsQuyenHan;


            dataGridView.DataSource = bindingSource;
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dataGridView.CellFormatting += (s, e) =>
            {
                if (dataGridView.Columns[e.ColumnIndex].Name == "MatKhau" && e.Value != null)
                {
                    e.Value = new string('*', e.Value.ToString().Length);
                }
            };

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
