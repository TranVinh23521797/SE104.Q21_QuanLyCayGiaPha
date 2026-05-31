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
    public partial class ThuyTo : System.Windows.Forms.Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public ThuyTo()
        {
            InitializeComponent();
            LoadDataToComboBox();
        }
        private void LoadDataToComboBox()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, TenNgheNghiep FROM NgheNghiep", cboNgheNghiep, "TenNgheNghiep", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, TenQueQuan FROM QueQuan", cboQueQuan, "TenQueQuan", "ID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu danh mục: " + ex.Message);
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Tên thành viên không được để trống!", "Cảnh báo");
                txtHoTen.Focus();
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"INSERT INTO ThanhVien (ID, HoTen, NgaySinh, NgayPhatSinh, GioiTinh, DiaChi, 
                           ID_QueQuan, ID_NgheNghiep, ID_Cha, ID_Me) 
                           VALUES (@ID, @HoTen, @NgaySinh, @NgayPhatSinh, @GioiTinh, @DiaChi, 
                           @ID_Que, @ID_Nghe, NULL, NULL)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", 1);
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@NgayPhatSinh", DateTime.Now);
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@ID_Que", cboQueQuan.SelectedValue);
                    cmd.Parameters.AddWithValue("@ID_Nghe", cboNgheNghiep.SelectedValue);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Khởi tạo Thủy Tổ thành công!", "Thông báo");
                    this.Hide();
                    GiaPha frm = new GiaPha();
                    frm.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
