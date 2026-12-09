using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmCategories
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
            this.lblCategory = new Label();
            this.txtCategory = new TextBox();
            this.btnSave = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.txtSearch = new TextBox();
            this.lvCategories = new ListView();
            this.chId = new ColumnHeader();
            this.chCategoryName = new ColumnHeader();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.grpDetails.Controls.Add(this.lblCategory);
            this.grpDetails.Controls.Add(this.txtCategory);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Location = new Point(12, 12);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new Size(436, 95);
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Category Details";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(15, 30);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Category Name:";

            this.txtCategory.Location = new Point(110, 27);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new Size(230, 20);
            this.txtCategory.TabIndex = 0;

            this.btnSave.Location = new Point(110, 55);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(75, 28);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.Location = new Point(190, 55);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new Size(75, 28);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(270, 55);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(75, 28);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.txtSearch.Location = new Point(12, 117);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(250, 20);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.lvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lvCategories.Columns.AddRange(new ColumnHeader[] {
                this.chId,
                this.chCategoryName});
            this.lvCategories.FullRowSelect = true;
            this.lvCategories.GridLines = true;
            this.lvCategories.HideSelection = false;
            this.lvCategories.Location = new Point(12, 147);
            this.lvCategories.MultiSelect = false;
            this.lvCategories.Name = "lvCategories";
            this.lvCategories.Size = new Size(436, 221);
            this.lvCategories.TabIndex = 5;
            this.lvCategories.UseCompatibleStateImageBehavior = false;
            this.lvCategories.View = View.Details;
            this.lvCategories.SelectedIndexChanged += new System.EventHandler(this.lvCategories_SelectedIndexChanged);

            this.chId.Text = "ID";
            this.chId.Width = 60;

            this.chCategoryName.Text = "Category Name";
            this.chCategoryName.Width = 340;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(460, 380);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lvCategories);
            this.Name = "FrmCategories";
            this.Text = "Categories";
            this.Load += new System.EventHandler(this.FrmCategories_Load);
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private GroupBox grpDetails;
        private Label lblCategory;
        private TextBox txtCategory;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtSearch;
        private ListView lvCategories;
        private ColumnHeader chId;
        private ColumnHeader chCategoryName;
    }
}