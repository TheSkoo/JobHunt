namespace JobHunt
{
    partial class frmPrintableReport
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
            this.rtb = new System.Windows.Forms.RichTextBox();
            this.btnIDES = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rtb
            // 
            this.rtb.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtb.Location = new System.Drawing.Point(12, 45);
            this.rtb.Name = "rtb";
            this.rtb.Size = new System.Drawing.Size(1254, 749);
            this.rtb.TabIndex = 0;
            this.rtb.Text = "";
            // 
            // btnIDES
            // 
            this.btnIDES.Location = new System.Drawing.Point(13, 13);
            this.btnIDES.Name = "btnIDES";
            this.btnIDES.Size = new System.Drawing.Size(109, 23);
            this.btnIDES.TabIndex = 1;
            this.btnIDES.Text = "IDES Format";
            this.btnIDES.UseVisualStyleBackColor = true;
            this.btnIDES.Click += new System.EventHandler(this.btnIDES_Click);
            // 
            // frmPrintableReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1278, 806);
            this.Controls.Add(this.btnIDES);
            this.Controls.Add(this.rtb);
            this.Name = "frmPrintableReport";
            this.Text = "frmPrintableReport";
            this.Load += new System.EventHandler(this.frmPrintableReport_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtb;
        private System.Windows.Forms.Button btnIDES;
    }
}