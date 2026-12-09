using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmProducts : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";

        public FrmProducts()
        {
            InitializeComponent();
        }

        private void FrmProducts_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
            ClearFields();
        }

        private void LoadCategories()
        {
            cboCategory.Items.Clear();
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM tblCategories ORDER BY Category", con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        cboCategory.Items.Add(dr["Category"].ToString());
                    }
                }
            }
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
                        lvi.SubItems.Add(dr["Description"].ToString());
                        lvProducts.Items.Add(lvi);
                    }
                }
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            cboCategory.SelectedIndex = -1;
            txtDescription.Clear();
            nudUnitCost.Value = 0;
            nudPrice.Value = 0;
            nudQuantity.Value = 0;
            nudROP.Value = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || cboCategory.SelectedIndex < 0 || txtDescription.Text == "")
            {
                MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO tblProducts(ProductName,Category,Description,UnitCost,Price,Quantity,ROP) VALUES('" + txtName.Text + "','" + cboCategory.Text + "','" + txtDescription.Text + "'," + nudUnitCost.Value + "," + nudPrice.Value + "," + nudQuantity.Value + "," + nudROP.Value + ")", con))
                {
                    cmd.ExecuteNonQuery();
                    LoadProducts();
                    ClearFields();
                    MessageBox.Show("Record successfully saved!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count > 0)
            {
                if (txtName.Text == "" || cboCategory.SelectedIndex < 0 || txtDescription.Text == "")
                {
                    MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to update this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string selectedId = lvProducts.SelectedItems[0].SubItems[0].Text;
                    using (SqlConnection con = new SqlConnection(constring))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("UPDATE tblProducts SET ProductName='" + txtName.Text + "', Category='" + cboCategory.Text + "', Description='" + txtDescription.Text + "', UnitCost=" + nudUnitCost.Value + ", Price=" + nudPrice.Value + ", Quantity=" + nudQuantity.Value + ", ROP=" + nudROP.Value + " WHERE ID = " + selectedId, con))
                        {
                            cmd.ExecuteNonQuery();
                            LoadProducts();
                            ClearFields();
                            MessageBox.Show("Record successfully updated!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No selected record", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string selectedId = lvProducts.SelectedItems[0].SubItems[0].Text;
                    using (SqlConnection con = new SqlConnection(constring))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM tblProducts WHERE ID = " + selectedId, con))
                        {
                            cmd.ExecuteNonQuery();
                            LoadProducts();
                            ClearFields();
                            MessageBox.Show("Record successfully deleted!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No selected record", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count > 0)
            {
                string selectedId = lvProducts.SelectedItems[0].SubItems[0].Text;
                using (SqlConnection con = new SqlConnection(constring))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM tblProducts WHERE ID = " + selectedId, con))
                    {
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            txtName.Text = dr["ProductName"].ToString();
                            cboCategory.SelectedItem = dr["Category"].ToString();
                            txtDescription.Text = dr["Description"].ToString();
                            nudUnitCost.Value = Convert.ToDecimal(dr["UnitCost"]);
                            nudPrice.Value = Convert.ToDecimal(dr["Price"]);
                            nudQuantity.Value = Convert.ToDecimal(dr["Quantity"]);
                            nudROP.Value = Convert.ToDecimal(dr["ROP"]);
                        }
                    }
                }
            }
            else
            {
                ClearFields();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}