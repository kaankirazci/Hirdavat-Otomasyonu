namespace Final_Projesi
{
    partial class TedarikciIslemForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFirmaAd = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblFirmaAd = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblFirmaAd
            this.lblFirmaAd.Text = "Firma Adı:";
            this.lblFirmaAd.ForeColor = System.Drawing.Color.White;
            this.lblFirmaAd.Location = new System.Drawing.Point(30, 40);

            // txtFirmaAd
            this.txtFirmaAd.Location = new System.Drawing.Point(130, 40);
            this.txtFirmaAd.Size = new System.Drawing.Size(180, 27);

            // lblTelefon
            this.lblTelefon.Text = "Telefon:";
            this.lblTelefon.ForeColor = System.Drawing.Color.White;
            this.lblTelefon.Location = new System.Drawing.Point(30, 90);

            // txtTelefon
            this.txtTelefon.Location = new System.Drawing.Point(130, 90);
            this.txtTelefon.Size = new System.Drawing.Size(180, 27);

            // btnKaydet
            this.btnKaydet.BackColor = System.Drawing.Color.DarkOrange;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(30, 150);
            this.btnKaydet.Size = new System.Drawing.Size(280, 45);
            this.btnKaydet.Text = "💾 TEDARİKÇİYİ KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // TedarikciIslemForm Ayarları
            this.ClientSize = new System.Drawing.Size(350, 230);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblFirmaAd, this.txtFirmaAd, this.lblTelefon, this.txtTelefon, this.btnKaydet });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yeni Tedarikçi Ekle";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtFirmaAd;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblFirmaAd;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Button btnKaydet;
    }
}