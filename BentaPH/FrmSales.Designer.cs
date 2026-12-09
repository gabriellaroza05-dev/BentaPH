using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmSales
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
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.grpProducts = new GroupBox();
            this.txtSearch = new TextBox();
            this.lvProducts = new ListView();
            this.chProdId = new ColumnHeader();
            this.chProdName = new ColumnHeader();
            this.chProdCategory = new ColumnHeader();
            this.grpCart = new GroupBox();
            this.lvCart = new ListView();
            this.chCartId = new ColumnHeader();
            this.chCartName = new ColumnHeader();
            this.chCartPrice = new ColumnHeader();
            this.chCartQty = new ColumnHeader();
            this.chCartSubtotal = new ColumnHeader();
            this.btnRemove = new Button();
            this.grpItem = new GroupBox();
            this.lblIdText = new Label();
            this.lblId = new Label();
            this.lblNameText = new Label();
            this.lblName = new Label();
            this.lblPriceText = new Label();
            this.lblPrice = new Label();
            this.lblQtyText = new Label();
            this.nudQty = new NumericUpDown();
            this.btnAdd = new Button();
            this.grpSummary = new GroupBox();
            this.lblTotalText = new Label();
            this.lblTotal = new Label();
            this.lblTenderedText = new Label();
            this.nudTendered = new NumericUpDown();
            this.lblChangeText = new Label();
            this.lblChange = new Label();
            this.btnSubmit = new Button();
            this.grpProducts.SuspendLayout();
            this.grpCart.SuspendLayout();
            this.grpItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.grpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTendered)).BeginInit();
            this.SuspendLayout();

            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            this.grpProducts.Controls.Add(this.txtSearch);
            this.grpProducts.Controls.Add(this.lvProducts);
            this.grpProducts.Location = new Point(12, 12);
            this.grpProducts.Name = "grpProducts";
            this.grpProducts.Size = new Size(440, 300);
            this.grpProducts.TabStop = false;
            this.grpProducts.Text = "Product List";

            this.txtSearch.Location = new Point(10, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(250, 20);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.lvProducts.Columns.AddRange(new ColumnHeader[] {
                this.chProdId,
                this.chProdName,
                this.chProdCategory});
            this.lvProducts.FullRowSelect = true;
            this.lvProducts.GridLines = true;
            this.lvProducts.HideSelection = false;
            this.lvProducts.Location = new Point(10, 50);
            this.lvProducts.MultiSelect = false;
            this.lvProducts.Name = "lvProducts";
            this.lvProducts.Size = new Size(420, 240);
            this.lvProducts.TabIndex = 1;
            this.lvProducts.UseCompatibleStateImageBehavior = false;
            this.lvProducts.View = View.Details;
            this.lvProducts.SelectedIndexChanged += new System.EventHandler(this.lvProducts_SelectedIndexChanged);

            this.chProdId.Text = "ID";
            this.chProdId.Width = 50;

            this.chProdName.Text = "Product Name";
            this.chProdName.Width = 220;

            this.chProdCategory.Text = "Category";
            this.chProdCategory.Width = 130;

            this.grpCart.Controls.Add(this.lvCart);
            this.grpCart.Controls.Add(this.btnRemove);
            this.grpCart.Location = new Point(460, 12);
            this.grpCart.Name = "grpCart";
            this.grpCart.Size = new Size(428, 300);
            this.grpCart.TabStop = false;
            this.grpCart.Text = "Cart";

            this.lvCart.Columns.AddRange(new ColumnHeader[] {
                this.chCartId,
                this.chCartName,
                this.chCartPrice,
                this.chCartQty,
                this.chCartSubtotal});
            this.lvCart.FullRowSelect = true;
            this.lvCart.GridLines = true;
            this.lvCart.HideSelection = false;
            this.lvCart.Location = new Point(10, 20);
            this.lvCart.MultiSelect = false;
            this.lvCart.Name = "lvCart";
            this.lvCart.Size = new Size(408, 235);
            this.lvCart.TabIndex = 0;
            this.lvCart.UseCompatibleStateImageBehavior = false;
            this.lvCart.View = View.Details;

            this.chCartId.Text = "ID";
            this.chCartId.Width = 40;

            this.chCartName.Text = "Product Name";
            this.chCartName.Width = 150;

            this.chCartPrice.Text = "Price";
            this.chCartPrice.Width = 70;

            this.chCartQty.Text = "Quantity";
            this.chCartQty.Width = 70;

            this.chCartSubtotal.Text = "Subtotal";
            this.chCartSubtotal.Width = 75;

            this.btnRemove.Location = new Point(343, 262);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new Size(75, 28);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            this.grpItem.Controls.Add(this.lblIdText);
            this.grpItem.Controls.Add(this.lblId);
            this.grpItem.Controls.Add(this.lblNameText);
            this.grpItem.Controls.Add(this.lblName);
            this.grpItem.Controls.Add(this.lblPriceText);
            this.grpItem.Controls.Add(this.lblPrice);
            this.grpItem.Controls.Add(this.lblQtyText);
            this.grpItem.Controls.Add(this.nudQty);
            this.grpItem.Controls.Add(this.btnAdd);
            this.grpItem.Location = new Point(12, 320);
            this.grpItem.Name = "grpItem";
            this.grpItem.Size = new Size(440, 175);
            this.grpItem.TabStop = false;
            this.grpItem.Text = "Item Details";

            this.lblIdText.AutoSize = true;
            this.lblIdText.Location = new Point(15, 30);
            this.lblIdText.Name = "lblIdText";
            this.lblIdText.Text = "ID:";

            this.lblId.AutoSize = true;
            this.lblId.Location = new Point(120, 30);
            this.lblId.Name = "lblId";
            this.lblId.Text = "";

            this.lblNameText.AutoSize = true;
            this.lblNameText.Location = new Point(15, 55);
            this.lblNameText.Name = "lblNameText";
            this.lblNameText.Text = "Product Name:";

            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(120, 55);
            this.lblName.Name = "lblName";
            this.lblName.Text = "";

            this.lblPriceText.AutoSize = true;
            this.lblPriceText.Location = new Point(15, 80);
            this.lblPriceText.Name = "lblPriceText";
            this.lblPriceText.Text = "Price:";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(120, 80);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Text = "0.00";

            this.lblQtyText.AutoSize = true;
            this.lblQtyText.Location = new Point(15, 108);
            this.lblQtyText.Name = "lblQtyText";
            this.lblQtyText.Text = "Quantity:";

            this.nudQty.Location = new Point(120, 105);
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new Size(100, 20);
            this.nudQty.TabIndex = 0;
            this.nudQty.ValueChanged += new System.EventHandler(this.nudQty_ValueChanged);

            this.btnAdd.Location = new Point(120, 135);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(100, 28);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add to Cart";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.grpSummary.Controls.Add(this.lblTotalText);
            this.grpSummary.Controls.Add(this.lblTotal);
            this.grpSummary.Controls.Add(this.lblTenderedText);
            this.grpSummary.Controls.Add(this.nudTendered);
            this.grpSummary.Controls.Add(this.lblChangeText);
            this.grpSummary.Controls.Add(this.lblChange);
            this.grpSummary.Controls.Add(this.btnSubmit);
            this.grpSummary.Location = new Point(460, 320);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new Size(428, 175);
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Summary";

            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Location = new Point(15, 30);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Text = "Total Amount:";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new Point(150, 30);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "0.00";

            this.lblTenderedText.AutoSize = true;
            this.lblTenderedText.Location = new Point(15, 63);
            this.lblTenderedText.Name = "lblTenderedText";
            this.lblTenderedText.Text = "Amount Tendered:";

            this.nudTendered.Location = new Point(150, 60);
            this.nudTendered.Maximum = 1000000;
            this.nudTendered.Name = "nudTendered";
            this.nudTendered.Size = new Size(130, 20);
            this.nudTendered.TabIndex = 0;
            this.nudTendered.ValueChanged += new System.EventHandler(this.nudTendered_ValueChanged);

            this.lblChangeText.AutoSize = true;
            this.lblChangeText.Location = new Point(15, 95);
            this.lblChangeText.Name = "lblChangeText";
            this.lblChangeText.Text = "Change:";

            this.lblChange.AutoSize = true;
            this.lblChange.Location = new Point(150, 95);
            this.lblChange.Name = "lblChange";
            this.lblChange.Text = "0.00";

            this.btnSubmit.Location = new Point(150, 130);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new Size(100, 28);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 510);
            this.Controls.Add(this.grpProducts);
            this.Controls.Add(this.grpCart);
            this.Controls.Add(this.grpItem);
            this.Controls.Add(this.grpSummary);
            this.Name = "FrmSales";
            this.Text = "Sales";
            this.Load += new System.EventHandler(this.FrmSales_Load);
            this.grpProducts.ResumeLayout(false);
            this.grpProducts.PerformLayout();
            this.grpCart.ResumeLayout(false);
            this.grpItem.ResumeLayout(false);
            this.grpItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTendered)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Timer timer1;
        private GroupBox grpProducts;
        private TextBox txtSearch;
        private ListView lvProducts;
        private ColumnHeader chProdId;
        private ColumnHeader chProdName;
        private ColumnHeader chProdCategory;
        private GroupBox grpCart;
        private ListView lvCart;
        private ColumnHeader chCartId;
        private ColumnHeader chCartName;
        private ColumnHeader chCartPrice;
        private ColumnHeader chCartQty;
        private ColumnHeader chCartSubtotal;
        private Button btnRemove;
        private GroupBox grpItem;
        private Label lblIdText;
        private Label lblId;
        private Label lblNameText;
        private Label lblName;
        private Label lblPriceText;
        private Label lblPrice;
        private Label lblQtyText;
        private NumericUpDown nudQty;
        private Button btnAdd;
        private GroupBox grpSummary;
        private Label lblTotalText;
        private Label lblTotal;
        private Label lblTenderedText;
        private NumericUpDown nudTendered;
        private Label lblChangeText;
        private Label lblChange;
        private Button btnSubmit;
    }
}