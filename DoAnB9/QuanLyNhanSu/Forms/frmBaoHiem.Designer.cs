namespace QuanLyNhanSu.Forms
{
    partial class frmBaoHiem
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
            label1 = new Label();
            label2 = new Label();
            txtMaBaoHiem = new TextBox();
            label4 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnThem = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            MaBH = new DataGridViewTextBoxColumn();
            TenBaoHiem = new DataGridViewTextBoxColumn();
            TyLeTrich = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // txtTyLeTrich
            // 
            txtTyLeTrich.Anchor = AnchorStyles.Top;
            txtTyLeTrich.Location = new Point(141, 156);
            txtTyLeTrich.Margin = new Padding(3, 4, 3, 4);
            txtTyLeTrich.Name = "txtTyLeTrich";
            txtTyLeTrich.Size = new Size(173, 27);
            txtTyLeTrich.TabIndex = 5;
            // 
            // txtTenBaoHiem
            // 
            txtTenBaoHiem.Anchor = AnchorStyles.Top;
            txtTenBaoHiem.Location = new Point(141, 101);
            txtTenBaoHiem.Margin = new Padding(3, 4, 3, 4);
            txtTenBaoHiem.Name = "txtTenBaoHiem";
            txtTenBaoHiem.Size = new Size(173, 27);
            txtTenBaoHiem.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(32, 105);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 2;
            label1.Text = "Tên bảo hiểm";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(32, 160);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 4;
            label2.Text = "Tỷ lệ trích";
            // 
            // txtMaBaoHiem
            // 
            txtMaBaoHiem.Anchor = AnchorStyles.Top;
            txtMaBaoHiem.Location = new Point(141, 51);
            txtMaBaoHiem.Margin = new Padding(3, 4, 3, 4);
            txtMaBaoHiem.Name = "txtMaBaoHiem";
            txtMaBaoHiem.Size = new Size(173, 27);
            txtMaBaoHiem.TabIndex = 1;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(32, 55);
            label4.Name = "label4";
            label4.Size = new Size(97, 20);
            label4.TabIndex = 0;
            label4.Text = "Mã bảo hiểm";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(208, 281);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(106, 31);
            btnHuyBo.TabIndex = 10;
            btnHuyBo.Text = "Huỷ ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top;
            btnLuu.Image = Properties.Resources.save;
            btnLuu.ImageAlign = ContentAlignment.MiddleLeft;
            btnLuu.Location = new Point(208, 216);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 31);
            btnLuu.TabIndex = 9;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top;
            btnSua.Image = Properties.Resources.edit;
            btnSua.ImageAlign = ContentAlignment.MiddleLeft;
            btnSua.Location = new Point(32, 347);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 31);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top;
            btnXoa.Image = Properties.Resources.delete;
            btnXoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnXoa.Location = new Point(32, 281);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 31);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top;
            btnThoat.Image = Properties.Resources.exit11;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(208, 345);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 31);
            btnThoat.TabIndex = 11;
            btnThoat.Text = "Thoát";
            btnThoat.UseWaitCursor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top;
            btnThem.Image = Properties.Resources.add___Copy;
            btnThem.ImageAlign = ContentAlignment.MiddleLeft;
            btnThem.Location = new Point(32, 216);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 31);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(txtTyLeTrich);
            panel1.Controls.Add(txtTenBaoHiem);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(txtMaBaoHiem);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnHuyBo);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(503, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(328, 440);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(503, 440);
            panel2.TabIndex = 0;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { MaBH, TenBaoHiem, TyLeTrich });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(503, 440);
            dataGridView.TabIndex = 0;
            // 
            // MaBH
            // 
            MaBH.DataPropertyName = "Id";
            MaBH.HeaderText = "Mã bảo hiểm";
            MaBH.MinimumWidth = 6;
            MaBH.Name = "MaBH";
            MaBH.ReadOnly = true;
            // 
            // TenBaoHiem
            // 
            TenBaoHiem.DataPropertyName = "TenBaoHiem";
            TenBaoHiem.HeaderText = "Tên bảo hiểm";
            TenBaoHiem.MinimumWidth = 6;
            TenBaoHiem.Name = "TenBaoHiem";
            TenBaoHiem.ReadOnly = true;
            // 
            // TyLeTrich
            // 
            TyLeTrich.DataPropertyName = "TyLeTrich";
            TyLeTrich.HeaderText = "Tỷ lệ trích";
            TyLeTrich.MinimumWidth = 6;
            TyLeTrich.Name = "TyLeTrich";
            TyLeTrich.ReadOnly = true;
            // 
            // frmBaoHiem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(831, 440);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmBaoHiem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmBaoHiem";
            Load += frmBaoHiem_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtTyLeTrich;
        private TextBox txtTenBaoHiem;
        private Label label1;
        private Label label2;
        private TextBox txtMaBaoHiem;
        private Label label4;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnThem;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn MaBH;
        private DataGridViewTextBoxColumn TenBaoHiem;
        private DataGridViewTextBoxColumn TyLeTrich;
    }
}