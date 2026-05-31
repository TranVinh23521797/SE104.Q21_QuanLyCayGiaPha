using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLCGP.Data;

namespace QLCGP
{
    public partial class KetThuc : System.Windows.Forms.Form
    {
        string connectionString = @"Server=.\SQLEXPRESS;Database=DB_QLCGP;Trusted_Connection=True;";
        public KetThuc()
        {
            InitializeComponent();
        }
        private void KetThucForm_Load(object sender, EventArgs e)
        {
            LoadDataToComboBox();
        }
        private void LoadDataToComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, HoTen FROM ThanhVien", cboThanhVien, "HoTen", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, MoTa FROM NguyenNhan", cboNguyenNhan, "MoTa", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, TenDiaDiem FROM DiaDiemMaiTang", cboDiaDiem, "TenDiaDiem", "ID");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối dữ liệu: " + ex.Message);
                }
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            int idThanhVien = (int)cboThanhVien.SelectedValue;
            DateTime ngayMat = dtpNgayMat.Value;
            int idNguyenNhan = (int)cboNguyenNhan.SelectedValue;
            int idDiaDiem = (int)cboDiaDiem.SelectedValue;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdCheck = new SqlCommand("SELECT NgaySinh FROM ThanhVien WHERE ID = @ID", conn, transaction);
                    cmdCheck.Parameters.AddWithValue("@ID", idThanhVien);
                    object result = cmdCheck.ExecuteScalar();

                    if (result != null)
                    {
                        DateTime ngaySinh = Convert.ToDateTime(result);
                        if (ngayMat <= ngaySinh)
                        {
                            MessageBox.Show("Lỗi: Ngày mất phải sau ngày sinh (" + ngaySinh.ToShortDateString() + ")!");
                            return;
                        }
                    }
                    string sqlKetThuc = "INSERT INTO KetThuc_ThanhVien (ID_TV, ID_NN, NgayPhatSinh, ID_DDMT) VALUES (@ID_TV, @ID_NN, @NgayPhatSinh, @ID_DDMT)";
                    SqlCommand cmdInsert = new SqlCommand(sqlKetThuc, conn, transaction);
                    cmdInsert.Parameters.AddWithValue("@ID_TV", idThanhVien);
                    cmdInsert.Parameters.AddWithValue("@ID_NN", idNguyenNhan);
                    cmdInsert.Parameters.AddWithValue("@NgayPhatSinh", ngayMat);
                    cmdInsert.Parameters.AddWithValue("@ID_DDMT", idDiaDiem);
                    cmdInsert.ExecuteNonQuery();
                    string sqlUpdateTV = "UPDATE ThanhVien SET ID_NguyenNhan = @ID_NN, ID_DiaDiemMaiTang = @ID_DDMT WHERE ID = @ID_TV";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdateTV, conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@ID_NN", idNguyenNhan);
                    cmdUpdate.Parameters.AddWithValue("@ID_DDMT", idDiaDiem);
                    cmdUpdate.Parameters.AddWithValue("@ID_TV", idThanhVien);
                    cmdUpdate.ExecuteNonQuery();
                    transaction.Commit();
                    MessageBox.Show("Ghi nhận kết thúc thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
                }
            }
        }
    }
}
