namespace QuanLyNhanSu.Forms
{
    partial class frmPhuCap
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
            txtMaPhuCap = new TextBox();
            label4 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnThem = new Button();
            label1 = new Label();
            txtTenPhuCap = new TextBox();
            label2 = new Label();
            txtMucPhuCap = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            MaPC = new DataGridViewTextBoxColumn();
            TenPhuCap = new DataGridViewTextBoxColumn();
            MucPhuCap = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // txtMaPhuCap
            // 
            txtMaPhuCap.Anchor = AnchorStyles.Top;
            txtMaPhuCap.Location = new Point(143, 37);
            txtMaPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtMaPhuCap.Name = "txtMaPhuCap";
            txtMaPhuCap.Size = new Size(173, 27);
            txtMaPhuCap.TabIndex = 1;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Location = new Point(34, 41);
            label4.Name = "label4";
            label4.Size = new Size(86, 20);
            label4.TabIndex = 0;
            label4.Text = "Mã Phụ cấp";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Anchor = AnchorStyles.Top;
            btnHuyBo.Image = Properties.Resources.refresh;
            btnHuyBo.ImageAlign = ContentAlignment.MiddleLeft;
            btnHuyBo.Location = new Point(210, 268);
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
            btnLuu.Location = new Point(210, 203);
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
            btnSua.Location = new Point(34, 333);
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
            btnXoa.Location = new Point(34, 268);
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
            btnThoat.Image = Properties.Resources.exit1;
            btnThoat.ImageAlign = ContentAlignment.MiddleLeft;
            btnThoat.Location = new Point(210, 332);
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
            btnThem.Location = new Point(34, 203);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 31);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(34, 92);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 2;
            label1.Text = "Tên phụ cấp";
            // 
            // txtTenPhuCap
            // 
            txtTenPhuCap.Anchor = AnchorStyles.Top;
            txtTenPhuCap.Location = new Point(143, 88);
            txtTenPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtTenPhuCap.Name = "txtTenPhuCap";
            txtTenPhuCap.Size = new Size(173, 27);
            txtTenPhuCap.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(34, 147);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 4;
            label2.Text = "Mức phụ cấp";
            // 
            // txtMucPhuCap
            // 
            txtMucPhuCap.Anchor = AnchorStyles.Top;
            txtMucPhuCap.Location = new Point(143, 143);
            txtMucPhuCap.Margin = new Padding(3, 4, 3, 4);
            txtMucPhuCap.Name = "txtMucPhuCap";
            txtMucPhuCap.Size = new Size(173, 27);
            txtMucPhuCap.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(txtMucPhuCap);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(txtTenPhuCap);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(txtMaPhuCap);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnHuyBo);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(494, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 404);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(494, 404);
            panel2.TabIndex = 42;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = Color.DarkKhaki;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { MaPC, TenPhuCap, MucPhuCap });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(494, 404);
            dataGridView.TabIndex = 0;
            // 
            // MaPC
            // 
            MaPC.DataPropertyName = "Id";
            MaPC.HeaderText = "Mã phụ cấp";
            MaPC.MinimumWidth = 6;
            MaPC.Name = "MaPC";
            MaPC.ReadOnly = true;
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
            // frmPhuCap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(824, 404);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPhuCap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmPhuCap";
            Load += frmPhuCap_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox2;
        private TextBox txtMaPhuCap;
        private Label label3;
        private Label label4;
        private ComboBox cboMaNV;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnThem;
        private Label label1;
        private TextBox txtTenPhuCap;
        private Label label2;
        private TextBox txtMucPhuCap;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn MaPC;
        private DataGridViewTextBoxColumn TenPhuCap;
        private DataGridViewTextBoxColumn MucPhuCap;
    }
}