using System.Windows.Forms;

namespace QLCGP
{
    partial class KetThuc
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
            this.cboThanhVien = new System.Windows.Forms.ComboBox();
            this.dtpNgayMat = new System.Windows.Forms.DateTimePicker();
            this.cboDiaDiem = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblNgayMat = new System.Windows.Forms.Label();
            this.lblDiaDiem = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboNguyenNhan = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Black;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(555, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "GHI NHẬN KẾT THÚC";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboThanhVien
            // 
            this.cboThanhVien.Location = new System.Drawing.Point(107, 65);
            this.cboThanhVien.Name = "cboThanhVien";
            this.cboThanhVien.Size = new System.Drawing.Size(150, 24);
            this.cboThanhVien.TabIndex = 2;
            // 
            // dtpNgayMat
            // 
            this.dtpNgayMat.Location = new System.Drawing.Point(370, 67);
            this.dtpNgayMat.Name = "dtpNgayMat";
            this.dtpNgayMat.Size = new System.Drawing.Size(197, 22);
            this.dtpNgayMat.TabIndex = 4;
            // 
            // cboDiaDiem
            // 
            this.cboDiaDiem.Location = new System.Drawing.Point(344, 105);
            this.cboDiaDiem.Name = "cboDiaDiem";
            this.cboDiaDiem.Size = new System.Drawing.Size(223, 24);
            this.cboDiaDiem.TabIndex = 8;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(231, 163);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 35);
            this.btnLuu.TabIndex = 9;
            this.btnLuu.Text = "LƯU";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(15, 68);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(53, 23);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // lblNgayMat
            // 
            this.lblNgayMat.Location = new System.Drawing.Point(270, 70);
            this.lblNgayMat.Name = "lblNgayMat";
            this.lblNgayMat.Size = new System.Drawing.Size(94, 23);
            this.lblNgayMat.TabIndex = 3;
            this.lblNgayMat.Text = "Ngày giờ mất:";
            // 
            // lblDiaDiem
            // 
            this.lblDiaDiem.Location = new System.Drawing.Point(270, 108);
            this.lblDiaDiem.Name = "lblDiaDiem";
            this.lblDiaDiem.Size = new System.Drawing.Size(68, 23);
            this.lblDiaDiem.TabIndex = 7;
            this.lblDiaDiem.Text = "Địa điểm:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nguyên nhân";
            // 
            // cboNguyenNhan
            // 
            this.cboNguyenNhan.FormattingEnabled = true;
            this.cboNguyenNhan.Location = new System.Drawing.Point(107, 108);
            this.cboNguyenNhan.Name = "cboNguyenNhan";
            this.cboNguyenNhan.Size = new System.Drawing.Size(150, 24);
            this.cboNguyenNhan.TabIndex = 11;
            // 
            // KetThuc
            // 
            this.ClientSize = new System.Drawing.Size(571, 210);
            this.Controls.Add(this.cboNguyenNhan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.cboThanhVien);
            this.Controls.Add(this.lblNgayMat);
            this.Controls.Add(this.dtpNgayMat);
            this.Controls.Add(this.lblDiaDiem);
            this.Controls.Add(this.cboDiaDiem);
            this.Controls.Add(this.btnLuu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "KetThuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.KetThucForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Label lblTitle, lblHoTen, lblNgayMat, lblDiaDiem;
        private System.Windows.Forms.ComboBox cboThanhVien, cboDiaDiem;
        private System.Windows.Forms.DateTimePicker dtpNgayMat;
        private System.Windows.Forms.Button btnLuu;
        private Label label1;
        private ComboBox cboNguyenNhan;
    }
}