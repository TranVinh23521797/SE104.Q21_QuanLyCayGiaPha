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
using QLCGP.Control;

namespace QLCGP
{
    public partial class GiaPha : System.Windows.Forms.Form
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
        public GiaPha()
        {
            InitializeComponent();
            this.Load += GiaPha_Load;
        }
        private void GiaPha_Load(object sender, EventArgs e)
        {
            LoadDataToTree();
        }
        public void LoadDataToTree()
        {
            try
            {
                Dictionary<int, MemberNode> dict = new Dictionary<int, MemberNode>();
                HashSet<int> secondaryNodes = new HashSet<int>();
                MemberNode root = null;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    DataTable dtTV = new DataTable();
                    string sqlSelectTV = @"
                SELECT t.ID, t.HoTen, t.GioiTinh, t.ID_Cha, t.ID_Me,
                       CASE WHEN k.ID_TV IS NOT NULL THEN 1 ELSE 0 END AS IsDead
                FROM ThanhVien t
                LEFT JOIN KetThuc_ThanhVien k ON t.ID = k.ID_TV
                WHERE t.HoTen IS NOT NULL AND t.HoTen <> ''";
                    new SqlDataAdapter(sqlSelectTV, conn).Fill(dtTV);

                    if (dtTV.Rows.Count == 0)
                    {
                        familyTreeControl.Root = null;
                        return;
                    }
                    foreach (DataRow row in dtTV.Rows)
                    {
                        int id = (int)row["ID"];
                        MemberNode node = new MemberNode(id, row["HoTen"].ToString(), row["GioiTinh"].ToString());
                        node.DaMat = Convert.ToInt32(row["IsDead"]) == 1;

                        dict[id] = node;
                    }
                    DataTable dtQH = new DataTable();
                    new SqlDataAdapter("SELECT ID_TV1, ID_TV2 FROM QuanHe_ThanhVien WHERE LoaiQuanHe LIKE N'%Vợ%'", conn).Fill(dtQH);
                    foreach (DataRow row in dtQH.Rows)
                    {
                        int id1 = (int)row["ID_TV1"];
                        int id2 = (int)row["ID_TV2"];
                        if (dict.ContainsKey(id1) && dict.ContainsKey(id2))
                        {
                            dict[id1].Partner = dict[id2];
                            secondaryNodes.Add(id2);
                        }
                    }
                    foreach (DataRow row in dtTV.Rows)
                    {
                        int id = (int)row["ID"];
                        if (secondaryNodes.Contains(id)) continue;

                        int? idCha = row["ID_Cha"] != DBNull.Value ? (int?)row["ID_Cha"] : null;
                        int? idMe = row["ID_Me"] != DBNull.Value ? (int?)row["ID_Me"] : null;

                        bool coCha = idCha.HasValue && dict.ContainsKey(idCha.Value);
                        bool coMe = idMe.HasValue && dict.ContainsKey(idMe.Value);

                        if (!coCha && !coMe)
                        {
                            if (root == null) root = dict[id];
                        }
                        else
                        {
                            if (coCha)
                            {
                                if (!dict[idCha.Value].Children.Contains(dict[id]))
                                    dict[idCha.Value].Children.Add(dict[id]);
                            }
                            else if (coMe)
                            {
                                if (!dict[idMe.Value].Children.Contains(dict[id]))
                                    dict[idMe.Value].Children.Add(dict[id]);
                            }
                        }
                    }
                }
                familyTreeControl.Root = root;
                familyTreeControl.UpdateCanvasSize();
                familyTreeControl.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi dựng cây gia phả: " + ex.Message);
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataToTree();
        }
        private void btnAddMember_Click(object sender, EventArgs e)
        {
            TiepNhan frm = new TiepNhan();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ThanhTich frm = new ThanhTich();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            KetThuc frm = new KetThuc();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ThayDoi frm = new ThayDoi();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            TraCuu frm = new TraCuu();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            BaoCao frm = new BaoCao();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDataToTree();
            }
        }
    }
}
