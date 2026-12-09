using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmSalesReport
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
            this.lblHeading = new Label();
            this.lvSalesReport = new ListView();
            this.chId = new ColumnHeader();
            this.chTotalAmount = new ColumnHeader();
            this.chTendered = new ColumnHeader();
            this.chChange = new ColumnHeader();
            this.chTransactionDate = new ColumnHeader();
            this.SuspendLayout();

            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            this.lblHeading.Location = new Point(12, 12);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Sales Report";

            this.lvSalesReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvSalesReport.Columns.AddRange(new ColumnHeader[] {
                this.chId,
                this.chTotalAmount,
                this.chTendered,
                this.chChange,
                this.chTransactionDate});
            this.lvSalesReport.FullRowSelect = true;
            this.lvSalesReport.GridLines = true;
            this.lvSalesReport.Location = new Point(12, 45);
            this.lvSalesReport.MultiSelect = false;
            this.lvSalesReport.Name = "lvSalesReport";
            this.lvSalesReport.Size = new Size(616, 343);
            this.lvSalesReport.TabIndex = 0;
            this.lvSalesReport.UseCompatibleStateImageBehavior = false;
            this.lvSalesReport.View = View.Details;

            this.chId.Text = "ID";
            this.chId.Width = 50;

            this.chTotalAmount.Text = "Total Amount";
            this.chTotalAmount.Width = 110;

            this.chTendered.Text = "Tendered";
            this.chTendered.Width = 110;

            this.chChange.Text = "Change";
            this.chChange.Width = 110;

            this.chTransactionDate.Text = "Transaction Date";
            this.chTransactionDate.Width = 200;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(640, 400);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lvSalesReport);
            this.Name = "FrmSalesReport";
            this.Text = "Sales Report";
            this.Load += new System.EventHandler(this.FrmSalesReport_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblHeading;
        private ListView lvSalesReport;
        private ColumnHeader chId;
        private ColumnHeader chTotalAmount;
        private ColumnHeader chTendered;
        private ColumnHeader chChange;
        private ColumnHeader chTransactionDate;
    }
}