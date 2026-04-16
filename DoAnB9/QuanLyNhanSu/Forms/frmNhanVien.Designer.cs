namespace QuanLyNhanSu.Forms
{
    partial class frmNhanVien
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btnTim = new Button();
            txtCCCD = new TextBox();
            btnImport = new Button();
            picHinhAnh = new PictureBox();
            btnXuat = new Button();
            label1 = new Label();
            btnDoiAnh = new Button();
            label4 = new Label();
            txtPath = new TextBox();
            label5 = new Label();
            btnThoat = new Button();
            label2 = new Label();
            btnHuyBo = new Button();
            label9 = new Label();
            btnLuu = new Button();
            label6 = new Label();
            btnSua = new Button();
            label3 = new Label();
            btnXoa = new Button();
            label10 = new Label();
            btnThem = new Button();
            label7 = new Label();
            cboChucVu = new ComboBox();
            txtMaNV = new TextBox();
            cboPhongBan = new ComboBox();
            txtTim = new TextBox();
            dtpNgayVaoLam = new DateTimePicker();
            label8 = new Label();
            dtpNgaySinh = new DateTimePicker();
            txtHoTen = new TextBox();
            txtDienThoai = new TextBox();
            txtGioiTinh = new TextBox();
            txtDiaChi = new TextBox();
            bindingSource1 = new BindingSource(components);
            panel2 = new Panel();
            dataGridView = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            CMND = new DataGridViewTextBoxColumn();
            NgayVaoLam = new DataGridViewTextBoxColumn();
            PhongBan = new DataGridViewTextBoxColumn();
            ChucVu = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(btnTim);
            panel1.Controls.Add(txtCCCD);
            panel1.Controls.Add(btnImport);
            panel1.Controls.Add(picHinhAnh);
            panel1.Controls.Add(btnXuat);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnDoiAnh);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtPath);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cboChucVu);
            panel1.Controls.Add(txtMaNV);
            panel1.Controls.Add(cboPhongBan);
            panel1.Controls.Add(txtTim);
            panel1.Controls.Add(dtpNgayVaoLam);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(dtpNgaySinh);
            panel1.Controls.Add(txtHoTen);
            panel1.Controls.Add(txtDienThoai);
            panel1.Controls.Add(txtGioiTinh);
            panel1.Controls.Add(txtDiaChi);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(914, 272);
            panel1.TabIndex = 1;
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top;
            btnTim.BackColor = Color.FromArgb(224, 224, 224);
            btnTim.Image = Properties.Resources.view_16;
            btnTim.ImageAlign = ContentAlignment.MiddleLeft;
            btnTim.Location = new Point(657, 123);
            btnTim.Margin = new Padding(3, 4, 3, 4);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(89, 31);
            btnTim.TabIndex = 20;
            btnTim.Text = "Tìm kiếm";
            btnTim.TextAlign = ContentAlignment.MiddleRight;
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // txtCCCD
            // 
            txtCCCD.Anchor = AnchorStyles.Top;
            txtCCCD.Location = new Point(507, 124);
            txtCCCD.Margin = new Padding(3, 4, 3, 4);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(114, 27);
            txtCCCD.TabIndex = 13;
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Top;
            btnImport.Image = Properties.Resources.import_33_161;
            btnImport.ImageAlign = ContentAlignment.MiddleLeft;
            btnImport.Location = new Point(744, 215);
            btnImport.Margin = new Padding(3, 4, 3, 4);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(69, 31);
            btnImport.TabIndex = 31;
            btnImport.Text = "Import";
            btnImport.TextAlign = ContentAlignment.MiddleRight;
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Anchor = AnchorStyles.Top;
            picHinhAnh.Location = new Point(17, 31);
            picHinhAnh.Margin = new Padding(3, 4, 3, 4);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(114, 137);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 1;
            picHinhAnh.TabStop = false;
            // 
            // btnXuat
            // 
            btnXuat.Anchor = AnchorStyles.Top;
            btnXuat.Image = Properties.Resources.export_44_16;
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(669, 215);
            btnXuat.Margin = new Padding(3, 4, 3, 4);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(69, 31);
            btnXuat.TabIndex = 30;
            btnXuat.Text = "Export";
            btnXuat.TextAlign = ContentAlignment.MiddleRight;
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(166, 31);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "MaNV";
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Anchor = AnchorStyles.Top;
            btnDoiAnh.Location = new Point(17, 215);
            btnDoiAnh.Margin = new Padding(3, 4, 3, 4);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(114, 31);
            btnDoiAnh.TabIndex = 23;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(166, 79);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 2;
            label4.Text = "Họ tên";
            // 
            // txtPath
            // 
            txtPath.Anchor = AnchorStyles.Top;
            txtPath.Location = new Point(17, 176);
            txtPath.Margin = new Padding(3, 4, 3, 4);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(114, 27);
            txtPath.TabIndex = 22;
            txtPath.TextChanged += txtPath_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(399, 31);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 8;
            label5.Text = "Giới tính";
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.BackColor = SystemColors.ControlLightLight;
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(597, 215);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(65, 31);
            btnThoat.TabIndex = 29;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleRight;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.UseWaitCursor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(166, 183);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 6;
            label2.Text = "SĐT";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(525, 215);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(65, 31);
            btnHuyBo.TabIndex = 28;
            btnHuyBo.Text = "Huỷ ";
            btnHuyBo.TextAlign = ContentAlignment.MiddleRight;
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top;
            label9.AutoSize = true;
            label9.Location = new Point(657, 31);
            label9.Name = "label9";
            label9.Size = new Size(80, 20);
            label9.TabIndex = 16;
            label9.Text = "Phòng ban";
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(453, 215);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(65, 31);
            btnLuu.TabIndex = 27;
            btnLuu.Text = "Lưu";
            btnLuu.TextAlign = ContentAlignment.MiddleRight;
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(399, 79);
            label6.Name = "label6";
            label6.Size = new Size(74, 20);
            label6.TabIndex = 10;
            label6.Text = "Ngày sinh";
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Image = Properties.Resources.edit;
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(381, 215);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(65, 31);
            btnSua.TabIndex = 26;
            btnSua.Text = "Sửa";
            btnSua.TextAlign = ContentAlignment.MiddleRight;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(166, 128);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 4;
            label3.Text = "Địa chỉ";
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(309, 215);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(65, 31);
            btnXoa.TabIndex = 25;
            btnXoa.Text = "Xoá";
            btnXoa.TextAlign = ContentAlignment.MiddleRight;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top;
            label10.AutoSize = true;
            label10.Location = new Point(657, 79);
            label10.Name = "label10";
            label10.Size = new Size(61, 20);
            label10.TabIndex = 18;
            label10.Text = "Chức vụ";
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top;
            btnThem.BackColor = SystemColors.ButtonHighlight;
            btnThem.Image = Properties.Resources.add___Copy;
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(237, 215);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(65, 31);
            btnThem.TabIndex = 24;
            btnThem.Text = "Thêm";
            btnThem.TextAlign = ContentAlignment.MiddleRight;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(399, 176);
            label7.Name = "label7";
            label7.Size = new Size(101, 20);
            label7.TabIndex = 14;
            label7.Text = "Ngày vào làm";
            // 
            // cboChucVu
            // 
            cboChucVu.Anchor = AnchorStyles.Top;
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Location = new Point(770, 75);
            cboChucVu.Margin = new Padding(3, 4, 3, 4);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(114, 28);
            cboChucVu.TabIndex = 19;
            // 
            // txtMaNV
            // 
            txtMaNV.Anchor = AnchorStyles.Top;
            txtMaNV.Location = new Point(237, 27);
            txtMaNV.Margin = new Padding(3, 4, 3, 4);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(114, 27);
            txtMaNV.TabIndex = 1;
            // 
            // cboPhongBan
            // 
            cboPhongBan.Anchor = AnchorStyles.Top;
            cboPhongBan.FormattingEnabled = true;
            cboPhongBan.Location = new Point(770, 27);
            cboPhongBan.Margin = new Padding(3, 4, 3, 4);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(114, 28);
            cboPhongBan.TabIndex = 17;
            // 
            // txtTim
            // 
            txtTim.Anchor = AnchorStyles.Top;
            txtTim.Location = new Point(770, 123);
            txtTim.Margin = new Padding(3, 4, 3, 4);
            txtTim.Name = "txtTim";
            txtTim.Size = new Size(114, 27);
            txtTim.TabIndex = 21;
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.Anchor = AnchorStyles.Top;
            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.Location = new Point(507, 172);
            dtpNgayVaoLam.Margin = new Padding(3, 4, 3, 4);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(114, 27);
            dtpNgayVaoLam.TabIndex = 15;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.AutoSize = true;
            label8.Location = new Point(399, 128);
            label8.Name = "label8";
            label8.Size = new Size(47, 20);
            label8.TabIndex = 12;
            label8.Text = "CCCD";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Anchor = AnchorStyles.Top;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(507, 75);
            dtpNgaySinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(114, 27);
            dtpNgaySinh.TabIndex = 11;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top;
            txtHoTen.Location = new Point(237, 75);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(114, 27);
            txtHoTen.TabIndex = 3;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Anchor = AnchorStyles.Top;
            txtDienThoai.Location = new Point(237, 172);
            txtDienThoai.Margin = new Padding(3, 4, 3, 4);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(114, 27);
            txtDienThoai.TabIndex = 7;
            // 
            // txtGioiTinh
            // 
            txtGioiTinh.Anchor = AnchorStyles.Top;
            txtGioiTinh.Location = new Point(507, 27);
            txtGioiTinh.Margin = new Padding(3, 4, 3, 4);
            txtGioiTinh.Name = "txtGioiTinh";
            txtGioiTinh.Size = new Size(114, 27);
            txtGioiTinh.TabIndex = 9;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Top;
            txtDiaChi.Location = new Point(237, 124);
            txtDiaChi.Margin = new Padding(3, 4, 3, 4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(114, 27);
            txtDiaChi.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 272);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(914, 488);
            panel2.TabIndex = 1;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTen, DiaChi, DienThoai, NgaySinh, GioiTinh, CMND, NgayVaoLam, PhongBan, ChucVu, HinhAnh });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(914, 488);
            dataGridView.TabIndex = 0;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "Id";
            MaNV.HeaderText = "Mã nhân viên";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "SoDienThoai";
            DienThoai.HeaderText = "Số điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            NgaySinh.ReadOnly = true;
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.MinimumWidth = 6;
            GioiTinh.Name = "GioiTinh";
            GioiTinh.ReadOnly = true;
            // 
            // CMND
            // 
            CMND.DataPropertyName = "CMND";
            CMND.HeaderText = "CMND";
            CMND.MinimumWidth = 6;
            CMND.Name = "CMND";
            CMND.ReadOnly = true;
            // 
            // NgayVaoLam
            // 
            NgayVaoLam.DataPropertyName = "NgayVaoLam";
            NgayVaoLam.HeaderText = "Ngày vào làm";
            NgayVaoLam.MinimumWidth = 6;
            NgayVaoLam.Name = "NgayVaoLam";
            NgayVaoLam.ReadOnly = true;
            // 
            // PhongBan
            // 
            PhongBan.DataPropertyName = "PhongBan";
            PhongBan.HeaderText = "Phòng ban";
            PhongBan.MinimumWidth = 6;
            PhongBan.Name = "PhongBan";
            PhongBan.ReadOnly = true;
            // 
            // ChucVu
            // 
            ChucVu.DataPropertyName = "ChucVu";
            ChucVu.HeaderText = "Chức vụ ";
            ChucVu.MinimumWidth = 6;
            ChucVu.Name = "ChucVu";
            ChucVu.ReadOnly = true;
            // 
            // HinhAnh
            // 
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.ReadOnly = true;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(914, 760);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNhanVien";
            Load += frmNhanVien_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox picHinhAnh;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaNV;
        private TextBox txtHoTen;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtGioiTinh;
        private TextBox textBox6;
        private TextBox txtCCCD;
        private TextBox textBox8;
        private Label label9;
        private Label label10;
        private DateTimePicker dtpNgaySinh;
        private DateTimePicker dtpNgayVaoLam;
        private ComboBox cboPhongBan;
        private ComboBox cboChucVu;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuyBo;
        private Button btnThoat;
        private TextBox txtPath;
        private Button btnDoiAnh;
        private Button btnXuat;
        private Button btnTim;
        private TextBox txtTim;
        private BindingSource bindingSource1;
        private Button btnImport;
        private Panel panel2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn CMND;
        private DataGridViewTextBoxColumn NgayVaoLam;
        private DataGridViewTextBoxColumn PhongBan;
        private DataGridViewTextBoxColumn ChucVu;
        private DataGridViewImageColumn HinhAnh;
    }
}