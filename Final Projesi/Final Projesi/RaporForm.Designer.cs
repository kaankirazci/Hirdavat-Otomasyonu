namespace Final_Projesi
{
    partial class RaporForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSatilanUrun = new System.Windows.Forms.Label();
            this.lblKazanc = new System.Windows.Forms.Label();
            this.lblKar = new System.Windows.Forms.Label();
            this.btnKasaTemizle = new System.Windows.Forms.Button();
            this.lstDetaylar = new System.Windows.Forms.ListBox();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSatilanUrun
            // 
            this.lblSatilanUrun.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSatilanUrun.ForeColor = System.Drawing.Color.White;
            this.lblSatilanUrun.Location = new System.Drawing.Point(35, 25);
            this.lblSatilanUrun.Name = "lblSatilanUrun";
            this.lblSatilanUrun.Size = new System.Drawing.Size(400, 35);
            this.lblSatilanUrun.Text = "Toplam Satılan Ürün: 0 Adet";
            // 
            // lblKazanc
            // 
            this.lblKazanc.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKazanc.ForeColor = System.Drawing.Color.Gold;
            this.lblKazanc.Location = new System.Drawing.Point(35, 75);
            this.lblKazanc.Name = "lblKazanc";
            this.lblKazanc.Size = new System.Drawing.Size(400, 35);
            this.lblKazanc.Text = "Toplam Ciro (Kazanç): 0.00 TL";
            // 
            // lblKar
            // 
            this.lblKar.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblKar.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblKar.Location = new System.Drawing.Point(35, 125);
            this.lblKar.Name = "lblKar";
            this.lblKar.Size = new System.Drawing.Size(400, 45);
            this.lblKar.Text = "Net Kâr Durumu: 0.00 TL";
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblDetayBaslik.Location = new System.Drawing.Point(35, 185);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(400, 25);
            this.lblDetayBaslik.Text = "📊 Ürün Bazlı Satış Detayları:";
            // 
            // lstDetaylar (Ürünlerin Adetleriyle Listeleneceği Alan)
            // 
            this.lstDetaylar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lstDetaylar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstDetaylar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lstDetaylar.ForeColor = System.Drawing.Color.White;
            this.lstDetaylar.FormattingEnabled = true;
            this.lstDetaylar.ItemHeight = 25;
            this.lstDetaylar.Location = new System.Drawing.Point(40, 220);
            this.lstDetaylar.Name = "lstDetaylar";
            this.lstDetaylar.Size = new System.Drawing.Size(390, 150);
            this.lstDetaylar.TabIndex = 4;
            // 
            // btnKasaTemizle
            // 
            this.btnKasaTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnKasaTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKasaTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKasaTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKasaTemizle.ForeColor = System.Drawing.Color.White;
            this.btnKasaTemizle.Location = new System.Drawing.Point(40, 395);
            this.btnKasaTemizle.Name = "btnKasaTemizle";
            this.btnKasaTemizle.Size = new System.Drawing.Size(390, 45);
            this.btnKasaTemizle.Text = "♻️ KASA VERİLERİNİ SIFIRLA / TEMİZLE";
            this.btnKasaTemizle.UseVisualStyleBackColor = false;
            this.btnKasaTemizle.Click += new System.EventHandler(this.btnKasaTemizle_Click);
            // 
            // RaporForm (Sığması için yüksekliği 290'dan 480'e çıkardık kanka)
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(470, 470);
            this.Controls.Add(this.lblDetayBaslik);
            this.Controls.Add(this.lstDetaylar);
            this.Controls.Add(this.lblSatilanUrun);
            this.Controls.Add(this.lblKazanc);
            this.Controls.Add(this.lblKar);
            this.Controls.Add(this.btnKasaTemizle);
            this.Name = "RaporForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KİRAZCI HIRDAVAT - Gelişmiş Mali Rapor Paneli";
            this.Load += new System.EventHandler(this.RaporForm_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblSatilanUrun;
        private System.Windows.Forms.Label lblKazanc;
        private System.Windows.Forms.Label lblKar;
        private System.Windows.Forms.Button btnKasaTemizle;
        private System.Windows.Forms.ListBox lstDetaylar;
        private System.Windows.Forms.Label lblDetayBaslik;
    }
}