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

namespace QuanLyNhanSu.Forms
{
    public partial class frmChucVu : Form
    {
        QLNSDbContext context = new QLNSDbContext(); // Sử dụng constructor không tham số
        bool xuLyThem = false;
        int maChucVu;
        public frmChucVu()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            txtMaChucVu.Enabled = trangThai;
            txtTenChucVu.Enabled = trangThai;
            txtMoTa.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }


        private void frmChucVu_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSach = context.ChucVus
        .Select(c => new
        {
            MaChucVu = c.Id,
            TenChucVu = c.TenChucVu,
            MoTa = c.MoTa
        }).ToList();
            List<ChucVu> DanhSachChucVu = context.ChucVus.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DanhSachChucVu;

            txtMaChucVu.DataBindings.Clear();
            txtMaChucVu.DataBindings.Add("Text", bindingSource, "Id", false, DataSourceUpdateMode.Never);

            txtTenChucVu.DataBindings.Clear();
            txtTenChucVu.DataBindings.Add("Text", bindingSource, "TenChucVu", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
            // Ẩn cột NhanViens nếu tồn tại
            if (dataGridView.Columns["NhanViens"] != null)
            {
                dataGridView.Columns["NhanViens"].Visible = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMoTa.Clear();
            txtMaChucVu.Clear();
            txtTenChucVu.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chức vụ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
               
                int id = Convert.ToInt32(txtMaChucVu.Text);

            
                ChucVu cv = context.ChucVus.Find(id);

                if (cv != null)
                {
            
                    context.ChucVus.Remove(cv);
                    context.SaveChanges();

                
                    MessageBox.Show("Xóa chức vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                  
                    frmChucVu_Load(sender, e);
                }
                else
                {
                   
                    MessageBox.Show("Không tìm thấy chức vụ để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }




        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            maChucVu = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value); // nếu cột Id là cột đầu tiên

            txtMaChucVu.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenChucVu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên chức vụ !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                ChucVu cv = new ChucVu
                {
                    TenChucVu = txtTenChucVu.Text,
                    MoTa = txtMoTa.Text
                };
                context.ChucVus.Add(cv);
            }
            else
            {
                ChucVu cv = context.ChucVus.Find(maChucVu);
                if (cv != null)
                {
                    cv.TenChucVu = txtTenChucVu.Text;
                    cv.MoTa = txtMoTa.Text;
                    context.ChucVus.Update(cv);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu chức vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmChucVu_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmChucVu_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
