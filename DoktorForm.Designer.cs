namespace HastaneOtomasyonu
{
    partial class DoktorForm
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
            this.dgRandevu = new System.Windows.Forms.DataGridView();
            this.btnRandevu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgRandevu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgRandevu
            // 
            this.dgRandevu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgRandevu.Location = new System.Drawing.Point(37, 257);
            this.dgRandevu.Name = "dgRandevu";
            this.dgRandevu.RowHeadersWidth = 51;
            this.dgRandevu.RowTemplate.Height = 24;
            this.dgRandevu.Size = new System.Drawing.Size(405, 163);
            this.dgRandevu.TabIndex = 0;
            // 
            // btnRandevu
            // 
            this.btnRandevu.Location = new System.Drawing.Point(499, 272);
            this.btnRandevu.Name = "btnRandevu";
            this.btnRandevu.Size = new System.Drawing.Size(132, 62);
            this.btnRandevu.TabIndex = 1;
            this.btnRandevu.Text = "Randevu Göster";
            this.btnRandevu.UseVisualStyleBackColor = true;
            this.btnRandevu.Click += new System.EventHandler(this.btnRandevu_Click);
            // 
            // DoktorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRandevu);
            this.Controls.Add(this.dgRandevu);
            this.Name = "DoktorForm";
            this.Text = "DoktorForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgRandevu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgRandevu;
        private System.Windows.Forms.Button btnRandevu;
    }
}