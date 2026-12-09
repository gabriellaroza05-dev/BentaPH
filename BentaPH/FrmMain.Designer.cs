using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuMaintenance = new ToolStripMenuItem();
            menuProducts = new ToolStripMenuItem();
            menuCategories = new ToolStripMenuItem();
            menuTransaction = new ToolStripMenuItem();
            menuSales = new ToolStripMenuItem();
            menuReport = new ToolStripMenuItem();
            menuReorderPoint = new ToolStripMenuItem();
            menuSalesReport = new ToolStripMenuItem();
            menuSettings = new ToolStripMenuItem();
            menuChangePassword = new ToolStripMenuItem();
            menuLogout = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuMaintenance, menuTransaction, menuReport, menuSettings, menuLogout });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1154, 24);
            menuStrip1.TabIndex = 0;
            // 
            // menuMaintenance
            // 
            menuMaintenance.DropDownItems.AddRange(new ToolStripItem[] { menuProducts, menuCategories });
            menuMaintenance.Name = "menuMaintenance";
            menuMaintenance.Size = new Size(88, 20);
            menuMaintenance.Text = "Maintenance";
            // 
            // menuProducts
            // 
            menuProducts.Name = "menuProducts";
            menuProducts.Size = new Size(130, 22);
            menuProducts.Text = "Products";
            menuProducts.Click += menuProducts_Click;
            // 
            // menuCategories
            // 
            menuCategories.Name = "menuCategories";
            menuCategories.Size = new Size(130, 22);
            menuCategories.Text = "Categories";
            menuCategories.Click += menuCategories_Click;
            // 
            // menuTransaction
            // 
            menuTransaction.DropDownItems.AddRange(new ToolStripItem[] { menuSales });
            menuTransaction.Name = "menuTransaction";
            menuTransaction.Size = new Size(80, 20);
            menuTransaction.Text = "Transaction";
            // 
            // menuSales
            // 
            menuSales.Name = "menuSales";
            menuSales.Size = new Size(100, 22);
            menuSales.Text = "Sales";
            menuSales.Click += menuSales_Click;
            // 
            // menuReport
            // 
            menuReport.DropDownItems.AddRange(new ToolStripItem[] { menuReorderPoint, menuSalesReport });
            menuReport.Name = "menuReport";
            menuReport.Size = new Size(54, 20);
            menuReport.Text = "Report";
            // 
            // menuReorderPoint
            // 
            menuReorderPoint.Name = "menuReorderPoint";
            menuReorderPoint.Size = new Size(146, 22);
            menuReorderPoint.Text = "Reorder Point";
            menuReorderPoint.Click += menuReorderPoint_Click;
            // 
            // menuSalesReport
            // 
            menuSalesReport.Name = "menuSalesReport";
            menuSalesReport.Size = new Size(146, 22);
            menuSalesReport.Text = "Sales";
            menuSalesReport.Click += menuSalesReport_Click;
            // 
            // menuSettings
            // 
            menuSettings.DropDownItems.AddRange(new ToolStripItem[] { menuChangePassword });
            menuSettings.Name = "menuSettings";
            menuSettings.Size = new Size(61, 20);
            menuSettings.Text = "Settings";
            // 
            // menuChangePassword
            // 
            menuChangePassword.Name = "menuChangePassword";
            menuChangePassword.Size = new Size(168, 22);
            menuChangePassword.Text = "Change Password";
            menuChangePassword.Click += menuChangePassword_Click;
            // 
            // menuLogout
            // 
            menuLogout.Name = "menuLogout";
            menuLogout.Size = new Size(57, 20);
            menuLogout.Text = "Logout";
            menuLogout.Click += menuLogout_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.BentaPH_POS_Wallpaper;
            ClientSize = new Size(1154, 750);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BentaPH POS";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuMaintenance;
        private ToolStripMenuItem menuProducts;
        private ToolStripMenuItem menuCategories;
        private ToolStripMenuItem menuTransaction;
        private ToolStripMenuItem menuSales;
        private ToolStripMenuItem menuReport;
        private ToolStripMenuItem menuReorderPoint;
        private ToolStripMenuItem menuSalesReport;
        private ToolStripMenuItem menuSettings;
        private ToolStripMenuItem menuChangePassword;
        private ToolStripMenuItem menuLogout;
    }
}