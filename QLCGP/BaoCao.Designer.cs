namespace QLCGP
{
    partial class BaoCao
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
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            this.grpD1 = new System.Windows.Forms.GroupBox();
            this.btnBaoCaoThanhTich = new System.Windows.Forms.Button();
            this.btnBaoCaoTangGiam = new System.Windows.Forms.Button();
            this.txtDenNam = new System.Windows.Forms.TextBox();
            this.lblDenNam = new System.Windows.Forms.Label();
            this.txtTuNam = new System.Windows.Forms.TextBox();
            this.lblTuNam = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.grpD1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Black;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(868, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.AllowUserToAddRows = false;
            this.dgvKetQua.AllowUserToDeleteRows = false;
            this.dgvKetQua.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQua.BackgroundColor = System.Drawing.Color.White;
            this.dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQua.Location = new System.Drawing.Point(12, 168);
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.ReadOnly = true;
            this.dgvKetQua.RowHeadersVisible = false;
            this.dgvKetQua.RowHeadersWidth = 51;
            this.dgvKetQua.RowTemplate.Height = 24;
            this.dgvKetQua.Size = new System.Drawing.Size(847, 331);
            this.dgvKetQua.TabIndex = 1;
            // 
            // grpD1
            // 
            this.grpD1.Controls.Add(this.btnBaoCaoThanhTich);
            this.grpD1.Controls.Add(this.btnBaoCaoTangGiam);
            this.grpD1.Controls.Add(this.txtDenNam);
            this.grpD1.Controls.Add(this.lblDenNam);
            this.grpD1.Controls.Add(this.txtTuNam);
            this.grpD1.Controls.Add(this.lblTuNam);
            this.grpD1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpD1.Location = new System.Drawing.Point(12, 62);
            this.grpD1.Name = "grpD1";
            this.grpD1.Size = new System.Drawing.Size(847, 100);
            this.grpD1.TabIndex = 2;
            this.grpD1.TabStop = false;
            this.grpD1.Text = "Tiêu chí báo cáo";
            // 
            // btnBaoCaoThanhTich
            // 
            this.btnBaoCaoThanhTich.BackColor = System.Drawing.Color.LightGray;
            this.btnBaoCaoThanhTich.Location = new System.Drawing.Point(627, 40);
            this.btnBaoCaoThanhTich.Name = "btnBaoCaoThanhTich";
            this.btnBaoCaoThanhTich.Size = new System.Drawing.Size(218, 27);
            this.btnBaoCaoThanhTich.TabIndex = 5;
            this.btnBaoCaoThanhTich.Text = "Báo cáo Thành Tích";
            this.btnBaoCaoThanhTich.UseVisualStyleBackColor = false;
            this.btnBaoCaoThanhTich.Click += new System.EventHandler(this.btnBaoCaoThanhTich_Click);
            // 
            // btnBaoCaoTangGiam
            // 
            this.btnBaoCaoTangGiam.BackColor = System.Drawing.Color.LightGray;
            this.btnBaoCaoTangGiam.Location = new System.Drawing.Point(427, 40);
            this.btnBaoCaoTangGiam.Name = "btnBaoCaoTangGiam";
            this.btnBaoCaoTangGiam.Size = new System.Drawing.Size(194, 27);
            this.btnBaoCaoTangGiam.TabIndex = 4;
            this.btnBaoCaoTangGiam.Text = "Báo cáo Tăng Giảm";
            this.btnBaoCaoTangGiam.UseVisualStyleBackColor = false;
            this.btnBaoCaoTangGiam.Click += new System.EventHandler(this.btnBaoCaoTangGiam_Click);
            // 
            // txtDenNam
            // 
            this.txtDenNam.Location = new System.Drawing.Point(290, 40);
            this.txtDenNam.Name = "txtDenNam";
            this.txtDenNam.Size = new System.Drawing.Size(100, 27);
            this.txtDenNam.TabIndex = 3;
            // 
            // lblDenNam
            // 
            this.lblDenNam.AutoSize = true;
            this.lblDenNam.Location = new System.Drawing.Point(208, 43);
            this.lblDenNam.Name = "lblDenNam";
            this.lblDenNam.Size = new System.Drawing.Size(76, 20);
            this.lblDenNam.TabIndex = 2;
            this.lblDenNam.Text = "Đến năm:";
            // 
            // txtTuNam
            // 
            this.txtTuNam.Location = new System.Drawing.Point(88, 40);
            this.txtTuNam.Name = "txtTuNam";
            this.txtTuNam.Size = new System.Drawing.Size(100, 27);
            this.txtTuNam.TabIndex = 1;
            // 
            // lblTuNam
            // 
            this.lblTuNam.AutoSize = true;
            this.lblTuNam.Location = new System.Drawing.Point(13, 43);
            this.lblTuNam.Name = "lblTuNam";
            this.lblTuNam.Size = new System.Drawing.Size(67, 20);
            this.lblTuNam.TabIndex = 0;
            this.lblTuNam.Text = "Từ năm:";
            // 
            // BaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 511);
            this.Controls.Add(this.grpD1);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo";
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.grpD1.ResumeLayout(false);
            this.grpD1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.GroupBox grpD1;
        private System.Windows.Forms.TextBox txtDenNam;
        private System.Windows.Forms.Label lblDenNam;
        private System.Windows.Forms.TextBox txtTuNam;
        private System.Windows.Forms.Label lblTuNam;
        private System.Windows.Forms.Button btnBaoCaoThanhTich;
        private System.Windows.Forms.Button btnBaoCaoTangGiam;
    }
}