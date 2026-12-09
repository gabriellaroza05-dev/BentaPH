using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmSalesReport : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";

        public FrmSalesReport()
        {
            InitializeComponent();
        }

        private void FrmSalesReport_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tblTransactions ORDER BY TransactionDate DESC", con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["TotalAmount"].ToString());
                        lvi.SubItems.Add(dr["AmountTendered"].ToString());
                        lvi.SubItems.Add(dr["Change"].ToString());
                        lvi.SubItems.Add(dr["TransactionDate"].ToString());
                        lvSalesReport.Items.Add(lvi);
                    }
                }
            }
        }
    }
}