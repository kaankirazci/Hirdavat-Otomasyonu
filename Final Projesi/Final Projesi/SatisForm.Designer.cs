namespace Final_Projesi
{
    partial class SatisForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.btnSatisOnayla = new System.Windows.Forms.Button();
            this.pnlSatisKutusu = new System.Windows.Forms.Panel();
            this.lblToplamFiyat = new System.Windows.Forms.Label();
            this.lblBirimFiyat = new System.Windows.Forms.Label();
            this.lblPanelBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlSatisKutusu.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1 (Ürün Listesi Tablosu)
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(25, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(750, 230);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // pnlSatisKutusu (Alt Kontrol Paneli)
            // 
            this.pnlSatisKutusu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.pnlSatisKutusu.Controls.Add(this.lblToplamFiyat);
            this.pnlSatisKutusu.Controls.Add(this.lblBirimFiyat);
            this.pnlSatisKutusu.Controls.Add(this.lblPanelBaslik);
            this.pnlSatisKutusu.Controls.Add(this.lblAdet);
            this.pnlSatisKutusu.Controls.Add(this.txtAdet);
            this.pnlSatisKutusu.Controls.Add(this.btnSatisOnayla);
            this.pnlSatisKutusu.Location = new System.Drawing.Point(25, 275);
            this.pnlSatisKutusu.Name = "pnlSatisKutusu";
            this.pnlSatisKutusu.Size = new System.Drawing.Size(750, 170);
            this.pnlSatisKutusu.TabIndex = 1;
            // 
            // lblPanelBaslik
            // 
            this.lblPanelBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPanelBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblPanelBaslik.Location = new System.Drawing.Point(20, 12);
            this.lblPanelBaslik.Name = "lblPanelBaslik";
            this.lblPanelBaslik.Size = new System.Drawing.Size(200, 25);
            this.lblPanelBaslik.Text = "🛍️ Sipariş & Ödeme Paneli";
            // 
            // lblBirimFiyat (Ürünün Tekli Satış Fiyatı)
            // 
            this.lblBirimFiyat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBirimFiyat.ForeColor = System.Drawing.Color.Gold;
            this.lblBirimFiyat.Location = new System.Drawing.Point(20, 48);
            this.lblBirimFiyat.Name = "lblBirimFiyat";
            this.lblBirimFiyat.Size = new System.Drawing.Size(280, 30);
            this.lblBirimFiyat.Text = "Ürün Satış Fiyatı: --- TL";
            // 
            // lblToplamFiyat (Dinamik Toplam Tutar Yazısı)
            // 
            this.lblToplamFiyat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblToplamFiyat.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblToplamFiyat.Location = new System.Drawing.Point(20, 85);
            this.lblToplamFiyat.Name = "lblToplamFiyat";
            this.lblToplamFiyat.Size = new System.Drawing.Size(280, 35);
            this.lblToplamFiyat.Text = "Toplam Tutar: 0 TL";
            // 
            // lblAdet
            // 
            this.lblAdet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAdet.ForeColor = System.Drawing.Color.White;
            this.lblAdet.Location = new System.Drawing.Point(20, 132);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(120, 25);
            this.lblAdet.Text = "Satış Adedi:";
            // 
            // txtAdet
            // 
            this.txtAdet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(52)))));
            this.txtAdet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAdet.ForeColor = System.Drawing.Color.White;
            this.txtAdet.Location = new System.Drawing.Point(150, 130);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(140, 32);
            this.txtAdet.TabIndex = 2;
            this.txtAdet.TextChanged += new System.EventHandler(this.txtAdet_TextChanged);
            // 
            // btnSatisOnayla (Online Satış Tetikleyici)
            // 
            this.btnSatisOnayla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnSatisOnayla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSatisOnayla.FlatAppearance.BorderSize = 0;
            this.btnSatisOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisOnayla.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSatisOnayla.ForeColor = System.Drawing.Color.White;
            this.btnSatisOnayla.Location = new System.Drawing.Point(320, 48);
            this.btnSatisOnayla.Name = "btnSatisOnayla";
            this.btnSatisOnayla.Size = new System.Drawing.Size(410, 114);
            this.btnSatisOnayla.Text = "💳 ONLINE SATIŞI TAMAMLA";
            this.btnSatisOnayla.UseVisualStyleBackColor = false;
            this.btnSatisOnayla.Click += new System.EventHandler(this.btnSatisOnayla_Click);
            // 
            // SatisForm Genel Pencere Özellikleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.pnlSatisKutusu);
            this.Controls.Add(this.dataGridView1);
            this.Name = "SatisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KİRAZCI HIRDAVAT - Yeni Nesil Satış Otomasyonu";
            this.Load += new System.EventHandler(this.SatisForm_Load);
            this.pnlSatisKutusu.ResumeLayout(false);
            this.pnlSatisKutusu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.Button btnSatisOnayla;
        private System.Windows.Forms.Panel pnlSatisKutusu;
        private System.Windows.Forms.Label lblPanelBaslik;
        private System.Windows.Forms.Label lblBirimFiyat;
        private System.Windows.Forms.Label lblToplamFiyat;
    }
}