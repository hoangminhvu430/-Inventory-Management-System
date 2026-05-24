namespace IM
{
    partial class Export
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnExpUser = new System.Windows.Forms.Button();
            this.btnExpCate = new System.Windows.Forms.Button();
            this.btnExpProduct = new System.Windows.Forms.Button();
            this.btnExpCustomer = new System.Windows.Forms.Button();
            this.btnExpInventory = new System.Windows.Forms.Button();
            this.btnExpOrder = new System.Windows.Forms.Button();
            this.btnExpOrderD = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnExpCustomer);
            this.panel1.Controls.Add(this.btnExpProduct);
            this.panel1.Controls.Add(this.btnExpCate);
            this.panel1.Controls.Add(this.btnExpOrderD);
            this.panel1.Controls.Add(this.btnExpOrder);
            this.panel1.Controls.Add(this.btnExpInventory);
            this.panel1.Controls.Add(this.btnExpUser);
            this.panel1.Location = new System.Drawing.Point(6, 87);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(732, 432);
            this.panel1.TabIndex = 0;
            // 
            // btnExpUser
            // 
            this.btnExpUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpUser.ForeColor = System.Drawing.Color.White;
            this.btnExpUser.Location = new System.Drawing.Point(12, 61);
            this.btnExpUser.Name = "btnExpUser";
            this.btnExpUser.Size = new System.Drawing.Size(130, 32);
            this.btnExpUser.TabIndex = 1;
            this.btnExpUser.Text = "Danh sach Users";
            this.btnExpUser.UseVisualStyleBackColor = false;
            this.btnExpUser.Click += new System.EventHandler(this.btnExpUser_Click);
            // 
            // btnExpCate
            // 
            this.btnExpCate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpCate.ForeColor = System.Drawing.Color.White;
            this.btnExpCate.Location = new System.Drawing.Point(170, 61);
            this.btnExpCate.Name = "btnExpCate";
            this.btnExpCate.Size = new System.Drawing.Size(130, 32);
            this.btnExpCate.TabIndex = 1;
            this.btnExpCate.Text = "Danh sach Categories";
            this.btnExpCate.UseVisualStyleBackColor = false;
            this.btnExpCate.Click += new System.EventHandler(this.btnExpCate_Click);
            // 
            // btnExpProduct
            // 
            this.btnExpProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpProduct.ForeColor = System.Drawing.Color.White;
            this.btnExpProduct.Location = new System.Drawing.Point(332, 61);
            this.btnExpProduct.Name = "btnExpProduct";
            this.btnExpProduct.Size = new System.Drawing.Size(130, 32);
            this.btnExpProduct.TabIndex = 1;
            this.btnExpProduct.Text = "Danh sach Products";
            this.btnExpProduct.UseVisualStyleBackColor = false;
            this.btnExpProduct.Click += new System.EventHandler(this.btnExpProduct_Click);
            // 
            // btnExpCustomer
            // 
            this.btnExpCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpCustomer.ForeColor = System.Drawing.Color.White;
            this.btnExpCustomer.Location = new System.Drawing.Point(498, 61);
            this.btnExpCustomer.Name = "btnExpCustomer";
            this.btnExpCustomer.Size = new System.Drawing.Size(130, 32);
            this.btnExpCustomer.TabIndex = 1;
            this.btnExpCustomer.Text = "Danh sach Customers";
            this.btnExpCustomer.UseVisualStyleBackColor = false;
            this.btnExpCustomer.Click += new System.EventHandler(this.btnExpCustomer_Click);
            // 
            // btnExpInventory
            // 
            this.btnExpInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpInventory.ForeColor = System.Drawing.Color.White;
            this.btnExpInventory.Location = new System.Drawing.Point(12, 128);
            this.btnExpInventory.Name = "btnExpInventory";
            this.btnExpInventory.Size = new System.Drawing.Size(130, 32);
            this.btnExpInventory.TabIndex = 1;
            this.btnExpInventory.Text = "Danh sach Inventory";
            this.btnExpInventory.UseVisualStyleBackColor = false;
            this.btnExpInventory.Click += new System.EventHandler(this.btnExpInventory_Click);
            // 
            // btnExpOrder
            // 
            this.btnExpOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpOrder.ForeColor = System.Drawing.Color.White;
            this.btnExpOrder.Location = new System.Drawing.Point(170, 128);
            this.btnExpOrder.Name = "btnExpOrder";
            this.btnExpOrder.Size = new System.Drawing.Size(130, 32);
            this.btnExpOrder.TabIndex = 1;
            this.btnExpOrder.Text = "Danh sach Orders";
            this.btnExpOrder.UseVisualStyleBackColor = false;
            this.btnExpOrder.Click += new System.EventHandler(this.btnExpOrder_Click);
            // 
            // btnExpOrderD
            // 
            this.btnExpOrderD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExpOrderD.ForeColor = System.Drawing.Color.White;
            this.btnExpOrderD.Location = new System.Drawing.Point(334, 128);
            this.btnExpOrderD.Name = "btnExpOrderD";
            this.btnExpOrderD.Size = new System.Drawing.Size(144, 32);
            this.btnExpOrderD.TabIndex = 1;
            this.btnExpOrderD.Text = "Danh sach Order Details";
            this.btnExpOrderD.UseVisualStyleBackColor = false;
            this.btnExpOrderD.Click += new System.EventHandler(this.btnExpOrderD_Click);
            // 
            // Export
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "Export";
            this.Size = new System.Drawing.Size(741, 583);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnExpUser;
        private System.Windows.Forms.Button btnExpProduct;
        private System.Windows.Forms.Button btnExpCate;
        private System.Windows.Forms.Button btnExpCustomer;
        private System.Windows.Forms.Button btnExpInventory;
        private System.Windows.Forms.Button btnExpOrder;
        private System.Windows.Forms.Button btnExpOrderD;
    }
}
