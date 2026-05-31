using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QLCGP.Data;
using System.IO;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;

namespace QLCGP
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>

        [STAThread]
        static void Main()
        {
            string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_QLCGP;Integrated Security=True";
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (CheckIfThanhVienExists(connectionString))
            {
                Application.Run(new GiaPha());
            }
            else
            {
                MessageBox.Show("Dữ liệu trống. Vui lòng nhập thông tin Thủy Tổ!", "Thông báo");
                Application.Run(new ThuyTo());
            }
        }
        static bool CheckIfThanhVienExists(string connStr)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM ThanhVien";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch { return false; }
            }

        }
    }
}
