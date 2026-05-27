namespace Final_Projesi
{
    partial class UrunForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSolMenu = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnUrunEklePencere = new System.Windows.Forms.Button();
            this.btnUrunDuzenlePencere = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblToplam = new System.Windows.Forms.Label();
            this.pnlSolMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSolMenu
            // 
            this.pnlSolMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlSolMenu.Controls.Add(this.lblBaslik);
            this.pnlSolMenu.Controls.Add(this.btnUrunEklePencere);
            this.pnlSolMenu.Controls.Add(this.btnUrunDuzenlePencere);
            this.pnlSolMenu.Controls.Add(this.btnSil);
            this.pnlSolMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSolMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlSolMenu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSolMenu.Name = "pnlSolMenu";
            this.pnlSolMenu.Size = new System.Drawing.Size(270, 588);
            this.pnlSolMenu.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBaslik.Location = new System.Drawing.Point(0, 25);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(270, 38);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KİRAZCI HIRDAVAT";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnUrunEklePencere
            // 
            this.btnUrunEklePencere.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnUrunEklePencere.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUrunEklePencere.FlatAppearance.BorderSize = 0;
            this.btnUrunEklePencere.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunEklePencere.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUrunEklePencere.ForeColor = System.Drawing.Color.White;
            this.btnUrunEklePencere.Location = new System.Drawing.Point(17, 112);
            this.btnUrunEklePencere.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUrunEklePencere.Name = "btnUrunEklePencere";
            this.btnUrunEklePencere.Size = new System.Drawing.Size(236, 62);
            this.btnUrunEklePencere.TabIndex = 1;
            this.btnUrunEklePencere.Text = "➕ YENİ ÜRÜN EKLE";
            this.btnUrunEklePencere.UseVisualStyleBackColor = false;
            this.btnUrunEklePencere.Click += new System.EventHandler(this.btnUrunEklePencere_Click);
            // 
            // btnUrunDuzenlePencere
            // 
            this.btnUrunDuzenlePencere.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnUrunDuzenlePencere.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUrunDuzenlePencere.FlatAppearance.BorderSize = 0;
            this.btnUrunDuzenlePencere.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunDuzenlePencere.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUrunDuzenlePencere.ForeColor = System.Drawing.Color.White;
            this.btnUrunDuzenlePencere.Location = new System.Drawing.Point(17, 194);
            this.btnUrunDuzenlePencere.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUrunDuzenlePencere.Name = "btnUrunDuzenlePencere";
            this.btnUrunDuzenlePencere.Size = new System.Drawing.Size(236, 62);
            this.btnUrunDuzenlePencere.TabIndex = 2;
            this.btnUrunDuzenlePencere.Text = "✏️ ÜRÜNÜ DÜZENLE";
            this.btnUrunDuzenlePencere.UseVisualStyleBackColor = false;
            this.btnUrunDuzenlePencere.Click += new System.EventHandler(this.btnUrunDuzenlePencere_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Crimson;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(17, 275);
            this.btnSil.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(236, 62);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "🗑️ ÜRÜNÜ SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(292, 25);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(596, 475);
            this.dataGridView1.TabIndex = 1;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblToplam.Location = new System.Drawing.Point(292, 525);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(299, 32);
            this.lblToplam.TabIndex = 0;
            this.lblToplam.Text = "Stok Özeti: --- Çeşit Ürün";
            // 
            // UrunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(900, 588);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pnlSolMenu);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UrunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kirazcı Hırdavat - Envanter Yönetim Paneli";
            this.Load += new System.EventHandler(this.UrunForm_Load);
            this.pnlSolMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlSolMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnUrunEklePencere;
        private System.Windows.Forms.Button btnUrunDuzenlePencere;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblToplam;
    }
}