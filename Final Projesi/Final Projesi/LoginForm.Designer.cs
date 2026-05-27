namespace Final_Projesi
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMerkez = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.pnlMerkez.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlMerkez (Tüm nesneleri bir arada tutan ve ortalayan panel)
            // 
            this.pnlMerkez.Anchor = System.Windows.Forms.AnchorStyles.None; // Ekranda hep ortada kalmasını sağlar
            this.pnlMerkez.Controls.Add(this.lblBaslik);
            this.pnlMerkez.Controls.Add(this.lblKullanici);
            this.pnlMerkez.Controls.Add(this.txtKullanici);
            this.pnlMerkez.Controls.Add(this.lblSifre);
            this.pnlMerkez.Controls.Add(this.txtSifre);
            this.pnlMerkez.Controls.Add(this.btnGiris);
            this.pnlMerkez.Location = new System.Drawing.Point(100, 50);
            this.pnlMerkez.Name = "pnlMerkez";
            this.pnlMerkez.Size = new System.Drawing.Size(400, 300);

            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top; // En üste yayılır
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(400, 60);
            this.lblBaslik.Text = "KİRAZCI HIRDAVAT";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblKullanici
            // 
            this.lblKullanici.ForeColor = System.Drawing.Color.White;
            this.lblKullanici.Location = new System.Drawing.Point(50, 85);
            this.lblKullanici.Text = "Kullanıcı Adı:";

            // 
            // txtKullanici
            // 
            this.txtKullanici.Location = new System.Drawing.Point(150, 82);
            this.txtKullanici.Size = new System.Drawing.Size(200, 27);

            // 
            // lblSifre
            // 
            this.lblSifre.ForeColor = System.Drawing.Color.White;
            this.lblSifre.Location = new System.Drawing.Point(50, 135);
            this.lblSifre.Text = "Şifre:";

            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(150, 132);
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(200, 27);

            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.OrangeRed;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(50, 190);
            this.btnGiris.Size = new System.Drawing.Size(300, 50);
            this.btnGiris.Text = "SİSTEME GİRİŞ YAP";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(600, 400); // Başlangıç boyutu
            this.Controls.Add(this.pnlMerkez);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hırdavatçı Giriş Paneli";
            this.pnlMerkez.ResumeLayout(false);
            this.pnlMerkez.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlMerkez;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
    }
}