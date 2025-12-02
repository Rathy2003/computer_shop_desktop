namespace ComputerShopFinal
{
    partial class ProductCard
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
            this.lbPName = new System.Windows.Forms.Label();
            this.lbprice = new System.Windows.Forms.Label();
            this.lbDesc = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.numQty = new ComputerShopFinal.CustomNumbericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();
            // 
            // lbPName
            // 
            this.lbPName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbPName.Location = new System.Drawing.Point(13, 198);
            this.lbPName.Name = "lbPName";
            this.lbPName.Size = new System.Drawing.Size(246, 69);
            this.lbPName.TabIndex = 1;
            this.lbPName.Text = "Macbook Pro 2026";
            // 
            // lbprice
            // 
            this.lbprice.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbprice.ForeColor = System.Drawing.Color.Red;
            this.lbprice.Location = new System.Drawing.Point(17, 386);
            this.lbprice.Name = "lbprice";
            this.lbprice.Size = new System.Drawing.Size(142, 38);
            this.lbprice.TabIndex = 3;
            this.lbprice.Text = "$ 1,500";
            // 
            // lbDesc
            // 
            this.lbDesc.AutoEllipsis = true;
            this.lbDesc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDesc.Location = new System.Drawing.Point(19, 234);
            this.lbDesc.Name = "lbDesc";
            this.lbDesc.Size = new System.Drawing.Size(232, 78);
            this.lbDesc.TabIndex = 38;
            this.lbDesc.Text = "-CPU : CORE I5";
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAdd.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Image = global::ComputerShopFinal.Properties.Resources.add;
            this.btnAdd.Location = new System.Drawing.Point(211, 383);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(40, 38);
            this.btnAdd.TabIndex = 36;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // picProduct
            // 
            this.picProduct.Image = global::ComputerShopFinal.Properties.Resources.mac;
            this.picProduct.Location = new System.Drawing.Point(61, 16);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(143, 164);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.TabIndex = 0;
            this.picProduct.TabStop = false;
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(163, 324);
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(88, 34);
            this.numQty.TabIndex = 39;
            this.numQty.ValueChanged += new System.EventHandler(this.numQty_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 325);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 28);
            this.label3.TabIndex = 37;
            this.label3.Text = "Qty :";
            // 
            // ProductCard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.lbDesc);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lbprice);
            this.Controls.Add(this.lbPName);
            this.Controls.Add(this.picProduct);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(270, 453);
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Label lbPName;
        private System.Windows.Forms.Label lbprice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lbDesc;
        private CustomNumbericUpDown numQty;
        private System.Windows.Forms.Label label3;
    }
}
