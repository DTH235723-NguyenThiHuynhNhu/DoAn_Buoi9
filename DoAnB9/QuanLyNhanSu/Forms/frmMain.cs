using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.InkML;
using QuanLyNhanSu.Data;
using QuanLyNhanSu.Reports;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyNhanSu.Forms
{
    public partial class frmMain : Form
    {
        QLNSDbContext context = new QLNSDbContext();
        private readonly HelpProvider troGiup = new HelpProvider();

        frmBaoHiem baoHiem = null;
        frmChamCong chamCong = null;
        frmChucVu chucVu = null;
        frmDangNhap dangNhap = null;
        frmNhanVien nhanVien = null;
        frmluong luong = null;
        frmBangChamCong bangChamCong = null;
        frmPhongBan phongBan = null;
        frmPhuCap phuCap = null;
        frmPhuCapNhanVien phuCapNhanVien = null;
        frmTaiKhoan taiKhoan = null;
        ThongKeNhanVien thongKeNhanVien = null;
        frmBangLuong bangLuong = null;
        ThongKe thongKe = null;
        ThongKeLuong thongKeLuong = null;
        frmBaoHiemNhanVien baoHiemNhanVien = null;
        AboutBox1 aboutBox1 = null;
        frmHelp help = null;

        string hoVaTenNhanVien = "";
        public frmMain()
        {
            frmFlash flash = new frmFlash();
            flash.ShowDialog();
            InitializeComponent();
            CauHinhTroGiup();
        }
        private void CauHinhTroGiup()
        {
            troGiup.SetShowHelp(this, true);
            troGiup.SetHelpString(this, "Form chính: dùng menu hoặc thanh công cụ để mở các module Nhân viên, Chấm công, Lương và Báo cáo.");

            var menu = Controls.OfType<MenuStrip>().FirstOrDefault();
            if (menu != null)
            {
                troGiup.SetShowHelp(menu, true);
                troGiup.SetHelpString(menu, "Thanh menu chức năng của hệ thống.");
            }

            var status = Controls.OfType<StatusStrip>().FirstOrDefault();
            if (status != null)
            {
                troGiup.SetShowHelp(status, true);
                troGiup.SetHelpString(status, "Thanh trạng thái hiển thị thông tin đăng nhập.");
            }
        }
        public void ChuaDangNhap()
        {
            // Sáng đăng nhập
            mnuDangNhap.Enabled = true;
            // Mờ tất cả
            mnuDangXuat.Enabled = false;
            mnuBangLuong.Enabled = false;
            mnuBaoHiem.Enabled = false;
            mnuChamCOng.Enabled = false;
            mnuChucVu.Enabled = false;
            mnuLuong.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuPhongBan.Enabled = false;
            mnuPhuCap.Enabled = false;
            mnuPhuCapNhanVIen.Enabled = false;
            mnuThongKe.Enabled = false;
            mnuHDSD.Enabled = false;
            mnuTTPM.Enabled = false;
            mnuTaiKhoan.Enabled = false;

            btnDangNhap.Enabled = true;
            btnBHXH.Enabled = false;
            btnChamCong.Enabled = false;
            btnChucVu.Enabled = false;
            btnDangXuat.Enabled = false;
            btnLuong.Enabled = false;
            btnNhanVien.Enabled = false;
            btnPhongBan.Enabled = false;
            btnPhuCap.Enabled = false;
            btnTaiKhoan.Enabled = false;

            // Hiển thị thông tin trên thanh trạng thái
            lblTrangThai.Text = "Chưa đăng nhập.";
        }
        public void QuyenQuanLy()
        {

            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuBangLuong.Enabled = true;
            mnuBaoHiem.Enabled = true;
            mnuChamCOng.Enabled = true;
            mnuChucVu.Enabled = true;
            mnuLuong.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuPhongBan.Enabled = true;
            mnuPhuCap.Enabled = true;
            mnuPhuCapNhanVIen.Enabled = true;
            mnuThongKe.Enabled = true;
            mnuHDSD.Enabled = true;
            mnuTTPM.Enabled = true;
            mnuTaiKhoan.Enabled = true;

            btnDangNhap.Enabled = false;
            btnDangXuat.Enabled = true;
            btnBHXH.Enabled = true;
            btnChamCong.Enabled = true;
            btnChucVu.Enabled = true;
            btnLuong.Enabled = true;
            btnNhanVien.Enabled = true;
            btnPhongBan.Enabled = true;
            btnPhuCap.Enabled = true;
            btnTaiKhoan.Enabled = true;
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuBangLuong.Enabled = false;
            mnuBaoHiem.Enabled = true;
            mnuChamCOng.Enabled = true;
            mnuChucVu.Enabled = false;
            mnuLuong.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuPhongBan.Enabled = false;
            mnuPhuCap.Enabled = false;
            mnuPhuCapNhanVIen.Enabled = true;
            mnuThongKe.Enabled = false;
            mnuHDSD.Enabled = true;
            mnuTTPM.Enabled = true;

            btnDangNhap.Enabled = false;
            btnDangXuat.Enabled = true;
            btnBHXH.Enabled = true;
            btnChamCong.Enabled = true;
            btnChucVu.Enabled = false;
            btnLuong.Enabled = false;
            btnNhanVien.Enabled = false;
            btnPhongBan.Enabled = false;
            btnPhuCap.Enabled = true;
            btnTaiKhoan.Enabled = false;
            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else
                nhanVien.Activate();
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn"; Process.Start(info);
        }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();
            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;
                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var taiKhoan = context.TaiKhoans.FirstOrDefault(r => r.TenDangNhap == tenDangNhap);
                    if (taiKhoan == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BC.Verify(matKhau, taiKhoan.MatKhau))
                        {
                            hoVaTenNhanVien = taiKhoan.HoTen;

                            if (taiKhoan.QuyenHan == "Admin")
                                QuyenQuanLy();
                            else if (taiKhoan.QuyenHan == "User")
                                QuyenNhanVien();
                            else
                                ChuaDangNhap();
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }

                }
            }


        }





        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuPhongBan_Click(object sender, EventArgs e)
        {
            if (phongBan == null || phongBan.IsDisposed)
            {
                phongBan = new frmPhongBan();
                phongBan.MdiParent = this;
                phongBan.Show();
            }
            else
                phongBan.Activate();
        }

        private void mnuChucVu_Click(object sender, EventArgs e)
        {
            if (chucVu == null || chucVu.IsDisposed)
            {
                chucVu = new frmChucVu();
                chucVu.MdiParent = this;
                chucVu.Show();
            }
            else
                chucVu.Activate();
        }

        private void mnuLuong_Click(object sender, EventArgs e)
        {
            if (luong == null || luong.IsDisposed)
            {
                luong = new frmluong();
                luong.MdiParent = this;
                luong.Show();
            }
            else
                luong.Activate();
        }

        private void mnuPhuCap_Click(object sender, EventArgs e)
        {
            if (phuCap == null || phuCap.IsDisposed)
            {
                phuCap = new frmPhuCap();
                phuCap.MdiParent = this;
                phuCap.Show();
            }
            else
                phuCap.Activate();
        }

        private void mnuBaoHiem_Click(object sender, EventArgs e)
        {
            if (baoHiem == null || baoHiem.IsDisposed)
            {
                baoHiem = new frmBaoHiem();
                baoHiem.MdiParent = this;
                baoHiem.Show();
            }
            else
                baoHiem.Activate();
        }

        private void mnuChamCOng_Click(object sender, EventArgs e)
        {
            if (chamCong == null || chamCong.IsDisposed)
            {
                chamCong = new frmChamCong();
                chamCong.MdiParent = this;
                chamCong.Show();
            }
            else
                chamCong.Activate();
        }

        private void mnuPhuCapNhanVIen_Click(object sender, EventArgs e)
        {
            if (phuCapNhanVien == null || phuCapNhanVien.IsDisposed)
            {
                phuCapNhanVien = new frmPhuCapNhanVien();
                phuCapNhanVien.MdiParent = this;
                phuCapNhanVien.Show();
            }
            else
                phuCapNhanVien.Activate();
        }

        private void mnuBangLuong_Click(object sender, EventArgs e)
        {
            if (bangLuong == null || bangLuong.IsDisposed)
            {
                bangLuong = new frmBangLuong();
                bangLuong.MdiParent = this;
                bangLuong.Show();
            }
            else
                bangLuong.Activate();
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null || taiKhoan.IsDisposed)
            {
                taiKhoan = new frmTaiKhoan();
                taiKhoan.MdiParent = this;
                taiKhoan.Show();
            }
            else
                taiKhoan.Activate();
        }



        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            mnuDangNhap_Click(sender, e);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            mnuDangXuat_Click(sender, e);
        }
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            mnuNhanVien_Click(sender, e);
        }

        private void btnChucVu_Click(object sender, EventArgs e)
        {
            mnuChucVu_Click(sender, e);
        }

        private void btnPhongBan_Click(object sender, EventArgs e)
        {
            mnuPhongBan_Click(sender, e);
        }

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            mnuChamCOng_Click(sender, e);
        }



        private void btnPhuCap_Click(object sender, EventArgs e)
        {
            mnuPhuCapNhanVIen_Click(sender, e);
        }

        private void btnBHXH_Click(object sender, EventArgs e)
        {
            mnuBảoHiểmNhânViên_Click(sender, e);
        }

        private void btnLuong_Click(object sender, EventArgs e)
        {
            mnuBangLuong_Click(sender, e);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            mnuTaiKhoan_Click(sender, e);
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            if (thongKeNhanVien == null || thongKeNhanVien.IsDisposed)
            {
                thongKeNhanVien = new ThongKeNhanVien();
                thongKeNhanVien.Show();
            }
            else
                thongKeNhanVien.Activate();
        }

        private void mnuTTPM_Click(object sender, EventArgs e)
        {
            if (aboutBox1 == null || aboutBox1.IsDisposed)
            {
                aboutBox1 = new AboutBox1();
                aboutBox1.Show();
            }
            else
                aboutBox1.Activate();
        }

        private void mnuHDSD_Click(object sender, EventArgs e)
        {
            if (help == null || help.IsDisposed)
            {
                help = new frmHelp();
                help.Show();
            }
            else
                help.Activate();
        }

        private void mnuBảoHiểmNhânViên_Click(object sender, EventArgs e)
        {
            if (baoHiemNhanVien == null || baoHiemNhanVien.IsDisposed)
            {
                baoHiemNhanVien = new frmBaoHiemNhanVien();
                baoHiemNhanVien.Show();
            }
            else
                baoHiemNhanVien.Activate();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            mnuThoat_Click(sender, e);
        }

        private void mnuThongkeLuong_Click(object sender, EventArgs e)
        {
            if (thongKeLuong == null || thongKeLuong.IsDisposed)
            {
                thongKeLuong = new ThongKeLuong();
                thongKeLuong.MdiParent = this;
                thongKeLuong.Show();
            }
            else
                chucVu.Activate();
        }

        private void mnuBieuDoLuong_Click(object sender, EventArgs e)
        {
            if (thongKe == null || thongKe.IsDisposed)
            {
                thongKe = new ThongKe();
                thongKe.MdiParent = this;
                thongKe.Show();
            }
            else
                chucVu.Activate();
        }

        private void mnuBangChamCong_Click(object sender, EventArgs e)
        {
            if (bangChamCong == null || bangChamCong.IsDisposed)
            {
                bangChamCong = new frmBangChamCong();
                bangChamCong.MdiParent = this;
                bangChamCong.Show();
            }
            else
                bangChamCong.Activate();
        }
    }
}
