using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCGP.Data
{
    public class DBFunction
    {
            public static void LoadSpecificCombo(SqlConnection conn, string query, ComboBox combo, string display, string value)
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    combo.DataSource = null; 
                    combo.DisplayMember = display;
                    combo.ValueMember = value;
                    combo.DataSource = dt;
                    combo.SelectedIndex = -1; 
                }
        }
    }
 }
