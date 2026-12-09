using System.Drawing;
using System.Windows.Forms;

namespace BentaPH
{
    partial class FrmPassword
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
            this.lblCurrent = new Label();
            this.txtCurrent = new TextBox();
            this.lblNew = new Label();
            this.txtNew = new TextBox();
            this.lblConfirm = new Label();
            this.txtConfirm = new TextBox();
            this.btnUpdate = new Button();
            this.SuspendLayout();

            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new Point(20, 28);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Text = "Current Password:";

            this.txtCurrent.Location = new Point(135, 25);
            this.txtCurrent.Name = "txtCurrent";
            this.txtCurrent.PasswordChar = '*';
            this.txtCurrent.Size = new Size(170, 20);
            this.txtCurrent.TabIndex = 0;

            this.lblNew.AutoSize = true;
            this.lblNew.Location = new Point(20, 63);
            this.lblNew.Name = "lblNew";
            this.lblNew.Text = "New Password:";

            this.txtNew.Location = new Point(135, 60);
            this.txtNew.Name = "txtNew";
            this.txtNew.PasswordChar = '*';
            this.txtNew.Size = new Size(170, 20);
            this.txtNew.TabIndex = 1;

            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new Point(20, 98);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Text = "Confirm Password:";

            this.txtConfirm.Location = new Point(135, 95);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PasswordChar = '*';
            this.txtConfirm.Size = new Size(170, 20);
            this.txtConfirm.TabIndex = 2;

            this.btnUpdate.Location = new Point(135, 135);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new Size(100, 30);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(340, 190);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.txtCurrent);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.txtNew);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.btnUpdate);
            this.MaximizeBox = false;
            this.Name = "FrmPassword";
            this.Text = "Change Password";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblCurrent;
        private TextBox txtCurrent;
        private Label lblNew;
        private TextBox txtNew;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Button btnUpdate;
    }
}