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
    public partial class frmBaoHiem : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        bool xuLyThem = false;
        int maBaoHiem;
        public frmBaoHiem()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            txtMaBaoHiem.Enabled = trangThai;
            txtTenBaoHiem.Enabled = trangThai;
            txtTyLeTrich.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }
        private void frmBaoHiem_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSach = context.BaoHiems
        .Select(b => new
        {
            MaBaoHiem = b.Id,
            TenBaoHiem = b.TenBaoHiem,
            TyLeTrich = b.TyLeTrich
        }).ToList();
            List<BaoHiem> DanhSachBaoHiem= context.BaoHiems.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DanhSachBaoHiem;

            txtMaBaoHiem.DataBindings.Clear();
            txtMaBaoHiem.DataBindings.Add("Text", bindingSource, "Id", false, DataSourceUpdateMode.Never);

            txtTenBaoHiem.DataBindings.Clear();
            txtTenBaoHiem.DataBindings.Add("Text", bindingSource, "TenBaoHiem", false, DataSourceUpdateMode.Never);

            txtTyLeTrich.DataBindings.Clear();
            txtTyLeTrich.DataBindings.Add("Text", bindingSource, "TyLeTrich", false, DataSourceUpdateMode.Never);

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
            txtMaBaoHiem.Clear();
            txtTenBaoHiem.Clear();
            txtTyLeTrich.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa bảo hiểm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(txtMaBaoHiem.Text);
                BaoHiem bh = context.BaoHiems.Find(id);
                if (bh != null)
                {
                    context.BaoHiems.Remove(bh);
                    context.SaveChanges();
                    MessageBox.Show("Xóa bảo hiểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmBaoHiem_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bảo hiểm để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            maBaoHiem = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value); // nếu cột Id là cột đầu tiên

            txtMaBaoHiem.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenBaoHiem.Text) || string.IsNullOrWhiteSpace(txtTyLeTrich.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ nội dung bảo hiểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtTyLeTrich.Text, out decimal tyLeTrich))
            {
                MessageBox.Show("Mức bảo hiểm phải là một số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                BaoHiem bh = new BaoHiem
                {
                    TenBaoHiem = txtTenBaoHiem.Text,
                    TyLeTrich = tyLeTrich
                };
                context.BaoHiems.Add(bh);
            }
            else
            {
                BaoHiem bh = context.BaoHiems.Find(maBaoHiem);
                if (bh != null)
                {
                    bh.TenBaoHiem = txtTenBaoHiem.Text;
                    bh.TyLeTrich = tyLeTrich;
                    context.BaoHiems.Update(bh);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu bảo hiểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmBaoHiem_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmBaoHiem_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
