using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLCGP.Data;

namespace QLCGP
{
    public partial class ThanhTich : System.Windows.Forms.Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public ThanhTich()
        {
            InitializeComponent();
        }
        private void ThanhTich_Load(object sender, EventArgs e)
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
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, HoTen FROM ThanhVien", cboThanhVien, "HoTen", "ID");
                    DBFunction.LoadSpecificCombo(conn, "SELECT ID, MoTa FROM ThanhTich", cboLoaiThanhTich, "MoTa", "ID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu danh mục: " + ex.Message);
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            DateTime ngayPhatSinh = dtpNgayPhatSinh.Value;
            if (cboThanhVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thành viên được ghi nhận!");
                return;
            }
            if (cboLoaiThanhTich.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại thành tích hợp lệ!");
                return;
            }
            if (ngayPhatSinh > DateTime.Now)
            {
                MessageBox.Show("Ngày phát sinh không thể lớn hơn ngày hiện tại!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sqlInsert = @"INSERT INTO ThanhTich_ThanhVien (ID_TV, ID_TT, NgayPhatSinh) 
                                         VALUES (@idTV, @idTT, @ngay)";
                    SqlCommand cmd = new SqlCommand(sqlInsert, conn);
                    cmd.Parameters.AddWithValue("@idTV", Convert.ToInt32(cboThanhVien.SelectedValue));
                    cmd.Parameters.AddWithValue("@idTT", Convert.ToInt32(cboLoaiThanhTich.SelectedValue));
                    cmd.Parameters.Add("@ngay", SqlDbType.DateTime).Value = dtpNgayPhatSinh.Value;
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Ghi nhận thành tích thành công!", "Thông báo");
                        ResetForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thực thi: " + ex.Message);
                }
            }
        }
        private void ResetForm()
        {
            cboThanhVien.SelectedIndex = -1;
            cboLoaiThanhTich.SelectedIndex = -1;
            dtpNgayPhatSinh.Value = DateTime.Now;
        }
    }
}
