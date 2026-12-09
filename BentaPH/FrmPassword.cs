using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmPassword : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";

        public FrmPassword()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtCurrent.Text == "" || txtNew.Text == "" || txtConfirm.Text == "")
            {
                MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("New Password and Confirm Password do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string username = "";
            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                string query = "SELECT TOP(1) * FROM tblPassword WHERE Id = 1";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    dr.Read();
                    username = dr["Username"].ToString();
                }
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                string query = "SELECT * FROM tblPassword WHERE Username = '" + username + "' AND Password = '" + txtCurrent.Text + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (!dr.HasRows)
                    {
                        MessageBox.Show("Current Password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE tblPassword SET Password = '" + txtNew.Text + "' WHERE Username = '" + username + "'", con))
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Password updated successfully.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCurrent.Clear();
                    txtNew.Clear();
                    txtConfirm.Clear();
                }
            }
        }
    }
}