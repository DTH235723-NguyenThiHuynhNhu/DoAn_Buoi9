namespace QuanLyNhanSu.Forms
{
    partial class frmBangLuong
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
            panel1 = new Panel();
            cboMaNhanVien = new ComboBox();
            dtpChonThangNam = new DateTimePicker();
            txtHeSoLuong = new TextBox();
            dtpThoiGian = new DateTimePicker();
            label1 = new Label();
            btnThoat = new Button();
            label2 = new Label();
            btnHuyBo = new Button();
            label6 = new Label();
            btnLuu = new Button();
            label3 = new Label();
            btnLoc = new Button();
            label7 = new Label();
            btnSua = new Button();
            label4 = new Label();
            btnXoa = new Button();
            label8 = new Label();
            btnThem = new Button();
            label5 = new Label();
            txtTienBaoHiem = new TextBox();
            txtMaLuong = new TextBox();
            txtTongLuong = new TextBox();
            label11 = new Label();
            txtSoNgayCong = new TextBox();
            label12 = new Label();
            txtTongPhuCap = new TextBox();
            txtLuongCoBan = new TextBox();
            txtHoten = new TextBox();
            dataGridView = new DataGridView();
            Maluon = new DataGridViewTextBoxColumn();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            ThoiGian = new DataGridViewTextBoxColumn();
            LuongCoBan = new DataGridViewTextBoxColumn();
            HeSoLuong = new DataGridViewTextBoxColumn();
            TongPhuCap = new DataGridViewTextBoxColumn();
            TienbaoHiem = new DataGridViewTextBoxColumn();
            SoNgayCong = new DataGridViewTextBoxColumn();
            TongLuong = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(cboMaNhanVien);
            panel1.Controls.Add(dtpChonThangNam);
            panel1.Controls.Add(txtHeSoLuong);
            panel1.Controls.Add(dtpThoiGian);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnLoc);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtTienBaoHiem);
            panel1.Controls.Add(txtMaLuong);
            panel1.Controls.Add(txtTongLuong);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(txtSoNgayCong);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(txtTongPhuCap);
            panel1.Controls.Add(txtLuongCoBan);
            panel1.Controls.Add(txtHoten);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(925, 232);
            panel1.TabIndex = 0;
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.Anchor = AnchorStyles.Top;
            cboMaNhanVien.Location = new Point(122, 49);
            cboMaNhanVien.Margin = new Padding(3, 4, 3, 4);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(125, 28);
            cboMaNhanVien.TabIndex = 0;
            // 
            // dtpChonThangNam
            // 
            dtpChonThangNam.Anchor = AnchorStyles.Top;
            dtpChonThangNam.CustomFormat = "MM/yyyy";
            dtpChonThangNam.Format = DateTimePickerFormat.Custom;
            dtpChonThangNam.Location = new Point(599, 17);
            dtpChonThangNam.Margin = new Padding(3, 4, 3, 4);
            dtpChonThangNam.Name = "dtpChonThangNam";
            dtpChonThangNam.Size = new Size(125, 27);
            dtpChonThangNam.TabIndex = 35;
            // 
            // txtHeSoLuong
            // 
            txtHeSoLuong.Anchor = AnchorStyles.Top;
            txtHeSoLuong.Location = new Point(410, 55);
            txtHeSoLuong.Margin = new Padding(3, 4, 3, 4);
            txtHeSoLuong.Name = "txtHeSoLuong";
            txtHeSoLuong.Size = new Size(125, 27);
            txtHeSoLuong.TabIndex = 3;
            // 
            // dtpThoiGian
            // 
            dtpThoiGian.Anchor = AnchorStyles.Top;
            dtpThoiGian.CustomFormat = "MM/yyyy";
            dtpThoiGian.Format = DateTimePickerFormat.Custom;
            dtpThoiGian.Location = new Point(122, 133);
            dtpThoiGian.Margin = new Padding(3, 4, 3, 4);
            dtpThoiGian.Name = "dtpThoiGian";
            dtpThoiGian.Size = new Size(125, 27);
            dtpThoiGian.TabIndex = 35;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(15, 13);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã lương";
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.Image = Properties.Resources.exit11;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(830, 172);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(86, 31);
            btnThoat.TabIndex = 14;
            btnThoat.Text = "Thoát";
            btnThoat.UseWaitCursor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(15, 53);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 2;
            label2.Text = "Mã nhân viên";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(824, 93);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(86, 31);
            btnHuyBo.TabIndex = 15;
            btnHuyBo.Text = "Huỷ ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(303, 20);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 1;
            label6.Text = "Lương cơ bản";
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(824, 15);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 31);
            btnLuu.TabIndex = 16;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(15, 93);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 2;
            label3.Text = "Họ và tên";
            // 
            // btnLoc
            // 
            btnLoc.Anchor = AnchorStyles.Top;
            btnLoc.Location = new Point(599, 56);
            btnLoc.Margin = new Padding(3, 4, 3, 4);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(86, 31);
            btnLoc.TabIndex = 17;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(303, 60);
            label7.Name = "label7";
            label7.Size = new Size(90, 20);
            label7.TabIndex = 2;
            label7.Text = "Hệ sô lương";
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Image = Properties.Resources.edit;
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(731, 172);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 31);
            btnSua.TabIndex = 17;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(15, 135);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 2;
            label4.Text = "Thời gian";
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(731, 92);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 31);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.AutoSize = true;
            label8.Location = new Point(303, 100);
            label8.Name = "label8";
            label8.Size = new Size(100, 20);
            label8.TabIndex = 2;
            label8.Text = "Tổng phụ cấp";
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top;
            btnThem.Image = Properties.Resources.add___Copy;
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(731, 17);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 31);
            btnThem.TabIndex = 19;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(303, 141);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 2;
            label5.Text = "Số ngày công";
            // 
            // txtTienBaoHiem
            // 
            txtTienBaoHiem.Anchor = AnchorStyles.Top;
            txtTienBaoHiem.Location = new Point(122, 176);
            txtTienBaoHiem.Margin = new Padding(3, 4, 3, 4);
            txtTienBaoHiem.Name = "txtTienBaoHiem";
            txtTienBaoHiem.Size = new Size(125, 27);
            txtTienBaoHiem.TabIndex = 3;
            // 
            // txtMaLuong
            // 
            txtMaLuong.Anchor = AnchorStyles.Top;
            txtMaLuong.Location = new Point(122, 9);
            txtMaLuong.Margin = new Padding(3, 4, 3, 4);
            txtMaLuong.Name = "txtMaLuong";
            txtMaLuong.Size = new Size(125, 27);
            txtMaLuong.TabIndex = 3;
            // 
            // txtTongLuong
            // 
            txtTongLuong.Anchor = AnchorStyles.Top;
            txtTongLuong.Location = new Point(410, 176);
            txtTongLuong.Margin = new Padding(3, 4, 3, 4);
            txtTongLuong.Name = "txtTongLuong";
            txtTongLuong.Size = new Size(125, 27);
            txtTongLuong.TabIndex = 3;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top;
            label11.AutoSize = true;
            label11.Location = new Point(303, 176);
            label11.Name = "label11";
            label11.Size = new Size(86, 20);
            label11.TabIndex = 2;
            label11.Text = "Tổng lương";
            // 
            // txtSoNgayCong
            // 
            txtSoNgayCong.Anchor = AnchorStyles.Top;
            txtSoNgayCong.Location = new Point(410, 137);
            txtSoNgayCong.Margin = new Padding(3, 4, 3, 4);
            txtSoNgayCong.Name = "txtSoNgayCong";
            txtSoNgayCong.Size = new Size(125, 27);
            txtSoNgayCong.TabIndex = 3;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top;
            label12.AutoSize = true;
            label12.Location = new Point(15, 176);
            label12.Name = "label12";
            label12.Size = new Size(109, 20);
            label12.TabIndex = 2;
            label12.Text = "Tông bảo hiểm";
            // 
            // txtTongPhuCap
            // 
            txtTongPhuCap.Anchor = AnchorStyles.Top;
            txtTongPhuCap.Location = new Point(410, 93);
            txtTongPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtTongPhuCap.Name = "txtTongPhuCap";
            txtTongPhuCap.Size = new Size(125, 27);
            txtTongPhuCap.TabIndex = 3;
            // 
            // txtLuongCoBan
            // 
            txtLuongCoBan.Anchor = AnchorStyles.Top;
            txtLuongCoBan.Location = new Point(410, 16);
            txtLuongCoBan.Margin = new Padding(3, 4, 3, 4);
            txtLuongCoBan.Name = "txtLuongCoBan";
            txtLuongCoBan.Size = new Size(125, 27);
            txtLuongCoBan.TabIndex = 3;
            // 
            // txtHoten
            // 
            txtHoten.Anchor = AnchorStyles.Top;
            txtHoten.Location = new Point(122, 87);
            txtHoten.Margin = new Padding(3, 4, 3, 4);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(125, 27);
            txtHoten.TabIndex = 3;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { Maluon, MaNV, HoTen, ThoiGian, LuongCoBan, HeSoLuong, TongPhuCap, TienbaoHiem, SoNgayCong, TongLuong });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(925, 489);
            dataGridView.TabIndex = 0;
            // 
            // Maluon
            // 
            Maluon.DataPropertyName = "Id";
            Maluon.HeaderText = "Mã lương";
            Maluon.MinimumWidth = 6;
            Maluon.Name = "Maluon";
            Maluon.ReadOnly = true;
            // 
            // MaNV
            // 
            MaNV.DataPropertyName = "NhanVienId";
            MaNV.HeaderText = "Mã  nhân viên";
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
            // ThoiGian
            // 
            ThoiGian.DataPropertyName = "ThoiGian";
            ThoiGian.HeaderText = "Thời gian";
            ThoiGian.MinimumWidth = 6;
            ThoiGian.Name = "ThoiGian";
            ThoiGian.ReadOnly = true;
            // 
            // LuongCoBan
            // 
            LuongCoBan.DataPropertyName = "LuongCoBan";
            LuongCoBan.HeaderText = "Lương cơ bản";
            LuongCoBan.MinimumWidth = 6;
            LuongCoBan.Name = "LuongCoBan";
            LuongCoBan.ReadOnly = true;
            // 
            // HeSoLuong
            // 
            HeSoLuong.DataPropertyName = "HeSoLuong";
            HeSoLuong.HeaderText = "Hệ số lương";
            HeSoLuong.MinimumWidth = 6;
            HeSoLuong.Name = "HeSoLuong";
            HeSoLuong.ReadOnly = true;
            // 
            // TongPhuCap
            // 
            TongPhuCap.DataPropertyName = "TongPhuCap";
            TongPhuCap.HeaderText = "Tổng phụ cấp";
            TongPhuCap.MinimumWidth = 6;
            TongPhuCap.Name = "TongPhuCap";
            TongPhuCap.ReadOnly = true;
            // 
            // TienbaoHiem
            // 
            TienbaoHiem.DataPropertyName = "TienbaoHiem";
            TienbaoHiem.HeaderText = "Tiền bảo hiểm";
            TienbaoHiem.MinimumWidth = 6;
            TienbaoHiem.Name = "TienbaoHiem";
            TienbaoHiem.ReadOnly = true;
            // 
            // SoNgayCong
            // 
            SoNgayCong.DataPropertyName = "SoNgayCong";
            SoNgayCong.HeaderText = "Số ngàycông";
            SoNgayCong.MinimumWidth = 6;
            SoNgayCong.Name = "SoNgayCong";
            SoNgayCong.ReadOnly = true;
            // 
            // TongLuong
            // 
            TongLuong.DataPropertyName = "TongLuong";
            TongLuong.HeaderText = "Tổng lương";
            TongLuong.MinimumWidth = 6;
            TongLuong.Name = "TongLuong";
            TongLuong.ReadOnly = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 232);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(925, 489);
            panel2.TabIndex = 1;
            // 
            // frmBangLuong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(925, 721);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmBangLuong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBangLuong";
            Load += frmBangLuong_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaLuong;
        private TextBox txtHoten;
        private TextBox txtSoNgayCong;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtLuongCoBan;
        private TextBox txtHeSoLuong;
        private TextBox txtTongPhuCap;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private Label label11;
        private TextBox txtTongLuong;
        private DataGridView dataGridView;
        private DateTimePicker dtpThoiGian;
        private Label label12;
        private TextBox txtTienBaoHiem;
        private DateTimePicker dtpChonThangNam;
        private Button btnLoc;
        private ComboBox cboMaNhanVien;
        private DataGridViewTextBoxColumn Maluon;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn ThoiGian;
        private DataGridViewTextBoxColumn LuongCoBan;
        private DataGridViewTextBoxColumn HeSoLuong;
        private DataGridViewTextBoxColumn TongPhuCap;
        private DataGridViewTextBoxColumn TienbaoHiem;
        private DataGridViewTextBoxColumn SoNgayCong;
        private DataGridViewTextBoxColumn TongLuong;
        private Panel panel2;
    }
}