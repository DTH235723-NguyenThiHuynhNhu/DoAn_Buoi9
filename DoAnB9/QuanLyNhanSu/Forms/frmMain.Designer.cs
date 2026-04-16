namespace QuanLyNhanSu.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuPhongBan = new ToolStripMenuItem();
            mnuChucVu = new ToolStripMenuItem();
            mnuLuong = new ToolStripMenuItem();
            mnuPhuCap = new ToolStripMenuItem();
            mnuBaoHiem = new ToolStripMenuItem();
            mnuChamCOng = new ToolStripMenuItem();
            mnuPhuCapNhanVIen = new ToolStripMenuItem();
            mnuBangLuong = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuBảoHiểmNhânViên = new ToolStripMenuItem();
            mnuBangChamCong = new ToolStripMenuItem();
            báoCáoThốngKêToolStripMenuItem = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuThongkeLuong = new ToolStripMenuItem();
            mnuBieuDoLuong = new ToolStripMenuItem();
            trợgiúpToolStripMenuItem = new ToolStripMenuItem();
            mnuHDSD = new ToolStripMenuItem();
            mnuTTPM = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            toolStrip1 = new ToolStrip();
            btnDangNhap = new ToolStripButton();
            btnDangXuat = new ToolStripButton();
            toolStripButton3 = new ToolStripSeparator();
            btnNhanVien = new ToolStripButton();
            btnChucVu = new ToolStripButton();
            btnPhongBan = new ToolStripButton();
            btnChamCong = new ToolStripButton();
            btnPhuCap = new ToolStripButton();
            btnBHXH = new ToolStripButton();
            btnLuong = new ToolStripButton();
            toolStripButton12 = new ToolStripSeparator();
            btnTaiKhoan = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnThoat = new ToolStripButton();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = SystemColors.ControlLightLight;
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, báoCáoThốngKêToolStripMenuItem, trợgiúpToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(984, 30);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.BackColor = SystemColors.ButtonHighlight;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, toolStripSeparator1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.ShowShortcutKeys = false;
            mnuHeThong.Size = new Size(85, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Image = Properties.Resources.login_16;
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(183, 26);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Image = Properties.Resources.logout_16;
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(183, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(180, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Image = Properties.Resources.exit1;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(183, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien, mnuPhongBan, mnuChucVu, mnuLuong, mnuPhuCap, mnuBaoHiem, mnuChamCOng, mnuPhuCapNhanVIen, mnuBangLuong, mnuTaiKhoan, mnuBảoHiểmNhânViên, mnuBangChamCong });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "&Quản lý";
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Image = Properties.Resources.users_1_321;
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(222, 26);
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuPhongBan
            // 
            mnuPhongBan.Image = Properties.Resources.corporate;
            mnuPhongBan.Name = "mnuPhongBan";
            mnuPhongBan.Size = new Size(222, 26);
            mnuPhongBan.Text = "Phòng ban";
            mnuPhongBan.Click += mnuPhongBan_Click;
            // 
            // mnuChucVu
            // 
            mnuChucVu.Image = Properties.Resources.employee3;
            mnuChucVu.Name = "mnuChucVu";
            mnuChucVu.Size = new Size(222, 26);
            mnuChucVu.Text = "Chức vụ";
            mnuChucVu.Click += mnuChucVu_Click;
            // 
            // mnuLuong
            // 
            mnuLuong.Image = Properties.Resources.salary;
            mnuLuong.Name = "mnuLuong";
            mnuLuong.Size = new Size(222, 26);
            mnuLuong.Text = "Lương";
            mnuLuong.Click += mnuLuong_Click;
            // 
            // mnuPhuCap
            // 
            mnuPhuCap.Image = Properties.Resources.bonus1;
            mnuPhuCap.Name = "mnuPhuCap";
            mnuPhuCap.Size = new Size(222, 26);
            mnuPhuCap.Text = "Phụ cấp";
            mnuPhuCap.Click += mnuPhuCap_Click;
            // 
            // mnuBaoHiem
            // 
            mnuBaoHiem.Image = Properties.Resources.z6155652521955_34a4bf5b38595d0273791565e654370a;
            mnuBaoHiem.Name = "mnuBaoHiem";
            mnuBaoHiem.Size = new Size(222, 26);
            mnuBaoHiem.Text = "Bảo hiểm";
            mnuBaoHiem.Click += mnuBaoHiem_Click;
            // 
            // mnuChamCOng
            // 
            mnuChamCOng.Image = Properties.Resources.international_day;
            mnuChamCOng.Name = "mnuChamCOng";
            mnuChamCOng.Size = new Size(222, 26);
            mnuChamCOng.Text = "Chấm công";
            mnuChamCOng.Click += mnuChamCOng_Click;
            // 
            // mnuPhuCapNhanVIen
            // 
            mnuPhuCapNhanVIen.Image = Properties.Resources.bonus1;
            mnuPhuCapNhanVIen.Name = "mnuPhuCapNhanVIen";
            mnuPhuCapNhanVIen.Size = new Size(222, 26);
            mnuPhuCapNhanVIen.Text = "Phụ cấp nhân viên";
            mnuPhuCapNhanVIen.Click += mnuPhuCapNhanVIen_Click;
            // 
            // mnuBangLuong
            // 
            mnuBangLuong.Image = Properties.Resources.salary;
            mnuBangLuong.Name = "mnuBangLuong";
            mnuBangLuong.Size = new Size(222, 26);
            mnuBangLuong.Text = "Bảng lương";
            mnuBangLuong.Click += mnuBangLuong_Click;
            // 
            // mnuTaiKhoan
            // 
            mnuTaiKhoan.Image = Properties.Resources.user_check_32;
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Size = new Size(222, 26);
            mnuTaiKhoan.Text = "Tài khoản";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            // 
            // mnuBảoHiểmNhânViên
            // 
            mnuBảoHiểmNhânViên.Image = Properties.Resources.z6155652521955_34a4bf5b38595d0273791565e654370a;
            mnuBảoHiểmNhânViên.Name = "mnuBảoHiểmNhânViên";
            mnuBảoHiểmNhânViên.Size = new Size(222, 26);
            mnuBảoHiểmNhânViên.Text = "Bảo hiểm nhân viên";
            mnuBảoHiểmNhânViên.Click += mnuBảoHiểmNhânViên_Click;
            // 
            // mnuBangChamCong
            // 
            mnuBangChamCong.Image = Properties.Resources.international_day1;
            mnuBangChamCong.Name = "mnuBangChamCong";
            mnuBangChamCong.Size = new Size(222, 26);
            mnuBangChamCong.Text = "Bảng chấm công";
            mnuBangChamCong.Click += mnuBangChamCong_Click;
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            báoCáoThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuThongkeLuong, mnuBieuDoLuong });
            báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            báoCáoThốngKêToolStripMenuItem.Size = new Size(144, 24);
            báoCáoThốngKêToolStripMenuItem.Text = "&Báo cáo-Thống kê";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Image = Properties.Resources.chart_32;
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(220, 26);
            mnuThongKe.Text = "Thống kê nhân viên";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuThongkeLuong
            // 
            mnuThongkeLuong.Image = Properties.Resources.chart_32;
            mnuThongkeLuong.Name = "mnuThongkeLuong";
            mnuThongkeLuong.Size = new Size(220, 26);
            mnuThongkeLuong.Text = "Thống kê lương";
            mnuThongkeLuong.Click += mnuThongkeLuong_Click;
            // 
            // mnuBieuDoLuong
            // 
            mnuBieuDoLuong.Image = Properties.Resources.chart_32;
            mnuBieuDoLuong.Name = "mnuBieuDoLuong";
            mnuBieuDoLuong.Size = new Size(220, 26);
            mnuBieuDoLuong.Text = "Biểu đồ lương";
            mnuBieuDoLuong.Click += mnuBieuDoLuong_Click;
            // 
            // trợgiúpToolStripMenuItem
            // 
            trợgiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuHDSD, mnuTTPM });
            trợgiúpToolStripMenuItem.Name = "trợgiúpToolStripMenuItem";
            trợgiúpToolStripMenuItem.Size = new Size(78, 24);
            trợgiúpToolStripMenuItem.Text = "&Trợ giúp";
            // 
            // mnuHDSD
            // 
            mnuHDSD.Name = "mnuHDSD";
            mnuHDSD.Size = new Size(230, 26);
            mnuHDSD.Text = "Hướng dẫn sử dụng";
            mnuHDSD.Click += mnuHDSD_Click;
            // 
            // mnuTTPM
            // 
            mnuTTPM.Name = "mnuTTPM";
            mnuTTPM.Size = new Size(230, 26);
            mnuTTPM.Text = "Thông tin phần mềm";
            mnuTTPM.Click += mnuTTPM_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel2, lblLienKet });
            statusStrip.Location = new Point(0, 515);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(984, 26);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(151, 20);
            lblTrangThai.Text = "toolStripStatusLabel1";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(665, 20);
            toolStripStatusLabel2.Spring = true;
            toolStripStatusLabel2.Text = "toolStripStatusLabel2";
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(151, 20);
            lblLienKet.Text = "toolStripStatusLabel3";
            lblLienKet.Click += lblLienKet_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = SystemColors.Info;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnDangNhap, btnDangXuat, toolStripButton3, btnNhanVien, btnChucVu, btnPhongBan, btnChamCong, btnPhuCap, btnBHXH, btnLuong, toolStripButton12, btnTaiKhoan, toolStripSeparator2, btnThoat });
            toolStrip1.Location = new Point(0, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(984, 27);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnDangNhap
            // 
            btnDangNhap.Image = Properties.Resources.login_16;
            btnDangNhap.ImageTransparentColor = Color.Magenta;
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(106, 24);
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Image = Properties.Resources.logout_16;
            btnDangXuat.ImageTransparentColor = Color.Magenta;
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(101, 24);
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(6, 27);
            // 
            // btnNhanVien
            // 
            btnNhanVien.Image = Properties.Resources.users_1_32;
            btnNhanVien.ImageTransparentColor = Color.Magenta;
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(99, 24);
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnChucVu
            // 
            btnChucVu.Image = Properties.Resources.employee2;
            btnChucVu.ImageTransparentColor = Color.Magenta;
            btnChucVu.Name = "btnChucVu";
            btnChucVu.Size = new Size(85, 24);
            btnChucVu.Text = "Chức vụ";
            btnChucVu.Click += btnChucVu_Click;
            // 
            // btnPhongBan
            // 
            btnPhongBan.Image = Properties.Resources.corporate1;
            btnPhongBan.ImageTransparentColor = Color.Magenta;
            btnPhongBan.Name = "btnPhongBan";
            btnPhongBan.Size = new Size(104, 24);
            btnPhongBan.Text = "Phòng ban";
            btnPhongBan.Click += btnPhongBan_Click;
            // 
            // btnChamCong
            // 
            btnChamCong.Image = Properties.Resources.international_day;
            btnChamCong.ImageTransparentColor = Color.Magenta;
            btnChamCong.Name = "btnChamCong";
            btnChamCong.Size = new Size(108, 24);
            btnChamCong.Text = "Chấm công";
            btnChamCong.Click += btnChamCong_Click;
            // 
            // btnPhuCap
            // 
            btnPhuCap.Image = Properties.Resources.bonus1;
            btnPhuCap.ImageTransparentColor = Color.Magenta;
            btnPhuCap.Name = "btnPhuCap";
            btnPhuCap.Size = new Size(85, 24);
            btnPhuCap.Text = "Phụ cấp";
            btnPhuCap.Click += btnPhuCap_Click;
            // 
            // btnBHXH
            // 
            btnBHXH.Image = Properties.Resources.z6155652521955_34a4bf5b38595d0273791565e654370a;
            btnBHXH.ImageTransparentColor = Color.Magenta;
            btnBHXH.Name = "btnBHXH";
            btnBHXH.Size = new Size(73, 24);
            btnBHXH.Text = "BHXH";
            btnBHXH.Click += btnBHXH_Click;
            // 
            // btnLuong
            // 
            btnLuong.Image = Properties.Resources.salary;
            btnLuong.ImageTransparentColor = Color.Magenta;
            btnLuong.Name = "btnLuong";
            btnLuong.Size = new Size(75, 24);
            btnLuong.Text = "Lương";
            btnLuong.Click += btnLuong_Click;
            // 
            // toolStripButton12
            // 
            toolStripButton12.Name = "toolStripButton12";
            toolStripButton12.Size = new Size(6, 27);
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.Image = Properties.Resources.user_check_32;
            btnTaiKhoan.ImageTransparentColor = Color.Magenta;
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(95, 24);
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            // 
            // btnThoat
            // 
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageTransparentColor = Color.Magenta;
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(71, 24);
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(984, 541);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMain";
            Load += frmMain_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private ToolStripMenuItem trợgiúpToolStripMenuItem;
        private ToolStripMenuItem mnuHDSD;
        private ToolStripMenuItem mnuTTPM;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuPhongBan;
        private ToolStripMenuItem mnuChucVu;
        private ToolStripMenuItem mnuLuong;
        private ToolStripMenuItem mnuPhuCap;
        private ToolStripMenuItem mnuBaoHiem;
        private ToolStripMenuItem mnuChamCOng;
        private ToolStripMenuItem mnuPhuCapNhanVIen;
        private ToolStripMenuItem mnuBangLuong;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuThoat;
        private ToolStrip toolStrip1;
        private ToolStripButton btnDangNhap;
        private ToolStripButton btnDangXuat;
        private ToolStripSeparator toolStripButton3;
        private ToolStripButton btnNhanVien;
        private ToolStripButton btnChucVu;
        private ToolStripButton btnPhongBan;
        private ToolStripButton btnChamCong;
        private ToolStripButton btnPhuCap;
        private ToolStripButton btnBHXH;
        private ToolStripButton btnLuong;
        private ToolStripSeparator toolStripButton12;
        private ToolStripButton btnTaiKhoan;
        private ToolStripMenuItem mnuBảoHiểmNhânViên;
        private ToolStripButton btnThoat;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuThongkeLuong;
        private ToolStripMenuItem mnuBieuDoLuong;
        private ToolStripMenuItem mnuBangChamCong;
    }
}