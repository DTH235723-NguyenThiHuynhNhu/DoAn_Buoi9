namespace QuanLyNhanSu.Forms
{
    partial class frmBangChamCong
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
            btnLuu = new Button();
            btnCapNhat = new Button();
            txtHoTen = new TextBox();
            txtMaChamCong = new TextBox();
            cboMaNhanVien = new ComboBox();
            label11 = new Label();
            label7 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            txtSoNgayCong = new TextBox();
            txtCoPhep = new TextBox();
            txtKhongPhep = new TextBox();
            btnXoa = new Button();
            btnThoat = new Button();
            dtpXemThangNam = new DateTimePicker();
            label4 = new Label();
            panel2 = new Panel();
            panel1 = new Panel();
            dataGridView = new DataGridView();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(484, 9);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(86, 31);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Anchor = AnchorStyles.Top;
            btnCapNhat.Image = Properties.Resources.update_12_16;
            btnCapNhat.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhat.Location = new Point(335, 7);
            btnCapNhat.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(86, 31);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.TextAlign = ContentAlignment.MiddleRight;
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top;
            txtHoTen.Location = new Point(152, 118);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(138, 27);
            txtHoTen.TabIndex = 26;
            // 
            // txtMaChamCong
            // 
            txtMaChamCong.Anchor = AnchorStyles.Top;
            txtMaChamCong.Location = new Point(152, 9);
            txtMaChamCong.Margin = new Padding(3, 4, 3, 4);
            txtMaChamCong.Name = "txtMaChamCong";
            txtMaChamCong.Size = new Size(138, 27);
            txtMaChamCong.TabIndex = 0;
            // 
            // cboMaNhanVien
            // 
            cboMaNhanVien.Anchor = AnchorStyles.Top;
            cboMaNhanVien.FormattingEnabled = true;
            cboMaNhanVien.Location = new Point(152, 61);
            cboMaNhanVien.Margin = new Padding(3, 4, 3, 4);
            cboMaNhanVien.Name = "cboMaNhanVien";
            cboMaNhanVien.Size = new Size(138, 28);
            cboMaNhanVien.TabIndex = 1;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top;
            label11.AutoSize = true;
            label11.Location = new Point(36, 16);
            label11.Name = "label11";
            label11.Size = new Size(107, 20);
            label11.TabIndex = 17;
            label11.Text = "Mã chấm công";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Location = new Point(401, 118);
            label7.Name = "label7";
            label7.Size = new Size(153, 20);
            label7.TabIndex = 15;
            label7.Text = "Số ngày nghỉ có phép";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Location = new Point(401, 68);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 13;
            label6.Text = "Số ngày công";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(36, 118);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 12;
            label2.Text = "Họ và tên";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(36, 68);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 11;
            label1.Text = "Mã nhân viên";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(401, 172);
            label3.Name = "label3";
            label3.Size = new Size(178, 20);
            label3.TabIndex = 15;
            label3.Text = "Số ngày nghỉ không phép";
            // 
            // txtSoNgayCong
            // 
            txtSoNgayCong.Anchor = AnchorStyles.Top;
            txtSoNgayCong.Location = new Point(638, 61);
            txtSoNgayCong.Margin = new Padding(3, 4, 3, 4);
            txtSoNgayCong.Name = "txtSoNgayCong";
            txtSoNgayCong.Size = new Size(138, 27);
            txtSoNgayCong.TabIndex = 29;
            // 
            // txtCoPhep
            // 
            txtCoPhep.Anchor = AnchorStyles.Top;
            txtCoPhep.Location = new Point(638, 115);
            txtCoPhep.Margin = new Padding(3, 4, 3, 4);
            txtCoPhep.Name = "txtCoPhep";
            txtCoPhep.Size = new Size(138, 27);
            txtCoPhep.TabIndex = 29;
            // 
            // txtKhongPhep
            // 
            txtKhongPhep.Anchor = AnchorStyles.Top;
            txtKhongPhep.Location = new Point(638, 172);
            txtKhongPhep.Margin = new Padding(3, 4, 3, 4);
            txtKhongPhep.Name = "txtKhongPhep";
            txtKhongPhep.Size = new Size(138, 27);
            txtKhongPhep.TabIndex = 29;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(638, 9);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(86, 31);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(782, 9);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(86, 31);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // dtpXemThangNam
            // 
            dtpXemThangNam.Anchor = AnchorStyles.Top;
            dtpXemThangNam.CustomFormat = "MM/yyyy";
            dtpXemThangNam.Format = DateTimePickerFormat.Custom;
            dtpXemThangNam.Location = new Point(152, 169);
            dtpXemThangNam.Margin = new Padding(3, 4, 3, 4);
            dtpXemThangNam.Name = "dtpXemThangNam";
            dtpXemThangNam.ShowUpDown = true;
            dtpXemThangNam.Size = new Size(138, 27);
            dtpXemThangNam.TabIndex = 3;
            dtpXemThangNam.ValueChanged += dtpXemThangNam_ValueChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(36, 172);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 12;
            label4.Text = "Xem tháng";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Info;
            panel2.Controls.Add(txtKhongPhep);
            panel2.Controls.Add(dtpXemThangNam);
            panel2.Controls.Add(txtCoPhep);
            panel2.Controls.Add(cboMaNhanVien);
            panel2.Controls.Add(txtSoNgayCong);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtMaChamCong);
            panel2.Controls.Add(btnThoat);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtHoTen);
            panel2.Controls.Add(btnLuu);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnCapNhat);
            panel2.Controls.Add(btnXoa);
            panel2.Controls.Add(label6);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(914, 233);
            panel2.TabIndex = 11;
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 233);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(914, 367);
            panel1.TabIndex = 12;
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
            dataGridView.Size = new Size(914, 367);
            dataGridView.TabIndex = 1;
            // 
            // frmBangChamCong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(914, 600);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmBangChamCong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBangChamCong";
            Load += frmBangChamCong_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLuu;
        private Button btnCapNhat;
        private TextBox txtHoTen;
        private TextBox txtMaChamCong;
        private ComboBox cboMaNhanVien;
        private Label label11;
        private Label label7;
        private Label label6;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtSoNgayCong;
        private TextBox txtCoPhep;
        private TextBox txtKhongPhep;
        private Button btnXoa;
        private Button btnThoat;
        private DateTimePicker dtpXemThangNam;
        private Label label4;
        private Panel panel2;
        private Panel panel1;
        private DataGridView dataGridView;
    }
}