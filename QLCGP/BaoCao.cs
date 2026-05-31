using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLCGP
{
    public partial class BaoCao : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public BaoCao()
        {
            InitializeComponent();
        }
        private void btnBaoCaoTangGiam_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTuNam.Text, out int namBatDau) || !int.TryParse(txtDenNam.Text, out int namKetThuc))
            {
                MessageBox.Show("Vui lòng nhập năm hợp lệ.");
                return;
            }
            lblTitle.Text = "Tăng Giảm Thành Viên";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = @"
                SELECT Nam, 
                       SUM(CASE WHEN Loai = 'Sinh' THEN 1 ELSE 0 END) AS SoLuongSinh,
                       SUM(CASE WHEN Loai = 'KetHon' THEN 1 ELSE 0 END) AS SoLuongKetHon,
                       SUM(CASE WHEN Loai = 'Mat' THEN 1 ELSE 0 END) AS SoLuongMat
                FROM (
                    SELECT YEAR(NgayPhatSinh) AS Nam, 'Sinh' AS Loai 
                    FROM ThanhVien 
                    WHERE ID = 1 OR ID_Cha IS NOT NULL OR ID_Me IS NOT NULL
                    UNION ALL
                    SELECT YEAR(NgayPhatSinh) AS Nam, 'KetHon' AS Loai 
                    FROM ThanhVien 
                    WHERE ID_Cha IS NULL AND ID_Me IS NULL AND ID <> 1
                    AND ID IN (SELECT ID_TV2 FROM QuanHe_ThanhVien WHERE LoaiQuanHe LIKE N'%Vợ%' OR LoaiQuanHe LIKE N'%Chồng%')
                    UNION ALL
                    SELECT YEAR(NgayPhatSinh) AS Nam, 'Mat' AS Loai 
                    FROM KetThuc_ThanhVien
                ) AS TongHop
                WHERE Nam BETWEEN @tuNam AND @denNam
                GROUP BY Nam 
                ORDER BY Nam";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tuNam", namBatDau);
                    cmd.Parameters.AddWithValue("@denNam", namKetThuc);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataTable dtHienThi = new DataTable();
                    dtHienThi.Columns.Add("STT");
                    dtHienThi.Columns.Add("Năm");
                    dtHienThi.Columns.Add("Số Lượng Sinh");
                    dtHienThi.Columns.Add("Số Lượng Kết Hôn");
                    dtHienThi.Columns.Add("Số Lượng Mất");
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dtHienThi.Rows.Add(i + 1, dt.Rows[i]["Nam"], dt.Rows[i]["SoLuongSinh"], dt.Rows[i]["SoLuongKetHon"], dt.Rows[i]["SoLuongMat"]);
                    }
                    dgvKetQua.DataSource = dtHienThi;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        private void btnBaoCaoThanhTich_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTuNam.Text, out int namBatDau) || !int.TryParse(txtDenNam.Text, out int namKetThuc))
            {
                MessageBox.Show("Vui lòng nhập năm hợp lệ.");
                return;
            }
            lblTitle.Text = "Thành Tích Các Thành Viên";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open(); 
                    string sql = @"
                SELECT TT.MoTa AS [Loại Thành Tích], COUNT(TTV.ID) AS [Số Lượng]
                FROM ThanhTich_ThanhVien TTV
                JOIN ThanhTich TT ON TTV.ID_TT = TT.ID
                WHERE YEAR(TTV.NgayPhatSinh) BETWEEN @tuNam AND @denNam
                GROUP BY TT.MoTa";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tuNam", namBatDau);
                    cmd.Parameters.AddWithValue("@denNam", namKetThuc);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataTable dtHienThi = new DataTable();
                    dtHienThi.Columns.Add("STT");
                    dtHienThi.Columns.Add("Loại Thành Tích");
                    dtHienThi.Columns.Add("Số Lượng");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dtHienThi.Rows.Add(i + 1, dt.Rows[i]["Loại Thành Tích"], dt.Rows[i]["Số Lượng"]);
                    }
                    dgvKetQua.DataSource = dtHienThi;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lập báo cáo thành tích: " + ex.Message);
                }
            }
        }
    }
}
