namespace Final_Projesi
{
    partial class UrunIslemForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.txtAlisFiyat = new System.Windows.Forms.TextBox();
            this.txtSatisFiyat = new System.Windows.Forms.TextBox();
            this.txtTedarikci = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.lblAlisFiyat = new System.Windows.Forms.Label();
            this.lblSatisFiyat = new System.Windows.Forms.Label();
            this.lblTedarikci = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();

            int baslangicY = 25;
            int artis = 50;

            // ID, Ad, Stok yerleşimleri...
            this.lblID.Text = "Ürün ID:"; this.lblID.Location = new System.Drawing.Point(30, baslangicY); this.lblID.ForeColor = System.Drawing.Color.White;
            this.txtID.Location = new System.Drawing.Point(140, baslangicY); this.txtID.Size = new System.Drawing.Size(180, 27);

            this.lblAd.Text = "Ürün Adı:"; this.lblAd.Location = new System.Drawing.Point(30, baslangicY + artis); this.lblAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(140, baslangicY + artis); this.txtAd.Size = new System.Drawing.Size(180, 27);

            this.lblStok.Text = "Stok Adet:"; this.lblStok.Location = new System.Drawing.Point(30, baslangicY + (artis * 2)); this.lblStok.ForeColor = System.Drawing.Color.White;
            this.txtStok.Location = new System.Drawing.Point(140, baslangicY + (artis * 2)); this.txtStok.Size = new System.Drawing.Size(180, 27);

            // Alış Fiyatı Kutusu
            this.lblAlisFiyat.Text = "Alış Fiyatı:"; this.lblAlisFiyat.Location = new System.Drawing.Point(30, baslangicY + (artis * 3)); this.lblAlisFiyat.ForeColor = System.Drawing.Color.White;
            this.txtAlisFiyat.Location = new System.Drawing.Point(140, baslangicY + (artis * 3)); this.txtAlisFiyat.Size = new System.Drawing.Size(180, 27);

            // Satış Fiyatı Kutusu (YENİ)
            this.lblSatisFiyat.Text = "Satış Fiyatı:"; this.lblSatisFiyat.Location = new System.Drawing.Point(30, baslangicY + (artis * 4)); this.lblSatisFiyat.ForeColor = System.Drawing.Color.White;
            this.txtSatisFiyat.Location = new System.Drawing.Point(140, baslangicY + (artis * 4)); this.txtSatisFiyat.Size = new System.Drawing.Size(180, 27);

            // Tedarikçi Kutusu
            this.lblTedarikci.Text = "Tedarikçi:"; this.lblTedarikci.Location = new System.Drawing.Point(30, baslangicY + (artis * 5)); this.lblTedarikci.ForeColor = System.Drawing.Color.White;
            this.txtTedarikci.Location = new System.Drawing.Point(140, baslangicY + (artis * 5)); this.txtTedarikci.Size = new System.Drawing.Size(180, 27);

            // btnKaydet
            this.btnKaydet.BackColor = System.Drawing.Color.DarkOrange;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(30, baslangicY + (artis * 6));
            this.btnKaydet.Size = new System.Drawing.Size(290, 45);
            this.btnKaydet.Text = "💾 DEĞİŞİKLİKLERİ KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // Form Ayarları
            this.ClientSize = new System.Drawing.Size(360, 410);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblID, this.txtID, this.lblAd, this.txtAd, this.lblStok, this.txtStok, this.lblAlisFiyat, this.txtAlisFiyat, this.lblSatisFiyat, this.txtSatisFiyat, this.lblTedarikci, this.txtTedarikci, this.btnKaydet });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ürün İşlem Paneli";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtID, txtAd, txtStok, txtAlisFiyat, txtSatisFiyat, txtTedarikci;
        private System.Windows.Forms.Label lblID, lblAd, lblStok, lblAlisFiyat, lblSatisFiyat, lblTedarikci;
        private System.Windows.Forms.Button btnKaydet;
    }
}