namespace Final_Projesi
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.btnUrunGit = new System.Windows.Forms.Button();
            this.btnTedarikciGit = new System.Windows.Forms.Button();
            this.btnSatisGit = new System.Windows.Forms.Button();
            this.btnRaporGit = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlMenu (Merkezi Panel)
            // 
            this.pnlMenu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlMenu.Controls.Add(this.lblBaslik);
            this.pnlMenu.Controls.Add(this.lblAltBaslik);
            this.pnlMenu.Controls.Add(this.btnUrunGit);
            this.pnlMenu.Controls.Add(this.btnTedarikciGit);
            this.pnlMenu.Controls.Add(this.btnSatisGit);
            this.pnlMenu.Controls.Add(this.btnRaporGit);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Location = new System.Drawing.Point(100, 20);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(400, 480);

            // 
            // lblBaslik
            // 
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(400, 50);
            this.lblBaslik.Text = "KİRAZCI HIRDAVAT";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.Gray;
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 50);
            this.lblAltBaslik.Size = new System.Drawing.Size(400, 25);
            this.lblAltBaslik.Text = "Güvenilir Kalite, Profesyonel Çözümler";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // btnUrunGit (Ürün Yönetimi)
            // 
            this.btnUrunGit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnUrunGit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunGit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUrunGit.ForeColor = System.Drawing.Color.White;
            this.btnUrunGit.Location = new System.Drawing.Point(50, 90);
            this.btnUrunGit.Size = new System.Drawing.Size(300, 55);
            this.btnUrunGit.Text = "📦 ÜRÜN YÖNETİMİ";
            this.btnUrunGit.Click += new System.EventHandler(this.btnUrunGit_Click);

            // 
            // btnTedarikciGit (Tedarikçi Yönetimi)
            // 
            this.btnTedarikciGit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnTedarikciGit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTedarikciGit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTedarikciGit.ForeColor = System.Drawing.Color.White;
            this.btnTedarikciGit.Location = new System.Drawing.Point(50, 160);
            this.btnTedarikciGit.Size = new System.Drawing.Size(300, 55);
            this.btnTedarikciGit.Text = "🤝 TEDARİKÇİ YÖNETİMİ";
            this.btnTedarikciGit.Click += new System.EventHandler(this.btnTedarikciGit_Click);

            // 
            // btnSatisGit (Ürün Satış Ekranı)
            // 
            this.btnSatisGit.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSatisGit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisGit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSatisGit.ForeColor = System.Drawing.Color.White;
            this.btnSatisGit.Location = new System.Drawing.Point(50, 230);
            this.btnSatisGit.Size = new System.Drawing.Size(300, 55);
            this.btnSatisGit.Text = "🛒 ÜRÜN SATIŞ YAP";
            this.btnSatisGit.Click += new System.EventHandler(this.btnSatisGit_Click);

            // 
            // btnRaporGit (Kasa & Raporlar)
            // 
            this.btnRaporGit.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRaporGit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporGit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRaporGit.ForeColor = System.Drawing.Color.White;
            this.btnRaporGit.Location = new System.Drawing.Point(50, 300);
            this.btnRaporGit.Size = new System.Drawing.Size(300, 55);
            this.btnRaporGit.Text = "📊 KASA & RAPORLAR";
            this.btnRaporGit.Click += new System.EventHandler(this.btnRaporGit_Click);

            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(50, 385);
            this.btnCikis.Size = new System.Drawing.Size(300, 45);
            this.btnCikis.Text = "🚪 GÜVENLİ ÇIKIŞ";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(600, 520);
            this.Controls.Add(this.pnlMenu);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KİRAZCI HIRDAVAT - Yönetim Paneli";
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnUrunGit;
        private System.Windows.Forms.Button btnTedarikciGit;
        private System.Windows.Forms.Button btnSatisGit;
        private System.Windows.Forms.Button btnRaporGit;
        private System.Windows.Forms.Button btnCikis;
    }
}