using System;
using System.Windows.Forms;

namespace BentaPH
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void menuProducts_Click(object sender, EventArgs e)
        {
            FrmProducts frm = new FrmProducts();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuCategories_Click(object sender, EventArgs e)
        {
            FrmCategories frm = new FrmCategories();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuSales_Click(object sender, EventArgs e)
        {
            FrmSales frm = new FrmSales();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuReorderPoint_Click(object sender, EventArgs e)
        {
            FrmROP frm = new FrmROP();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuSalesReport_Click(object sender, EventArgs e)
        {
            FrmSalesReport frm = new FrmSalesReport();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuChangePassword_Click(object sender, EventArgs e)
        {
            FrmPassword frm = new FrmPassword();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FrmLogin frm = new FrmLogin();
                frm.Show();
                this.Close();
            }
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }
    }
}