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
    public partial class frmPhuCap : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        bool xuLyThem = false;
        int maPhuCap;
        public frmPhuCap()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuyBo.Enabled = trangThai;
            txtMaPhuCap.Enabled = trangThai;
            txtMucPhuCap.Enabled = trangThai;
            txtTenPhuCap.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }
        private void frmPhuCap_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            var danhSach = context.PhuCaps
        .Select(p => new
        {
            MaPhuCap = p.Id,
            TenPhuCap = p.TenPhuCap,
            MucPhuCap = p.MucPhuCap
        }).ToList();
            List<PhuCap> DanhSachPhuCap = context.PhuCaps.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = DanhSachPhuCap;

            txtMaPhuCap.DataBindings.Clear();
            txtMaPhuCap.DataBindings.Add("Text", bindingSource, "Id", false, DataSourceUpdateMode.Never);

            txtMucPhuCap.DataBindings.Clear();
            txtMucPhuCap.DataBindings.Add("Text", bindingSource, "MucPhuCap", false, DataSourceUpdateMode.Never);

            txtTenPhuCap.DataBindings.Clear();
            txtTenPhuCap.DataBindings.Add("Text", bindingSource, "TenPhuCap", false, DataSourceUpdateMode.Never);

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
            txtMaPhuCap.Clear();
            txtMucPhuCap.Clear();
            txtTenPhuCap.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phụ cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(txtMaPhuCap.Text);
                PhuCap pc = context.PhuCaps.Find(id);
                if (pc != null)
                {
                    context.PhuCaps.Remove(pc);
                    context.SaveChanges();
                    MessageBox.Show("Xóa phụ cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmPhuCap_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phụ cấp để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            maPhuCap = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value); // nếu cột Id là cột đầu tiên

            txtMaPhuCap.Enabled = false;
        }

       
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhuCap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phụ cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhuCap.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMucPhuCap.Text))
            {
                MessageBox.Show("Vui lòng nhập mức phụ cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucPhuCap.Focus();
                return;
            }

            if (!decimal.TryParse(txtMucPhuCap.Text, out decimal mucPhuCap))
            {
                MessageBox.Show("Mức phụ cấp phải là một số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                PhuCap pc = new PhuCap
                {
                    TenPhuCap = txtTenPhuCap.Text,
                    MucPhuCap = mucPhuCap
                };
                context.PhuCaps.Add(pc); 
            }
            else
            {
                PhuCap pc = context.PhuCaps.Find(maPhuCap);
                if (pc != null)
                {
                    pc.TenPhuCap = txtTenPhuCap.Text;
                    pc.MucPhuCap = mucPhuCap;
                    context.PhuCaps.Update(pc); 
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu phụ cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            frmPhuCap_Load(sender, e);
        }


        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmPhuCap_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
