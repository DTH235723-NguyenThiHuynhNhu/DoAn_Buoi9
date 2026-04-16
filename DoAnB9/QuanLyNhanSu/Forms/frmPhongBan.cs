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
    public partial class frmPhongBan : Form
    {
        QLNSDbContext context = new QLNSDbContext(); // cần đảm bảo bạn có constructor không tham số
        bool xuLyThem = false;
        int maPhongBan;
        public frmPhongBan()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            txtTenPhong.Enabled = trangThai;
            txtMaPhong.Enabled = trangThai;
            txtMoTa.Enabled = trangThai;


            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            txtMoTa.Clear();
        }
        private void frmPhongBan_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSach = context.PhongBans
            .Select(p => new
        {
            MaPhong = p.Id,
            TenPhongBan = p.TenPhongBan,
            MoTa = p.MoTa
        }).ToList();
            List<PhongBan> DanhSachPhongBan = context.PhongBans.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DanhSachPhongBan;

            txtMaPhong.DataBindings.Clear();
            txtMaPhong.DataBindings.Add("Text", bindingSource, "Id", false, DataSourceUpdateMode.Never);

            txtTenPhong.DataBindings.Clear();
            txtTenPhong.DataBindings.Add("Text", bindingSource, "TenPhongBan", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;

            dataGridView.DataSource = bindingSource;

            // Ẩn cột NhanViens nếu tồn tại
            if (dataGridView.Columns["NhanViens"] != null)
            {
                dataGridView.Columns["NhanViens"].Visible = false;
            }


        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chức vụ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                int id = Convert.ToInt32(txtMaPhong.Text);


                PhongBan pb = context.PhongBans.Find(id);

                if (pb != null)
                {

                    context.PhongBans.Remove(pb);
                    context.SaveChanges();


                    MessageBox.Show("Xóa phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    frmPhongBan_Load(sender, e);
                }
                else
                {
                    // Nếu không tìm thấy chức vụ với ID đó
                    MessageBox.Show("Không tìm thấy phòng ban để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            maPhongBan = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value); // nếu cột Id là cột đầu tiên

            txtMaPhong.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng ban!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                PhongBan pb = new PhongBan
                {
                    TenPhongBan = txtTenPhong.Text,
                    MoTa = txtMoTa.Text
                };
                context.PhongBans.Add(pb);
            }
            else
            {
                PhongBan pb = context.PhongBans.Find(maPhongBan);
                if (pb != null)
                {
                    pb.TenPhongBan = txtTenPhong.Text;
                    pb.MoTa = txtMoTa.Text;
                    context.PhongBans.Update(pb);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmPhongBan_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhongBan_Load(sender, e );
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtMoTa.Clear();
            txtMaPhong.Clear();
            txtTenPhong.Clear();
        }
    }
}
