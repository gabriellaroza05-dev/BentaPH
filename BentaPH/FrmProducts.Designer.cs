using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmProducts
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
            this.grpDetails = new GroupBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblCategory = new Label();
            this.cboCategory = new ComboBox();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
            this.lblUnitCost = new Label();
            this.nudUnitCost = new NumericUpDown();
            this.lblPrice = new Label();
            this.nudPrice = new NumericUpDown();
            this.lblQuantity = new Label();
            this.nudQuantity = new NumericUpDown();
            this.lblROP = new Label();
            this.nudROP = new NumericUpDown();
            this.btnSave = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.txtSearch = new TextBox();
            this.lvProducts = new ListView();
            this.chId = new ColumnHeader();
            this.chProductName = new ColumnHeader();
            this.chCategory = new ColumnHeader();
            this.chDescription = new ColumnHeader();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudROP)).BeginInit();
            this.SuspendLayout();

            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblCategory);
            this.grpDetails.Controls.Add(this.cboCategory);
            this.grpDetails.Controls.Add(this.lblDescription);
            this.grpDetails.Controls.Add(this.txtDescription);
            this.grpDetails.Controls.Add(this.lblUnitCost);
            this.grpDetails.Controls.Add(this.nudUnitCost);
            this.grpDetails.Controls.Add(this.lblPrice);
            this.grpDetails.Controls.Add(this.nudPrice);
            this.grpDetails.Controls.Add(this.lblQuantity);
            this.grpDetails.Controls.Add(this.nudQuantity);
            this.grpDetails.Controls.Add(this.lblROP);
            this.grpDetails.Controls.Add(this.nudROP);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Location = new Point(12, 12);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new Size(736, 165);
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Product Details";

            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(15, 30);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Product Name:";

            this.txtName.Location = new Point(110, 27);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(230, 20);
            this.txtName.TabIndex = 0;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(15, 60);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Category:";

            this.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new Point(110, 57);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new Size(230, 21);
            this.cboCategory.TabIndex = 1;

            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new Point(15, 90);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Description:";

            this.txtDescription.Location = new Point(110, 87);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new Size(230, 20);
            this.txtDescription.TabIndex = 2;

            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Location = new Point(370, 30);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Text = "Unit Cost:";

            this.nudUnitCost.DecimalPlaces = 2;
            this.nudUnitCost.Location = new Point(470, 27);
            this.nudUnitCost.Maximum = 1000000;
            this.nudUnitCost.Name = "nudUnitCost";
            this.nudUnitCost.Size = new Size(130, 20);
            this.nudUnitCost.TabIndex = 3;

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(370, 60);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Text = "Price:";

            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Location = new Point(470, 57);
            this.nudPrice.Maximum = 1000000;
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new Size(130, 20);
            this.nudPrice.TabIndex = 4;

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new Point(370, 90);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Text = "Quantity:";

            this.nudQuantity.Location = new Point(470, 87);
            this.nudQuantity.Maximum = 1000000;
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new Size(130, 20);
            this.nudQuantity.TabIndex = 5;

            this.lblROP.AutoSize = true;
            this.lblROP.Location = new Point(370, 120);
            this.lblROP.Name = "lblROP";
            this.lblROP.Text = "Reorder Point:";

            this.nudROP.Location = new Point(470, 117);
            this.nudROP.Maximum = 1000000;
            this.nudROP.Name = "nudROP";
            this.nudROP.Size = new Size(130, 20);
            this.nudROP.TabIndex = 6;

            this.btnSave.Location = new Point(110, 125);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(75, 28);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.Location = new Point(190, 125);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new Size(75, 28);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(270, 125);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(75, 28);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.txtSearch.Location = new Point(12, 192);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(250, 20);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.lvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvProducts.Columns.AddRange(new ColumnHeader[] {
                this.chId,
                this.chProductName,
                this.chCategory,
                this.chDescription});
            this.lvProducts.FullRowSelect = true;
            this.lvProducts.GridLines = true;
            this.lvProducts.HideSelection = false;
            this.lvProducts.Location = new Point(12, 222);
            this.lvProducts.MultiSelect = false;
            this.lvProducts.Name = "lvProducts";
            this.lvProducts.Size = new Size(736, 300);
            this.lvProducts.TabIndex = 11;
            this.lvProducts.UseCompatibleStateImageBehavior = false;
            this.lvProducts.View = View.Details;
            this.lvProducts.SelectedIndexChanged += new System.EventHandler(this.lvProducts_SelectedIndexChanged);

            this.chId.Text = "ID";
            this.chId.Width = 50;

            this.chProductName.Text = "Product Name";
            this.chProductName.Width = 200;

            this.chCategory.Text = "Category";
            this.chCategory.Width = 150;

            this.chDescription.Text = "Description";
            this.chDescription.Width = 300;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(760, 535);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lvProducts);
            this.Name = "FrmProducts";
            this.Text = "Products";
            this.Load += new System.EventHandler(this.FrmProducts_Load);
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudROP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private GroupBox grpDetails;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblUnitCost;
        private NumericUpDown nudUnitCost;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Label lblROP;
        private NumericUpDown nudROP;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtSearch;
        private ListView lvProducts;
        private ColumnHeader chId;
        private ColumnHeader chProductName;
        private ColumnHeader chCategory;
        private ColumnHeader chDescription;
    }
}