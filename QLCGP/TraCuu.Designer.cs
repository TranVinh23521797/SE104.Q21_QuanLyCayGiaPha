namespace QLCGP
{
    partial class TraCuu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TraCuu));
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.txtChaMe = new System.Windows.Forms.TextBox();
            this.lblChaMe = new System.Windows.Forms.Label();
            this.txtDoi = new System.Windows.Forms.TextBox();
            this.lblDoi = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.grpTimKiem.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.BackgroundColor = System.Drawing.Color.White;
            resources.ApplyResources(this.dgvDanhSach, "dgvDanhSach");
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.ReadOnly = true;
            this.dgvDanhSach.RowHeadersVisible = false;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnLamMoi);
            this.grpTimKiem.Controls.Add(this.btnTraCuu);
            this.grpTimKiem.Controls.Add(this.txtChaMe);
            this.grpTimKiem.Controls.Add(this.lblChaMe);
            this.grpTimKiem.Controls.Add(this.txtDoi);
            this.grpTimKiem.Controls.Add(this.lblDoi);
            this.grpTimKiem.Controls.Add(this.dtpNgaySinh);
            this.grpTimKiem.Controls.Add(this.lblNgaySinh);
            this.grpTimKiem.Controls.Add(this.txtHoTen);
            this.grpTimKiem.Controls.Add(this.lblHoTen);
            resources.ApplyResources(this.grpTimKiem, "grpTimKiem");
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.TabStop = false;
            // 
            // btnLamMoi
            // 
            resources.ApplyResources(this.btnLamMoi, "btnLamMoi");
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnTraCuu
            // 
            this.btnTraCuu.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnTraCuu, "btnTraCuu");
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.UseVisualStyleBackColor = false;
            this.btnTraCuu.Click += new System.EventHandler(this.btnTraCuu_Click);
            // 
            // txtChaMe
            // 
            resources.ApplyResources(this.txtChaMe, "txtChaMe");
            this.txtChaMe.Name = "txtChaMe";
            // 
            // lblChaMe
            // 
            resources.ApplyResources(this.lblChaMe, "lblChaMe");
            this.lblChaMe.Name = "lblChaMe";
            // 
            // txtDoi
            // 
            resources.ApplyResources(this.txtDoi, "txtDoi");
            this.txtDoi.Name = "txtDoi";
            // 
            // lblDoi
            // 
            resources.ApplyResources(this.lblDoi, "lblDoi");
            this.lblDoi.Name = "lblDoi";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Checked = false;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            resources.ApplyResources(this.dtpNgaySinh, "dtpNgaySinh");
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            // 
            // lblNgaySinh
            // 
            resources.ApplyResources(this.lblNgaySinh, "lblNgaySinh");
            this.lblNgaySinh.Name = "lblNgaySinh";
            // 
            // txtHoTen
            // 
            resources.ApplyResources(this.txtHoTen, "txtHoTen");
            this.txtHoTen.Name = "txtHoTen";
            // 
            // lblHoTen
            // 
            resources.ApplyResources(this.lblHoTen, "lblHoTen");
            this.lblHoTen.Name = "lblHoTen";
            // 
            // TraCuu
            // 
            this.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.dgvDanhSach);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.lblTitle);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IsMdiContainer = true;
            this.MinimizeBox = false;
            this.Name = "TraCuu";
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.Load += new System.EventHandler(this.TraCuu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.TextBox txtDoi;
        private System.Windows.Forms.Label lblDoi;
        private System.Windows.Forms.TextBox txtChaMe;
        private System.Windows.Forms.Label lblChaMe;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.Button btnLamMoi;
    }
}