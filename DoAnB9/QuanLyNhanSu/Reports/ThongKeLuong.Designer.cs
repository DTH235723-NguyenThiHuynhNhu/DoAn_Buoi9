namespace QuanLyNhanSu.Reports
{
    partial class ThongKeLuong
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
            pnlLoc = new Panel();
            btnTatCa = new Button();
            btnLoc = new Button();
            dtpThangNam = new DateTimePicker();
            lblThangNam = new Label();
            cboNhanVien = new ComboBox();
            lblNhanVien = new Label();
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            pnlLoc.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLoc
            // 
            pnlLoc.Controls.Add(btnTatCa);
            pnlLoc.Controls.Add(btnLoc);
            pnlLoc.Controls.Add(dtpThangNam);
            pnlLoc.Controls.Add(lblThangNam);
            pnlLoc.Controls.Add(cboNhanVien);
            pnlLoc.Controls.Add(lblNhanVien);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Location = new Point(0, 0);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(694, 48);
            pnlLoc.TabIndex = 0;
            // 
            // btnTatCa
            // 
            btnTatCa.Location = new Point(606, 12);
            btnTatCa.Name = "btnTatCa";
            btnTatCa.Size = new Size(75, 23);
            btnTatCa.TabIndex = 5;
            btnTatCa.Text = "Tất cả";
            btnTatCa.UseVisualStyleBackColor = true;
            btnTatCa.Click += btnTatCa_Click;
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(525, 12);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(75, 23);
            btnLoc.TabIndex = 4;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // dtpThangNam
            // 
            dtpThangNam.CustomFormat = "MM/yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(365, 12);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.ShowCheckBox = true;
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Size = new Size(145, 23);
            dtpThangNam.TabIndex = 3;
            // 
            // lblThangNam
            // 
            lblThangNam.AutoSize = true;
            lblThangNam.Location = new Point(297, 16);
            lblThangNam.Name = "lblThangNam";
            lblThangNam.Size = new Size(62, 15);
            lblThangNam.TabIndex = 2;
            lblThangNam.Text = "Tháng/Năm";
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(79, 12);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(202, 23);
            cboNhanVien.TabIndex = 1;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(12, 16);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(61, 15);
            lblNhanVien.TabIndex = 0;
            lblNhanVien.Text = "Nhân viên";
            // 
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(0, 48);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(694, 294);
            reportViewer.TabIndex = 1;
            // 
            // ThongKeLuong
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 342);
            Controls.Add(reportViewer);
            Controls.Add(pnlLoc);
            Name = "ThongKeLuong";
            Text = "ThongKeLuong";
            Load += ThongKeLuong_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Button btnTatCa;
        private Button btnLoc;
        private DateTimePicker dtpThangNam;
        private Label lblThangNam;
        private ComboBox cboNhanVien;
        private Label lblNhanVien;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}