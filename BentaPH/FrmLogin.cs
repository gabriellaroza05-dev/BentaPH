using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmLogin : Form
    {
        public string constring = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=dbBentaPH;Trusted_Connection=true;";

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(constring))
            {
                con.Open();
                string query = "SELECT * FROM tblPassword WHERE Username = '" + txtUsername.Text + "' AND Password = '" + txtPassword.Text + "'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        MessageBox.Show("Existing!");
                        this.Hide();
                        FrmMain frm = new FrmMain();
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("No records!");
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlLogo_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}