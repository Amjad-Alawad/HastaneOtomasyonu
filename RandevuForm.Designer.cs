namespace HastaneOtomasyonu
{
    partial class RandevuForm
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
            this.listBrans = new System.Windows.Forms.ListBox();
            this.listDoktorlar = new System.Windows.Forms.ListBox();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.txtAD = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.Tarih = new System.Windows.Forms.DateTimePicker();
            this.txtAcıklama = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSaat = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnÇıkış = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBrans
            // 
            this.listBrans.FormattingEnabled = true;
            this.listBrans.ItemHeight = 16;
            this.listBrans.Location = new System.Drawing.Point(12, 44);
            this.listBrans.Name = "listBrans";
            this.listBrans.Size = new System.Drawing.Size(120, 372);
            this.listBrans.TabIndex = 0;
            // 
            // listDoktorlar
            // 
            this.listDoktorlar.FormattingEnabled = true;
            this.listDoktorlar.ItemHeight = 16;
            this.listDoktorlar.Location = new System.Drawing.Point(153, 44);
            this.listDoktorlar.Name = "listDoktorlar";
            this.listDoktorlar.Size = new System.Drawing.Size(120, 372);
            this.listDoktorlar.TabIndex = 1;
            // 
            // txtTC
            // 
            this.txtTC.Location = new System.Drawing.Point(360, 35);
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(200, 22);
            this.txtTC.TabIndex = 2;
            // 
            // txtAD
            // 
            this.txtAD.Location = new System.Drawing.Point(360, 63);
            this.txtAD.Name = "txtAD";
            this.txtAD.Size = new System.Drawing.Size(200, 22);
            this.txtAD.TabIndex = 3;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(566, 36);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(111, 49);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // Tarih
            // 
            this.Tarih.Location = new System.Drawing.Point(360, 91);
            this.Tarih.Name = "Tarih";
            this.Tarih.Size = new System.Drawing.Size(200, 22);
            this.Tarih.TabIndex = 5;
            // 
            // txtAcıklama
            // 
            this.txtAcıklama.Location = new System.Drawing.Point(358, 226);
            this.txtAcıklama.Name = "txtAcıklama";
            this.txtAcıklama.Size = new System.Drawing.Size(200, 193);
            this.txtAcıklama.TabIndex = 6;
            this.txtAcıklama.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(280, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "TC";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(280, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Ad Soyad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Branş";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(150, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Doktorlar";
            // 
            // txtSaat
            // 
            this.txtSaat.FormattingEnabled = true;
            this.txtSaat.ItemHeight = 16;
            this.txtSaat.Location = new System.Drawing.Point(360, 117);
            this.txtSaat.Name = "txtSaat";
            this.txtSaat.Size = new System.Drawing.Size(200, 100);
            this.txtSaat.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(289, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Açıklama";
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(566, 91);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(111, 49);
            this.btnSil.TabIndex = 14;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // btnÇıkış
            // 
            this.btnÇıkış.Location = new System.Drawing.Point(566, 146);
            this.btnÇıkış.Name = "btnÇıkış";
            this.btnÇıkış.Size = new System.Drawing.Size(111, 49);
            this.btnÇıkış.TabIndex = 15;
            this.btnÇıkış.Text = "Çıkış";
            this.btnÇıkış.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(280, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "Tarih";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(280, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Saat Aralığı";
            // 
            // RandevuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnÇıkış);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtSaat);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAcıklama);
            this.Controls.Add(this.Tarih);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtAD);
            this.Controls.Add(this.txtTC);
            this.Controls.Add(this.listDoktorlar);
            this.Controls.Add(this.listBrans);
            this.Name = "RandevuForm";
            this.Text = "RandevuForm";
            this.Load += new System.EventHandler(this.RandevuForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBrans;
        private System.Windows.Forms.ListBox listDoktorlar;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.TextBox txtAD;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DateTimePicker Tarih;
        private System.Windows.Forms.RichTextBox txtAcıklama;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox txtSaat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnÇıkış;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}