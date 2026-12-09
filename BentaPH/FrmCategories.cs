using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmCategories : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";
        private int selectedId = 0;

        public FrmCategories()
        {
            InitializeComponent();
        }

        private void FrmCategories_Load(object sender, EventArgs e)
        {
            LoadCategories();
            ClearFields();
        }

        private void LoadCategories()
        {
            lvCategories.Items.Clear();
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, Category FROM tblCategories WHERE Category LIKE '%" + txtSearch.Text + "%' ORDER BY Category", con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ListViewItem lvi = new ListViewItem(dr["ID"].ToString());
                        lvi.SubItems.Add(dr["Category"].ToString());
                        lvCategories.Items.Add(lvi);
                    }
                }
            }
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtCategory.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCategory.Text == "")
            {
                MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO tblCategories(Category) VALUES('" + txtCategory.Text + "')", con))
                {
                    cmd.ExecuteNonQuery();
                    LoadCategories();
                    ClearFields();
                    MessageBox.Show("Record successfully saved!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                if (txtCategory.Text == "")
                {
                    MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show("Are you sure you want to update this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(constring))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("UPDATE tblCategories SET Category='" + txtCategory.Text + "' WHERE ID = " + selectedId, con))
                        {
                            cmd.ExecuteNonQuery();
                            LoadCategories();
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
            if (selectedId != 0)
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(constring))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM tblCategories WHERE ID = " + selectedId, con))
                        {
                            cmd.ExecuteNonQuery();
                            LoadCategories();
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

        private void lvCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvCategories.SelectedItems.Count > 0)
            {
                selectedId = Convert.ToInt32(lvCategories.SelectedItems[0].SubItems[0].Text);
                txtCategory.Text = lvCategories.SelectedItems[0].SubItems[1].Text;
            }
            else
            {
                ClearFields();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }
    }
}