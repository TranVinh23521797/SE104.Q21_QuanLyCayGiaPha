namespace QLCGP
{
    partial class ThanhTich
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblLoaiTT = new System.Windows.Forms.Label();
            this.lblNgay = new System.Windows.Forms.Label();
            this.cboThanhVien = new System.Windows.Forms.ComboBox();
            this.cboLoaiThanhTich = new System.Windows.Forms.ComboBox();
            this.dtpNgayPhatSinh = new System.Windows.Forms.DateTimePicker();
            this.btnLuu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Black;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(23, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(439, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Ghi Nhận Thành Tích";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(20, 60);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(54, 23);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // lblLoaiTT
            // 
            this.lblLoaiTT.Location = new System.Drawing.Point(20, 89);
            this.lblLoaiTT.Name = "lblLoaiTT";
            this.lblLoaiTT.Size = new System.Drawing.Size(100, 23);
            this.lblLoaiTT.TabIndex = 4;
            this.lblLoaiTT.Text = "Loại thành tích:";
            // 
            // lblNgay
            // 
            this.lblNgay.Location = new System.Drawing.Point(236, 60);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(100, 23);
            this.lblNgay.TabIndex = 6;
            this.lblNgay.Text = "Ngày phát sinh:";
            // 
            // cboThanhVien
            // 
            this.cboThanhVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThanhVien.FormattingEnabled = true;
            this.cboThanhVien.Location = new System.Drawing.Point(80, 57);
            this.cboThanhVien.Name = "cboThanhVien";
            this.cboThanhVien.Size = new System.Drawing.Size(150, 24);
            this.cboThanhVien.TabIndex = 3;
            // 
            // cboLoaiThanhTich
            // 
            this.cboLoaiThanhTich.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiThanhTich.FormattingEnabled = true;
            this.cboLoaiThanhTich.Location = new System.Drawing.Point(126, 86);
            this.cboLoaiThanhTich.Name = "cboLoaiThanhTich";
            this.cboLoaiThanhTich.Size = new System.Drawing.Size(336, 24);
            this.cboLoaiThanhTich.TabIndex = 5;
            // 
            // dtpNgayPhatSinh
            // 
            this.dtpNgayPhatSinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayPhatSinh.Location = new System.Drawing.Point(342, 57);
            this.dtpNgayPhatSinh.Name = "dtpNgayPhatSinh";
            this.dtpNgayPhatSinh.Size = new System.Drawing.Size(120, 22);
            this.dtpNgayPhatSinh.TabIndex = 7;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(199, 122);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 23);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // ThanhTich
            // 
            this.ClientSize = new System.Drawing.Size(466, 157);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.cboThanhVien);
            this.Controls.Add(this.lblLoaiTT);
            this.Controls.Add(this.cboLoaiThanhTich);
            this.Controls.Add(this.lblNgay);
            this.Controls.Add(this.dtpNgayPhatSinh);
            this.Controls.Add(this.btnLuu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ThanhTich";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ghi Nhận Thành Tích";
            this.Load += new System.EventHandler(this.ThanhTich_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblTitle, lblHoTen, lblLoaiTT, lblNgay;
        private System.Windows.Forms.ComboBox cboThanhVien, cboLoaiThanhTich;
        private System.Windows.Forms.DateTimePicker dtpNgayPhatSinh;
        private System.Windows.Forms.Button btnLuu;
    }
}