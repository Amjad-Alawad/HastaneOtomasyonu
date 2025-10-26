namespace HastaneOtomasyonu
{
    partial class SplashScreen
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.SekreterBox = new System.Windows.Forms.PictureBox();
            this.DoktorBox = new System.Windows.Forms.PictureBox();
            this.HastaBox = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.SekreterBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DoktorBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HastaBox)).BeginInit();
            this.SuspendLayout();
            // 
            // SekreterBox
            // 
            this.SekreterBox.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.SekreterBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SekreterBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SekreterBox.Image = global::HastaneOtomasyonu.Properties.Resources.Sekreter;
            this.SekreterBox.Location = new System.Drawing.Point(531, 203);
            this.SekreterBox.Name = "SekreterBox";
            this.SekreterBox.Size = new System.Drawing.Size(169, 157);
            this.SekreterBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.SekreterBox.TabIndex = 2;
            this.SekreterBox.TabStop = false;
            this.SekreterBox.Click += new System.EventHandler(this.SekreterBox_Click);
            // 
            // DoktorBox
            // 
            this.DoktorBox.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.DoktorBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DoktorBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DoktorBox.Image = global::HastaneOtomasyonu.Properties.Resources.Doktor;
            this.DoktorBox.Location = new System.Drawing.Point(297, 203);
            this.DoktorBox.Name = "DoktorBox";
            this.DoktorBox.Size = new System.Drawing.Size(169, 157);
            this.DoktorBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.DoktorBox.TabIndex = 1;
            this.DoktorBox.TabStop = false;
            this.DoktorBox.Click += new System.EventHandler(this.DoktorBox_Click);
            // 
            // HastaBox
            // 
            this.HastaBox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.HastaBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.HastaBox.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.HastaBox.Image = global::HastaneOtomasyonu.Properties.Resources.Hasta;
            this.HastaBox.Location = new System.Drawing.Point(58, 203);
            this.HastaBox.Name = "HastaBox";
            this.HastaBox.Size = new System.Drawing.Size(169, 157);
            this.HastaBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.HastaBox.TabIndex = 0;
            this.HastaBox.TabStop = false;
            this.HastaBox.Click += new System.EventHandler(this.HastaBox_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(69, 374);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 36);
            this.label1.TabIndex = 3;
            this.label1.Text = "Randevu";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(310, 374);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 36);
            this.label2.TabIndex = 4;
            this.label2.Text = "DOKTOR";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(527, 374);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(195, 36);
            this.label3.TabIndex = 5;
            this.label3.Text = "SEKRETER";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(288, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 36);
            this.label4.TabIndex = 6;
            this.label4.Text = "HOŞGELDİNİZ";
            // 
            // SplashScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SekreterBox);
            this.Controls.Add(this.DoktorBox);
            this.Controls.Add(this.HastaBox);
            this.Name = "SplashScreen";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.SplashScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SekreterBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DoktorBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HastaBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox HastaBox;
        private System.Windows.Forms.PictureBox DoktorBox;
        private System.Windows.Forms.PictureBox SekreterBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

    }
}

