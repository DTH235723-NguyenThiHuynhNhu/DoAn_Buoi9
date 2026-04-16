namespace QuanLyNhanSu.Forms
{
    partial class frmPhuCapNhanVien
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
            txtTimKiem = new TextBox();
            dtpNgapApDung = new DateTimePicker();
            btnTim = new Button();
            label1 = new Label();
            btnImport = new Button();
            label3 = new Label();
            txtMucPhuCap = new TextBox();
            label5 = new Label();
            txtTenPhuCap = new TextBox();
            label7 = new Label();
            txtHoTen = new TextBox();
            txtMaPhuCapNhanVien = new TextBox();
            dtpThangNam = new DateTimePicker();
            label2 = new Label();
            label4 = new Label();
            cboMaPhuCap = new ComboBox();
            label6 = new Label();
            cboMaNhanVien = new ComboBox();
            btnXoa = new Button();
            btnThoat = new Button();
            btnAdd = new Button();
            btnHuyBo = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnXuat = new Button();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            MaPhuCapNhanVien = new DataGridViewTextBoxColumn();
            MaPhuCap = new DataGridViewTextBoxColumn();
            MaNhanVien = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            TenPhuCap = new DataGridViewTextBoxColumn();
            MucPhuCap = new DataGridViewTextBoxColumn();
            NgayApDung = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(dtpNgapApDung);
            panel1.Controls.Add(btnTim);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnImport);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtMucPhuCap);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtTenPhuCap);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtHoTen);
            panel1.Controls.Add(txtMaPhuCapNhanVien);
            panel1.Controls.Add(dtpThangNam);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cboMaPhuCap);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(cboMaNhanVien);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnXuat);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(823, 293);
            panel1.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top;
            txtTimKiem.Location = new Point(400, 224);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(99, 27);
            txtTimKiem.TabIndex = 15;
            // 
            // dtpNgapApDung
            // 
            dtpNgapApDung.Anchor = AnchorStyles.Top;
            dtpNgapApDung.CustomFormat = "dd/MM/yyyy";
            dtpNgapApDung.Format = DateTimePickerFormat.Custom;
            dtpNgapApDung.Location = new Point(417, 168);
            dtpNgapApDung.Margin = new Padding(3, 4, 3, 4);
            dtpNgapApDung.Name = "dtpNgapApDung";
            dtpNgapApDung.Size = new Size(138, 27);
            dtpNgapApDung.TabIndex = 13;
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top;
            btnTim.Location = new Point(308, 221);
            btnTim.Margin = new Padding(3, 4, 3, 4);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(86, 31);
            btnTim.TabIndex = 14;
            btnTim.Text = "Tìm Kiếm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(26, 45);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã nhân viên";
            // 
            // btnImport
            // 
            btnImport.Anchor = AnchorStyles.Top;
            btnImport.Location = new Point(589, 220);
            btnImport.Margin = new Padding(3, 4, 3, 4);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(86, 31);
            btnImport.TabIndex = 23;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btmImport_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(26, 108);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 2;
            label3.Text = "Mã phụ cấp";
            // 
            // txtMucPhuCap
            // 
            txtMucPhuCap.Anchor = AnchorStyles.Top;
            txtMucPhuCap.Location = new Point(134, 168);
            txtMucPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtMucPhuCap.Name = "txtMucPhuCap";
            txtMucPhuCap.Size = new Size(138, 27);
            txtMucPhuCap.TabIndex = 5;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Location = new Point(26, 168);
            label5.Name = "label5";
            label5.Size = new Size(95, 20);
            label5.TabIndex = 4;
            label5.Text = "Mức phụ cấp";
            // 
            // txtTenPhuCap
            // 
            txtTenPhuCap.Anchor = AnchorStyles.Top;
            txtTenPhuCap.Location = new Point(417, 109);
            txtTenPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtTenPhuCap.Name = "txtTenPhuCap";
            txtTenPhuCap.Size = new Size(138, 27);
            txtTenPhuCap.TabIndex = 11;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(26, 225);
            label7.Name = "label7";
            label7.Size = new Size(154, 20);
            label7.TabIndex = 6;
            label7.Text = "Mã phụ cấp nhân viên";
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top;
            txtHoTen.Location = new Point(417, 41);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(138, 27);
            txtHoTen.TabIndex = 9;
            // 
            // txtMaPhuCapNhanVien
            // 
            txtMaPhuCapNhanVien.Anchor = AnchorStyles.Top;
            txtMaPhuCapNhanVien.Location = new Point(197, 221);
            txtMaPhuCapNhanVien.Margin = new Padding(3, 4, 3, 4);
            txtMaPhuCapNhanVien.Name = "txtMaPhuCapNhanVien";
            txtMaPhuCapNhanVien.Size = new Size(75, 27);
            txtMaPhuCapNhanVien.TabIndex = 7;
            // 
            // dtpThangNam
            // 
            dtpThangNam.Anchor = AnchorStyles.Top;
            dtpThangNam.CustomFormat = "MM/yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(505, 224);
            dtpThangNam.Margin = new Padding(3, 4, 3, 4);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Size = new Size(76, 27);
            dtpThangNam.TabIndex = 16;
            dtpThangNam.ValueChanged += dtpThangNam_ValueChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(311, 45);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 8;
            label2.Text = "Họ và tên";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(311, 108);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 10;
            label4.Text = "Tên phụ cấp";
            // 
            // cboMaPhuCap
            // 
            cboMaPhuCap.Anchor = AnchorStyles.Top;
            cboMaPhuCap.FormattingEnabled = true;
            cboMaPhuCap.Location = new Point(134, 105);
            cboMaPhuCap.Margin = new Padding(3, 4, 3, 4);
            cboMaPhuCap.Name = "cboMaPhuCap";
            cboMaPhuCap.Size = new Size(138, 28);
            cboMaPhuCap.TabIndex = 3;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(311, 168);
            label6.Name = "label6";
            label6.Size = new Size(103, 20);
            label6.TabIndex = 12;
            label6.Text = "Ngày áp dụng";
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.Anchor = AnchorStyles.Top;
            cboMaNhanVien.FormattingEnabled = true;
            cboMaNhanVien.Location = new Point(134, 41);
            cboMaNhanVien.Margin = new Padding(3, 4, 3, 4);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(138, 28);
            cboMaNhanVien.TabIndex = 1;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(589, 105);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 31);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(703, 165);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(86, 31);
            btnThoat.TabIndex = 22;
            btnThoat.Text = "Thoát";
            btnThoat.UseWaitCursor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top;
            btnAdd.Image = Properties.Resources.add___Copy;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(589, 41);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(86, 31);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(703, 104);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(86, 31);
            btnHuyBo.TabIndex = 20;
            btnHuyBo.Text = "Huỷ ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Image = Properties.Resources.edit;
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(589, 165);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(86, 31);
            btnSua.TabIndex = 21;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(703, 41);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 31);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXuat
            // 
            btnXuat.Anchor = AnchorStyles.Top;
            btnXuat.Location = new Point(703, 220);
            btnXuat.Margin = new Padding(3, 4, 3, 4);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(86, 31);
            btnXuat.TabIndex = 24;
            btnXuat.Text = "Export";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 293);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(823, 439);
            panel2.TabIndex = 1;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { MaPhuCapNhanVien, MaPhuCap, MaNhanVien, HoTen, TenPhuCap, MucPhuCap, NgayApDung });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(823, 439);
            dataGridView.TabIndex = 0;
            // 
            // MaPhuCapNhanVien
            // 
            MaPhuCapNhanVien.DataPropertyName = "Id";
            MaPhuCapNhanVien.HeaderText = "Mã phụ cấp nhân viên";
            MaPhuCapNhanVien.MinimumWidth = 6;
            MaPhuCapNhanVien.Name = "MaPhuCapNhanVien";
            MaPhuCapNhanVien.ReadOnly = true;
            // 
            // MaPhuCap
            // 
            MaPhuCap.DataPropertyName = "MaPhuCap";
            MaPhuCap.HeaderText = "Mã phụ cấp";
            MaPhuCap.MinimumWidth = 6;
            MaPhuCap.Name = "MaPhuCap";
            MaPhuCap.ReadOnly = true;
            // 
            // MaNhanVien
            // 
            MaNhanVien.DataPropertyName = "MaNV";
            MaNhanVien.HeaderText = "Mã nhân viên";
            MaNhanVien.MinimumWidth = 6;
            MaNhanVien.Name = "MaNhanVien";
            MaNhanVien.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // TenPhuCap
            // 
            TenPhuCap.DataPropertyName = "TenPhuCap";
            TenPhuCap.HeaderText = "Tên phụ cấp";
            TenPhuCap.MinimumWidth = 6;
            TenPhuCap.Name = "TenPhuCap";
            TenPhuCap.ReadOnly = true;
            // 
            // MucPhuCap
            // 
            MucPhuCap.DataPropertyName = "MucPhuCap";
            MucPhuCap.HeaderText = "Mức phụ cấp";
            MucPhuCap.MinimumWidth = 6;
            MucPhuCap.Name = "MucPhuCap";
            MucPhuCap.ReadOnly = true;
            // 
            // NgayApDung
            // 
            NgayApDung.DataPropertyName = "NgayApDung";
            NgayApDung.HeaderText = "Ngày áp dụng";
            NgayApDung.MinimumWidth = 6;
            NgayApDung.Name = "NgayApDung";
            NgayApDung.ReadOnly = true;
            // 
            // frmPhuCapNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(823, 732);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPhuCapNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmPhuCapNhanVien";
            Load += frmPhuCapNhanVien_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnXuat;
        private Label label7;
        private TextBox txtMaPhuCapNhanVien;
        private ComboBox cboMaNhanVien;
        private ComboBox cboMaPhuCap;
        private DateTimePicker dtpNgapApDung;
        private TextBox txtHoTen;
        private TextBox txtTenPhuCap;
        private TextBox txtMucPhuCap;
        private Button btnAdd;
        private Button btnImport;
        private Button btnTim;
        private TextBox txtTimKiem;
        private DateTimePicker dtpThangNam;
        private Panel panel2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn MaPhuCapNhanVien;
        private DataGridViewTextBoxColumn MaPhuCap;
        private DataGridViewTextBoxColumn MaNhanVien;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn TenPhuCap;
        private DataGridViewTextBoxColumn MucPhuCap;
        private DataGridViewTextBoxColumn NgayApDung;
    }
}