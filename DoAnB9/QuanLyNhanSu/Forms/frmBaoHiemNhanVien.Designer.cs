namespace QuanLyNhanSu.Forms
{
    partial class frmBaoHiemNhanVien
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
            txtTyLeTrich = new TextBox();
            txtTenBaoHiem = new TextBox();
            txtHoTen = new TextBox();
            dtpNgapApDung = new DateTimePicker();
            cboMaBaoHiem = new ComboBox();
            cboMaNhanVien = new ComboBox();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXuat = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnXoa = new Button();
            label6 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            txtMaBaoHiemNhanVien = new TextBox();
            label7 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            txtTuKhoa = new TextBox();
            btnTim = new Button();
            dtpNgapHetHan = new DateTimePicker();
            btnImport = new Button();
            label8 = new Label();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // txtTyLeTrich
            // 
            txtTyLeTrich.Anchor = AnchorStyles.Top;
            txtTyLeTrich.Location = new Point(138, 145);
            txtTyLeTrich.Margin = new Padding(3, 4, 3, 4);
            txtTyLeTrich.Name = "txtTyLeTrich";
            txtTyLeTrich.Size = new Size(138, 27);
            txtTyLeTrich.TabIndex = 5;
            // 
            // txtTenBaoHiem
            // 
            txtTenBaoHiem.Anchor = AnchorStyles.Top;
            txtTenBaoHiem.Location = new Point(507, 81);
            txtTenBaoHiem.Margin = new Padding(3, 4, 3, 4);
            txtTenBaoHiem.Name = "txtTenBaoHiem";
            txtTenBaoHiem.Size = new Size(138, 27);
            txtTenBaoHiem.TabIndex = 11;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top;
            txtHoTen.Location = new Point(507, 13);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(138, 27);
            txtHoTen.TabIndex = 9;
            // 
            // dtpNgapApDung
            // 
            dtpNgapApDung.Anchor = AnchorStyles.Top;
            dtpNgapApDung.CustomFormat = "dd/MM/yyyy";
            dtpNgapApDung.Format = DateTimePickerFormat.Custom;
            dtpNgapApDung.Location = new Point(507, 140);
            dtpNgapApDung.Margin = new Padding(3, 4, 3, 4);
            dtpNgapApDung.Name = "dtpNgapApDung";
            dtpNgapApDung.Size = new Size(138, 27);
            dtpNgapApDung.TabIndex = 13;
            // 
            // cboMaBaoHiem
            // 
            cboMaBaoHiem.Anchor = AnchorStyles.Top;
            cboMaBaoHiem.FormattingEnabled = true;
            cboMaBaoHiem.Location = new Point(138, 83);
            cboMaBaoHiem.Margin = new Padding(3, 4, 3, 4);
            cboMaBaoHiem.Name = "cboMaBaoHiem";
            cboMaBaoHiem.Size = new Size(138, 28);
            cboMaBaoHiem.TabIndex = 3;
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.Anchor = AnchorStyles.Top;
            cboMaNhanVien.FormattingEnabled = true;
            cboMaNhanVien.Location = new Point(138, 19);
            cboMaNhanVien.Margin = new Padding(3, 4, 3, 4);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(138, 28);
            cboMaNhanVien.TabIndex = 1;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(696, 191);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(86, 31);
            btnThoat.TabIndex = 22;
            btnThoat.Text = "Thoát";
            btnThoat.UseWaitCursor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(810, 81);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(86, 31);
            btnHuyBo.TabIndex = 19;
            btnHuyBo.Text = "Huỷ ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(810, 19);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 31);
            btnLuu.TabIndex = 17;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXuat
            // 
            btnXuat.Anchor = AnchorStyles.Top;
            btnXuat.Image = Properties.Resources.export_44_16;
            btnXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnXuat.Location = new Point(810, 140);
            btnXuat.Margin = new Padding(3, 4, 3, 4);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(86, 31);
            btnXuat.TabIndex = 21;
            btnXuat.Text = "Export";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Image = Properties.Resources.edit;
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(696, 143);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 31);
            btnSua.TabIndex = 20;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top;
            btnThem.Image = Properties.Resources.add___Copy;
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(696, 19);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(86, 31);
            btnThem.TabIndex = 16;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(696, 83);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 31);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(401, 140);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 12;
            label6.Text = "Ngày áp dụng";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(401, 80);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 10;
            label4.Text = "Tên bảo hiểm";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(401, 17);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 8;
            label2.Text = "Họ và tên";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(31, 85);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 2;
            label3.Text = "Mã bảo hiểm";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(31, 23);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã nhân viên";
            // 
            // txtMaBaoHiemNhanVien
            // 
            txtMaBaoHiemNhanVien.Anchor = AnchorStyles.Top;
            txtMaBaoHiemNhanVien.Location = new Point(201, 199);
            txtMaBaoHiemNhanVien.Margin = new Padding(3, 4, 3, 4);
            txtMaBaoHiemNhanVien.Name = "txtMaBaoHiemNhanVien";
            txtMaBaoHiemNhanVien.Size = new Size(139, 27);
            txtMaBaoHiemNhanVien.TabIndex = 7;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(31, 209);
            label7.Name = "label7";
            label7.Size = new Size(164, 20);
            label7.TabIndex = 6;
            label7.Text = "Mã bảo hiểm nhân viên";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(31, 145);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 4;
            label5.Text = "Tỷ lệ trích";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtTuKhoa);
            panel1.Controls.Add(txtTenBaoHiem);
            panel1.Controls.Add(btnTim);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtTyLeTrich);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtMaBaoHiemNhanVien);
            panel1.Controls.Add(txtHoTen);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dtpNgapHetHan);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(dtpNgapApDung);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cboMaBaoHiem);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cboMaNhanVien);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnImport);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnXuat);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(914, 292);
            panel1.TabIndex = 0;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(810, 237);
            txtTuKhoa.Margin = new Padding(3, 4, 3, 4);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(85, 27);
            txtTuKhoa.TabIndex = 25;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(696, 237);
            btnTim.Margin = new Padding(3, 4, 3, 4);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(86, 31);
            btnTim.TabIndex = 24;
            btnTim.Text = "Tìm kiếm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // dtpNgapHetHan
            // 
            dtpNgapHetHan.Anchor = AnchorStyles.Top;
            dtpNgapHetHan.CustomFormat = "dd/MM/yyyy";
            dtpNgapHetHan.Format = DateTimePickerFormat.Custom;
            dtpNgapHetHan.Location = new Point(507, 195);
            dtpNgapHetHan.Margin = new Padding(3, 4, 3, 4);
            dtpNgapHetHan.Name = "dtpNgapHetHan";
            dtpNgapHetHan.Size = new Size(138, 27);
            dtpNgapHetHan.TabIndex = 15;
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Top;
            btnImport.Image = Properties.Resources.import_33_16;
            btnImport.ImageAlign = ContentAlignment.MiddleLeft;
            btnImport.Location = new Point(810, 191);
            btnImport.Margin = new Padding(3, 4, 3, 4);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(86, 31);
            btnImport.TabIndex = 23;
            btnImport.Text = "Import";
            btnImport.UseWaitCursor = true;
            btnImport.Click += btnImport_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.AutoSize = true;
            label8.Location = new Point(401, 201);
            label8.Name = "label8";
            label8.Size = new Size(97, 20);
            label8.TabIndex = 14;
            label8.Text = "Ngày hết hạn";
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 292);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(914, 308);
            panel2.TabIndex = 24;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(914, 308);
            dataGridView.TabIndex = 0;
            // 
            // frmBaoHiemNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(914, 600);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmBaoHiemNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBaoHiemNhanVien";
            Load += frmBaoHiemNhanVien_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtTyLeTrich;
        private TextBox txtTenBaoHiem;
        private TextBox txtHoTen;
        private DateTimePicker dtpNgapApDung;
        private ComboBox cboMaBaoHiem;
        private ComboBox cboMaNhanVien;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXuat;
        private Button btnSua;
        private Button btnThem;
        private Button btnXoa;
        private Label label6;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label label1;
        private TextBox txtMaBaoHiemNhanVien;
        private Label label7;
        private Label label5;
        private Panel panel1;
        private Label label8;
        private DateTimePicker dtpNgapHetHan;
        private Button btnImport;
        private Button btnTim;
        private TextBox txtTuKhoa;
        private Panel panel2;
        private DataGridView dataGridView;
    }
}