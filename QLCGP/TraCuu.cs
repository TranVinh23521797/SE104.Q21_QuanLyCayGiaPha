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
    public partial class TraCuu : System.Windows.Forms.Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public TraCuu()
        {
            InitializeComponent();
        }
        private void TraCuu_Load(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }
        private int TinhDoi(int idThanhVien, SqlConnection conn)
        {
            string sqlGoc = "SELECT ID_Cha, ID_Me FROM ThanhVien WHERE ID = @id";
            using (SqlCommand cmd = new SqlCommand(sqlGoc, conn))
            {
                cmd.Parameters.AddWithValue("@id", idThanhVien);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int? idCha = reader["ID_Cha"] as int?;
                        int? idMe = reader["ID_Me"] as int?;
                        reader.Close();

                        if (idCha.HasValue) return TinhDoi(idCha.Value, conn) + 1;
                        if (idMe.HasValue) return TinhDoi(idMe.Value, conn) + 1;
                    }
                    else reader.Close();
                }
            }
            string sqlVoChong = @"SELECT TOP 1 ID_TV1 FROM QuanHe_ThanhVien 
                          WHERE ID_TV2 = @id AND LoaiQuanHe LIKE N'%Vợ%'";
            using (SqlCommand cmd = new SqlCommand(sqlVoChong, conn))
            {
                cmd.Parameters.AddWithValue("@id", idThanhVien);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return TinhDoi(Convert.ToInt32(result), conn);
                }
            }

            return 1;
        }
        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            string ten = txtHoTen.Text.Trim();
            string ngaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.ToString("yyyy-MM-dd") : "";
            string doi = txtDoi.Text.Trim();
            string chaMe = txtChaMe.Text.Trim();

            HienThiDanhSach(ten, ngaySinh, doi, chaMe);
        }

        private void HienThiDanhSach(string filterTen = "", string filterNgay = "", string filterDoi = "", string filterChaMe = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open(); 

                    string sql = @"SELECT T.ID, T.HoTen, T.NgaySinh, 
                           ISNULL(C.HoTen, '') + ' / ' + ISNULL(M.HoTen, '') AS ChaMe
                           FROM ThanhVien T
                           LEFT JOIN ThanhVien C ON T.ID_Cha = C.ID
                           LEFT JOIN ThanhVien M ON T.ID_Me = M.ID";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dtGoc = new DataTable();
                    da.Fill(dtGoc);

                    DataTable dtHienThi = new DataTable();
                    dtHienThi.Columns.Add("STT");
                    dtHienThi.Columns.Add("Họ Tên");
                    dtHienThi.Columns.Add("Ngày Sinh");
                    dtHienThi.Columns.Add("Đời");
                    dtHienThi.Columns.Add("Cha/Mẹ");

                    int stt = 1;
                    foreach (DataRow row in dtGoc.Rows)
                    {
                        int id = Convert.ToInt32(row["ID"]);
                        int doiThucTe = TinhDoi(id, conn); 

                        bool matchTen = string.IsNullOrEmpty(filterTen) ||
                                        row["HoTen"].ToString().ToLower().Contains(filterTen.ToLower());

                        bool matchNgay = string.IsNullOrEmpty(filterNgay) ||
                                         Convert.ToDateTime(row["NgaySinh"]).ToString("yyyy-MM-dd") == filterNgay;

                        bool matchDoi = string.IsNullOrEmpty(filterDoi) ||
                                        doiThucTe.ToString() == filterDoi;

                        bool matchChaMe = string.IsNullOrEmpty(filterChaMe) ||
                                          row["ChaMe"].ToString().ToLower().Contains(filterChaMe.ToLower());

                        if (matchTen && matchNgay && matchDoi && matchChaMe)
                        {
                            dtHienThi.Rows.Add(
                                stt++,
                                row["HoTen"],
                                Convert.ToDateTime(row["NgaySinh"]).ToString("dd/MM/yyyy"),
                                doiThucTe,
                                row["ChaMe"]
                            );
                        }
                    }

                    dgvDanhSach.DataSource = dtHienThi;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tra cứu: " + ex.Message);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtDoi.Clear();
            txtChaMe.Clear();
            dtpNgaySinh.Checked = false;
            HienThiDanhSach();
        }
    }
}
