namespace ComputerShopFinal
{
    partial class MessageDiaglogFrm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbMsg = new System.Windows.Forms.Label();
            this.btnClick = new CustomControls.RJControls.RJButton();
            this.lbCaption = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMsg
            // 
            this.lbMsg.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMsg.ForeColor = System.Drawing.Color.Gray;
            this.lbMsg.Location = new System.Drawing.Point(1, 174);
            this.lbMsg.Name = "lbMsg";
            this.lbMsg.Size = new System.Drawing.Size(599, 46);
            this.lbMsg.TabIndex = 24;
            this.lbMsg.Text = "Product has been added.";
            this.lbMsg.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnClick
            // 
            this.btnClick.BackColor = System.Drawing.Color.SeaGreen;
            this.btnClick.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.btnClick.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnClick.BorderRadius = 5;
            this.btnClick.BorderSize = 0;
            this.btnClick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClick.FlatAppearance.BorderSize = 0;
            this.btnClick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClick.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClick.ForeColor = System.Drawing.Color.White;
            this.btnClick.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClick.Location = new System.Drawing.Point(184, 250);
            this.btnClick.Name = "btnClick";
            this.btnClick.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnClick.Size = new System.Drawing.Size(228, 53);
            this.btnClick.TabIndex = 23;
            this.btnClick.Text = "Continue";
            this.btnClick.TextColor = System.Drawing.Color.White;
            this.btnClick.UseVisualStyleBackColor = false;
            this.btnClick.Click += new System.EventHandler(this.btnClick_Click);
            // 
            // lbCaption
            // 
            this.lbCaption.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaption.ForeColor = System.Drawing.Color.SeaGreen;
            this.lbCaption.Location = new System.Drawing.Point(0, 117);
            this.lbCaption.Name = "lbCaption";
            this.lbCaption.Size = new System.Drawing.Size(599, 48);
            this.lbCaption.TabIndex = 26;
            this.lbCaption.Text = "SUCCESS";
            this.lbCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picIcon
            // 
            this.picIcon.Image = global::ComputerShopFinal.Properties.Resources.check;
            this.picIcon.Location = new System.Drawing.Point(0, 35);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(599, 76);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIcon.TabIndex = 25;
            this.picIcon.TabStop = false;
            // 
            // MessageDiaglogFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(599, 374);
            this.Controls.Add(this.lbCaption);
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.lbMsg);
            this.Controls.Add(this.btnClick);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MessageDiaglogFrm";
            this.Text = "MessageDiaglogFrm";
            this.Load += new System.EventHandler(this.MessageDiaglogFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbMsg;
        private CustomControls.RJControls.RJButton btnClick;
        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Label lbCaption;
    }
}