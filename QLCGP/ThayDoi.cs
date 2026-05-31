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
    public partial class ThayDoi : Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        private SqlDataAdapter adapter;
        private DataTable dtDuLieu;
        public ThayDoi()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            cboChonBang.Items.Clear();
            cboChonBang.Items.AddRange(new string[] { "Quan Hệ Thành Viên", "Thành Viên", "Kết Thúc Thành Viên" });
        }
        private void cboChonBang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData(cboChonBang.Text);
        }
        private void LoadData(string loaiBang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    dgvDuLieu.Columns.Clear();
                    dgvDuLieu.AutoGenerateColumns = false;
                    string query = "";
                    if (loaiBang == "Thành Viên")
                    {
                        query = "SELECT * FROM ThanhVien";
                        SetupGridViewThanhVien();
                        adapter = new SqlDataAdapter(query, conn);
                        adapter.UpdateCommand = new SqlCommand(
                            "UPDATE ThanhVien SET ID_QueQuan = @QQ, ID_NgheNghiep = @NN WHERE ID = @ID", conn);
                        adapter.UpdateCommand.Parameters.Add("@QQ", SqlDbType.Int, 0, "ID_QueQuan");
                        adapter.UpdateCommand.Parameters.Add("@NN", SqlDbType.Int, 0, "ID_NgheNghiep");
                        adapter.UpdateCommand.Parameters.Add("@ID", SqlDbType.Int, 0, "ID");
                    }
                    else if (loaiBang == "Quan Hệ Thành Viên")
                    {
                        query = @"SELECT QH.ID, QH.LoaiQuanHe, 
                                 TV1.HoTen AS Ten1, TV2.HoTen AS Ten2, 
                                 QH.NgayPhatSinh 
                          FROM QuanHe_ThanhVien QH
                          JOIN ThanhVien TV1 ON QH.ID_TV1 = TV1.ID
                          JOIN ThanhVien TV2 ON QH.ID_TV2 = TV2.ID";
                        SetupGridViewQuanHe();
                        adapter = new SqlDataAdapter(query, conn);
                        adapter.UpdateCommand = new SqlCommand(
                            "UPDATE QuanHe_ThanhVien SET LoaiQuanHe = @Loai WHERE ID = @ID", conn);
                        adapter.UpdateCommand.Parameters.Add("@Loai", SqlDbType.NVarChar, 50, "LoaiQuanHe");
                        adapter.UpdateCommand.Parameters.Add("@Ngay", SqlDbType.Date, 0, "NgayPhatSinh");
                        adapter.UpdateCommand.Parameters.Add("@ID", SqlDbType.Int, 0, "ID");
                    }
                    else if (loaiBang == "Kết Thúc Thành Viên")
                    {
                        query = @"SELECT KT.ID, TV.HoTen AS TenTV, 
                                 NN.MoTa AS MoTa, DD.TenDiaDiem, KT.NgayPhatSinh,
                                 KT.ID_NN, KT.ID_DDMT
                          FROM KetThuc_ThanhVien KT
                          JOIN ThanhVien TV ON KT.ID_TV = TV.ID
                          JOIN NguyenNhan NN ON KT.ID_NN = NN.ID
                          JOIN DiaDiemMaiTang DD ON KT.ID_DDMT = DD.ID";
                        SetupGridViewKetThuc();
                        adapter = new SqlDataAdapter(query, conn);
                        adapter.UpdateCommand = new SqlCommand(
                            "UPDATE KetThuc_ThanhVien SET ID_NN = @NN, ID_DDMT = @DD WHERE ID = @ID", conn);
                        adapter.UpdateCommand.Parameters.Add("@NN", SqlDbType.Int, 0, "ID_NN");
                        adapter.UpdateCommand.Parameters.Add("@DD", SqlDbType.Int, 0, "ID_DDMT");
                        adapter.UpdateCommand.Parameters.Add("@ID", SqlDbType.Int, 0, "ID");
                    }
                    dtDuLieu = new DataTable();
                    adapter.Fill(dtDuLieu);
                    dgvDuLieu.DataSource = dtDuLieu;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hiển thị thông tin: " + ex.Message);
                }
            }
        }
        private void SetupGridViewQuanHe()
        {
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ten1",
                HeaderText = "Thành Viên 1",
                ReadOnly = true,
                Width = 150
            });
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ten2",
                HeaderText = "Thành Viên 2",
                ReadOnly = true,
                Width = 150
            });
            DataGridViewComboBoxColumn colQH = new DataGridViewComboBoxColumn();
            colQH.DataPropertyName = "LoaiQuanHe";
            colQH.HeaderText = "Loại Quan Hệ";
            colQH.Items.AddRange(new string[] { "Con", "Vợ/Chồng"});
            dgvDuLieu.Columns.Add(colQH);
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayPhatSinh",
                HeaderText = "Ngày Phát Sinh",
                Width = 120
            });
        }
        private void SetupGridViewKetThuc()
        {
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenTV",
                HeaderText = "Thành Viên",
                ReadOnly = true,
                Width = 150
            });
            AddComboBoxColumn("ID_NN", "NguyenNhan", "ID", "MoTa", "Nguyên Nhân Mất");
            AddComboBoxColumn("ID_DDMT", "DiaDiemMaiTang", "ID", "TenDiaDiem", "Địa Điểm Mai Táng");
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NgayPhatSinh",
                HeaderText = "Ngày Ghi Nhận",
                Width = 120
            });
        }
        private void SetupGridViewThanhVien()
        {
            dgvDuLieu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HoTen",
                HeaderText = "Họ Tên",
                ReadOnly = true,
                Width = 150
            });
            AddComboBoxColumn("ID_QueQuan", "QueQuan", "ID", "TenQueQuan", "Quê Quán");
            AddComboBoxColumn("ID_NgheNghiep", "NgheNghiep", "ID", "TenNgheNghiep", "Nghề Nghiệp");
        }
        private void AddComboBoxColumn(string columnName, string refTable, string valueMem, string displayMem, string header)
        {
            DataGridViewComboBoxColumn col = new DataGridViewComboBoxColumn();
            col.Width = 150;
            col.DataPropertyName = columnName;
            col.HeaderText = header;
            col.ValueMember = valueMem;
            col.DisplayMember = displayMem;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter($"SELECT {valueMem}, {displayMem} FROM {refTable}", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                col.DataSource = dt;
            }
            dgvDuLieu.Columns.Add(col);
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDuLieu.EndEdit();
                if (adapter != null)
                {
                    if (adapter.SelectCommand.Connection.ConnectionString == "")
                    {
                        adapter.SelectCommand.Connection.ConnectionString = connectionString;
                    }
                }
                adapter.Update(dtDuLieu);
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Lỗi: Thông tin bạn chọn không tồn tại trong danh mục hệ thống hoặc đang được sử dụng ở bảng khác.");
                }
                else
                {
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message);
                }
            }
        }
        private void dgvDuLieu_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
