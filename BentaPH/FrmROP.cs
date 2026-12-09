using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmROP : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";

        public FrmROP()
        {
            InitializeComponent();
        }

        private void FrmROP_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tblProducts ORDER BY ProductName", con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["ProductName"].ToString());
                        lvi.SubItems.Add(dr["Category"].ToString());
                        lvi.SubItems.Add(dr["Description"].ToString());
                        lvi.SubItems.Add(dr["UnitCost"].ToString());
                        lvi.SubItems.Add(dr["Price"].ToString());
                        lvi.SubItems.Add(dr["Quantity"].ToString());

                        if (Convert.ToDecimal(dr["Quantity"]) <= Convert.ToDecimal(dr["ROP"]))
                        {
                            lvi.SubItems.Add("Needs restock");
                        }
                        else
                        {
                            lvi.SubItems.Add("OK");
                        }

                        lvReport.Items.Add(lvi);
                    }
                }
            }
        }
    }
}