using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmROP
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
            this.lvReport = new ListView();
            this.chId = new ColumnHeader();
            this.chProductName = new ColumnHeader();
            this.chCategory = new ColumnHeader();
            this.chDescription = new ColumnHeader();
            this.chUnitCost = new ColumnHeader();
            this.chPrice = new ColumnHeader();
            this.chQuantity = new ColumnHeader();
            this.chRemarks = new ColumnHeader();
            this.SuspendLayout();

            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            this.lblHeading.Location = new Point(12, 12);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Reorder Point Report";

            this.lvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvReport.Columns.AddRange(new ColumnHeader[] {
                this.chId,
                this.chProductName,
                this.chCategory,
                this.chDescription,
                this.chUnitCost,
                this.chPrice,
                this.chQuantity,
                this.chRemarks});
            this.lvReport.FullRowSelect = true;
            this.lvReport.GridLines = true;
            this.lvReport.Location = new Point(12, 45);
            this.lvReport.MultiSelect = false;
            this.lvReport.Name = "lvReport";
            this.lvReport.Size = new Size(776, 343);
            this.lvReport.TabIndex = 0;
            this.lvReport.UseCompatibleStateImageBehavior = false;
            this.lvReport.View = View.Details;

            this.chId.Text = "ID";
            this.chId.Width = 40;

            this.chProductName.Text = "Product Name";
            this.chProductName.Width = 120;

            this.chCategory.Text = "Category";
            this.chCategory.Width = 90;

            this.chDescription.Text = "Description";
            this.chDescription.Width = 180;

            this.chUnitCost.Text = "Unit Cost";
            this.chUnitCost.Width = 80;

            this.chPrice.Text = "Price";
            this.chPrice.Width = 80;

            this.chQuantity.Text = "Quantity";
            this.chQuantity.Width = 70;

            this.chRemarks.Text = "Remarks";
            this.chRemarks.Width = 100;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 400);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lvReport);
            this.Name = "FrmROP";
            this.Text = "Reorder Point Report";
            this.Load += new System.EventHandler(this.FrmROP_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblHeading;
        private ListView lvReport;
        private ColumnHeader chId;
        private ColumnHeader chProductName;
        private ColumnHeader chCategory;
        private ColumnHeader chDescription;
        private ColumnHeader chUnitCost;
        private ColumnHeader chPrice;
        private ColumnHeader chQuantity;
        private ColumnHeader chRemarks;
    }
}