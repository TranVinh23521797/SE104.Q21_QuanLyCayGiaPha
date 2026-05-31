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
using QLCGP.Data;

namespace QLCGP
{
    public partial class TiepNhan : System.Windows.Forms.Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public TiepNhan()
        {
            InitializeComponent();
        }
        private void TiepNhan_Load(object sender, EventArgs e)
        {
            LoadDataToComboBox();
        }
        private void LoadDataToComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, HoTen FROM ThanhVien", cboThanhVienCu, "HoTen", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, TenQueQuan FROM QueQuan", cboQueQuan, "TenQueQuan", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, TenNgheNghiep FROM NgheNghiep", cboNgheNghiep, "TenNgheNghiep", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, LoaiQuanHe FROM QuanHe", cboLoaiQuanHe, "LoaiQuanHe", "ID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu danh mục: " + ex.Message);
            }
        }
        private void ResetForm()
        {
            txtHoTen.Clear();
            txtDiaChi.Clear();
            cboThanhVienCu.SelectedIndex = -1;
            cboLoaiQuanHe.SelectedIndex = -1;
            cboQueQuan.SelectedIndex = -1;
            cboNgheNghiep.SelectedIndex = -1;
            cboGioiTinh.SelectedIndex = -1;
            dtpNgayGioSinh.Value = DateTime.Now;
            dtpNgayPhatSinh.Value = DateTime.Now;
            txtHoTen.Focus();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string gioiTinh = cboGioiTinh.Text;
            DateTime ngaySinh = dtpNgayGioSinh.Value;
            DateTime ngayPhatSinh = dtpNgayPhatSinh.Value;
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (ngaySinh > ngayPhatSinh || ngaySinh > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không phù hợp quy luật tự nhiên!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdGetID = new SqlCommand("SELECT ISNULL(MAX(ID), 0) + 1 FROM ThanhVien", conn, trans);
                    int nextID = (int)cmdGetID.ExecuteScalar();
                    object idCha = DBNull.Value;
                    object idMe = DBNull.Value;

                    int idTVCu = Convert.ToInt32(cboThanhVienCu.SelectedValue);
                    string loaiQuanHe = cboLoaiQuanHe.Text.Trim();

                    // Lấy giới tính của thành viên cũ để phục vụ cho cả 2 logic (Con và Vợ/Chồng)
                    SqlCommand cmdCheckGT = new SqlCommand("SELECT GioiTinh FROM ThanhVien WHERE ID = @id", conn, trans);
                    cmdCheckGT.Parameters.AddWithValue("@id", idTVCu);
                    string gioiTinhTVCu = cmdCheckGT.ExecuteScalar()?.ToString();

                    // -------------------------------------------------------------
                    // LOGIC THỨ 1: NẾU THÊM CON (Logic cũ của bạn - Giữ nguyên)
                    // -------------------------------------------------------------
                    if (loaiQuanHe == "Con")
                    {
                        if (gioiTinhTVCu == "Nam") idCha = idTVCu;
                        else if (gioiTinhTVCu == "Nữ") idMe = idTVCu;
                        string sqlFindSpouse = @"SELECT TOP 1 CASE WHEN ID_TV1 = @id THEN ID_TV2 ELSE ID_TV1 END 
                                 FROM QuanHe_ThanhVien 
                                 WHERE (ID_TV1 = @id OR ID_TV2 = @id) 
                                 AND (LoaiQuanHe = N'Vợ/Chồng')";

                        SqlCommand cmdFindSpouse = new SqlCommand(sqlFindSpouse, conn, trans);
                        cmdFindSpouse.Parameters.AddWithValue("@id", idTVCu);
                        object spouseID = cmdFindSpouse.ExecuteScalar();

                        if (spouseID != null)
                        {
                            if (gioiTinhTVCu == "Nam") idMe = spouseID;
                            else idCha = spouseID;
                        }
                    }

                    // -------------------------------------------------------------
                    // BƯỚC THỰC THI: INSERT THÀNH VIÊN MỚI
                    // -------------------------------------------------------------
                    string sqlTV = @"INSERT INTO ThanhVien (ID, HoTen, NgaySinh, GioiTinh, DiaChi, NgayPhatSinh, ID_QueQuan, ID_NgheNghiep, ID_Cha, ID_Me) 
                     VALUES (@id, @ten, @ns, @gt, @dc, @nps, @qq, @nn, @cha, @me)";

                    SqlCommand cmdTV = new SqlCommand(sqlTV, conn, trans);
                    cmdTV.Parameters.AddWithValue("@id", nextID);
                    cmdTV.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                    cmdTV.Parameters.AddWithValue("@ns", dtpNgayGioSinh.Value);
                    cmdTV.Parameters.AddWithValue("@gt", cboGioiTinh.Text);
                    cmdTV.Parameters.AddWithValue("@dc", txtDiaChi.Text);
                    cmdTV.Parameters.Add("@nps", SqlDbType.DateTime).Value = dtpNgayPhatSinh.Value;
                    cmdTV.Parameters.AddWithValue("@qq", cboQueQuan.SelectedValue ?? DBNull.Value);
                    cmdTV.Parameters.AddWithValue("@nn", cboNgheNghiep.SelectedValue ?? DBNull.Value);
                    cmdTV.Parameters.AddWithValue("@cha", idCha);
                    cmdTV.Parameters.AddWithValue("@me", idMe);
                    cmdTV.ExecuteNonQuery();

                    // INSERT MỐI QUAN HỆ VÀO BẢNG QUANHE_THANHVIEN
                    string sqlQH = "INSERT INTO QuanHe_ThanhVien (LoaiQuanHe, ID_TV1, ID_TV2, NgayPhatSinh) VALUES (@lqh, @tv1, @tv2, @nps)";
                    SqlCommand cmdQH = new SqlCommand(sqlQH, conn, trans);
                    cmdQH.Parameters.AddWithValue("@lqh", cboLoaiQuanHe.Text);
                    cmdQH.Parameters.AddWithValue("@tv1", cboThanhVienCu.SelectedValue);
                    cmdQH.Parameters.AddWithValue("@tv2", nextID);
                    cmdQH.Parameters.Add("@nps", SqlDbType.DateTime).Value = dtpNgayPhatSinh.Value;
                    cmdQH.ExecuteNonQuery();

                    // -------------------------------------------------------------
                    // LOGIC THỨ 2: NẾU THÊM VỢ/CHỒNG -> CẬP NHẬT CHA/MẸ CHO CON (MỚI THÊM)
                    // -------------------------------------------------------------
                    if (loaiQuanHe == "Vợ/Chồng")
                    {
                        string sqlUpdateCon = "";

                        if (gioiTinhTVCu == "Nam")
                        {
                            // Người cũ là NAM (Cha) -> Người mới là NỮ (Mẹ). 
                            // Cập nhật ID_Me cho những đứa con nào đang có ID_Cha này mà chưa có mẹ.
                            sqlUpdateCon = @"UPDATE ThanhVien 
                                    SET ID_Me = @idNguoiMoi 
                                    WHERE ID_Cha = @idNguoiCu AND (ID_Me IS NULL OR ID_Me = 0)";
                        }
                        else if (gioiTinhTVCu == "Nữ")
                        {
                            // Người cũ là NỮ (Mẹ) -> Người mới là NAM (Cha).
                            // Cập nhật ID_Cha cho những đứa con nào đang có ID_Me này mà chưa có cha.
                            sqlUpdateCon = @"UPDATE ThanhVien 
                                    SET ID_Cha = @idNguoiMoi 
                                    WHERE ID_Me = @idNguoiCu AND (ID_Cha IS NULL OR ID_Cha = 0)";
                        }

                        if (!string.IsNullOrEmpty(sqlUpdateCon))
                        {
                            SqlCommand cmdUpdateCon = new SqlCommand(sqlUpdateCon, conn, trans);
                            cmdUpdateCon.Parameters.AddWithValue("@idNguoiMoi", nextID);
                            cmdUpdateCon.Parameters.AddWithValue("@idNguoiCu", idTVCu);
                            cmdUpdateCon.ExecuteNonQuery();
                        }
                    }

                    // HOÀN TẤT TRANSACTIONS
                    trans.Commit();
                    MessageBox.Show($"Lưu thành công! Mã thành viên mới: {nextID}", "Thông báo");
                    ResetForm();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
                }
            }
        }
    }
}

