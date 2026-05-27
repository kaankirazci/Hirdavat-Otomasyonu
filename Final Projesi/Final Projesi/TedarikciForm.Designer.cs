namespace Final_Projesi
{
    partial class TedarikciForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSol = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnTedarikciEkle = new System.Windows.Forms.Button();
            this.btnTedarikciSil = new System.Windows.Forms.Button();
            this.dgvTedarikciler = new System.Windows.Forms.DataGridView();
            this.pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).BeginInit();
            this.SuspendLayout();

            // pnlSol
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlSol.Controls.Add(this.lblBaslik);
            this.pnlSol.Controls.Add(this.btnTedarikciEkle);
            this.pnlSol.Controls.Add(this.btnTedarikciSil);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Size = new System.Drawing.Size(220, 450);

            // lblBaslik
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBaslik.Location = new System.Drawing.Point(0, 20);
            this.lblBaslik.Size = new System.Drawing.Size(220, 30);
            this.lblBaslik.Text = "KİRAZCI HIRDAVAT";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnTedarikciEkle (Düzeltilen İsim)
            this.btnTedarikciEkle.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTedarikciEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTedarikciEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTedarikciEkle.ForeColor = System.Drawing.Color.White;
            this.btnTedarikciEkle.Location = new System.Drawing.Point(20, 100);
            this.btnTedarikciEkle.Name = "btnTedarikciEkle";
            this.btnTedarikciEkle.Size = new System.Drawing.Size(180, 50);
            this.btnTedarikciEkle.Text = "➕ TEDARİKÇİ EKLE";
            this.btnTedarikciEkle.Click += new System.EventHandler(this.btnTedarikciEkle_Click);

            // btnTedarikciSil (Düzeltilen İsim)
            this.btnTedarikciSil.BackColor = System.Drawing.Color.Crimson;
            this.btnTedarikciSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTedarikciSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTedarikciSil.ForeColor = System.Drawing.Color.White;
            this.btnTedarikciSil.Location = new System.Drawing.Point(20, 170);
            this.btnTedarikciSil.Name = "btnTedarikciSil";
            this.btnTedarikciSil.Size = new System.Drawing.Size(180, 50);
            this.btnTedarikciSil.Text = "🗑️ TEDARİKÇİ SİL";
            this.btnTedarikciSil.Click += new System.EventHandler(this.btnTedarikciSil_Click);

            // dgvTedarikciler
            this.dgvTedarikciler.BackgroundColor = System.Drawing.Color.White;
            this.dgvTedarikciler.Location = new System.Drawing.Point(240, 20);
            this.dgvTedarikciler.Size = new System.Drawing.Size(535, 400);

            // TedarikciForm
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvTedarikciler);
            this.Controls.Add(this.pnlSol);
            this.Name = "TedarikciForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kirazcı Hırdavat - Tedarikçi Yönetim Sistemi";
            this.Load += new System.EventHandler(this.TedarikciForm_Load);
            this.pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnTedarikciEkle;
        private System.Windows.Forms.Button btnTedarikciSil;
        private System.Windows.Forms.DataGridView dgvTedarikciler;
    }
}