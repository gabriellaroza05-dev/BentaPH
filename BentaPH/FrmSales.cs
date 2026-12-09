using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmSales : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";
        private int selectedId = 0;
        private decimal selectedStock = 0;
        private decimal selectedPrice = 0;
        private decimal total = 0;
        private decimal tendered = 0;

        public FrmSales()
        {
            InitializeComponent();
        }

        private void FrmSales_Load(object sender, EventArgs e)
        {
            LoadProducts();
            ResetItem();
        }

        private void LoadProducts()
        {
            lvProducts.Items.Clear();
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tblProducts WHERE ProductName LIKE '%" + txtSearch.Text + "%' ORDER BY ProductName", con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["ProductName"].ToString());
                        lvi.SubItems.Add(dr["Category"].ToString());
                        lvi.SubItems.Add(dr["Price"].ToString());
                        lvi.SubItems.Add(dr["Quantity"].ToString());
                        lvProducts.Items.Add(lvi);
                    }
                }
            }
        }

        private void ResetItem()
        {
            selectedId = 0;
            selectedStock = 0;
            selectedPrice = 0;
            lblId.Text = "";
            lblName.Text = "";
            lblPrice.Text = "0.00";
            nudQty.Maximum = 0;
            nudQty.Value = 0;
            UpdateButtons();
        }

        private void lvProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count > 0)
            {
                ListViewItem row = lvProducts.SelectedItems[0];
                selectedId = Convert.ToInt32(row.SubItems[0].Text);
                selectedPrice = Convert.ToDecimal(row.SubItems[3].Text);
                selectedStock = Convert.ToDecimal(row.SubItems[4].Text);
                lblId.Text = selectedId.ToString();
                lblName.Text = row.SubItems[1].Text;
                lblPrice.Text = selectedPrice.ToString();
                nudQty.Maximum = selectedStock;
                nudQty.Value = 0;
                UpdateButtons();
            }
            else
            {
                ResetItem();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal qty = nudQty.Value;

            ListViewItem row = new ListViewItem(selectedId.ToString());
            row.SubItems.Add(lblName.Text);
            row.SubItems.Add(selectedPrice.ToString());
            row.SubItems.Add(qty.ToString());
            row.SubItems.Add((selectedPrice * qty).ToString());
            lvCart.Items.Add(row);
            nudQty.Value = 0;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lvCart.SelectedItems.Count > 0)
            {
                lvCart.SelectedItems[0].Remove();
            }
        }

        private void RefreshCart()
        {
            total = 0;
            foreach (ListViewItem item in lvCart.Items)
            {
                total += decimal.Parse(item.SubItems[4].Text);
            }
            lblTotal.Text = total.ToString();
            UpdateButtons();
            UpdateSummary();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefreshCart();
        }

        private void UpdateButtons()
        {
            btnAdd.Enabled = selectedId > 0 && nudQty.Value > 0;
        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateSummary()
        {
            btnSubmit.Enabled = lvCart.Items.Count > 0 && total > 0 && tendered > 0;
        }

        private void nudTendered_ValueChanged(object sender, EventArgs e)
        {
            tendered = nudTendered.Value;
            decimal change = tendered - total;
            lblChange.Text = change.ToString();
            UpdateSummary();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to submit this transaction?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DateTime now = DateTime.Now;
                decimal change = tendered - total;

                using (SqlConnection con = new SqlConnection(constring))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO tblTransactions(TotalAmount,AmountTendered,[Change],TransactionDate) VALUES(" + total + "," + tendered + "," + change + ",'" + now.ToString("yyyy-MM-dd HH:mm:ss") + "')", con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    foreach (ListViewItem item in lvCart.Items)
                    {
                        string Id = item.SubItems[0].Text;
                        string qty = item.SubItems[3].Text;
                        using (SqlCommand cmd = new SqlCommand("UPDATE tblProducts SET Quantity = Quantity - " + qty + " WHERE ID = " + Id, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                SaveReceipt(now);

                lvCart.Items.Clear();
                txtSearch.Clear();
                nudTendered.Value = 0;
                tendered = 0;
                total = 0;
                ResetItem();
                LoadProducts();
                MessageBox.Show("Transaction completed successfully.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SaveReceipt(DateTime now)
        {
            string filePath = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".txt";

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("B E N T A P H");
                writer.WriteLine("Official Receipt");
                writer.WriteLine(now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine();

                foreach (ListViewItem item in lvCart.Items)
                {
                    writer.WriteLine(item.SubItems[1].Text);
                    writer.WriteLine("[" + item.SubItems[3].Text + " x " + item.SubItems[2].Text + "]   " + item.SubItems[4].Text);
                    writer.WriteLine();
                }

                writer.WriteLine("TOTAL AMOUNT: " + total.ToString());
                writer.WriteLine();
                writer.WriteLine("Thank you for shopping!");
            }

            Process.Start("notepad.exe", filePath);
        }
    }
}