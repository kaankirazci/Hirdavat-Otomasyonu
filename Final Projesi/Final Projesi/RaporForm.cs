using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Final_Projesi
{
    public partial class RaporForm : Form
    {
        public RaporForm()
        {
            InitializeComponent();
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            Hesapla();
        }

        // 🧮 FILESTREAM İLE MALİ ANALİZ MOTORU
        private void Hesapla()
        {
            lstDetaylar.Items.Clear();

            if (!File.Exists("satislar.csv") || new FileInfo("satislar.csv").Length == 0)
            {
                lblSatilanUrun.Text = "Toplam Satılan Ürün: 0 Adet";
                lblKazanc.Text = "Toplam Ciro (Kazanç): 0.00 TL";
                lblKar.Text = "Net Kâr Durumu: 0.00 TL";
                lstDetaylar.Items.Add("Kasa bomboş, henüz satış yok.");
                return;
            }

            int toplamUrun = 0;
            double toplamCiro = 0;
            double toplamMaliyet = 0;
            Dictionary<string, int> urunAdetleri = new Dictionary<string, int>();

            // FileStream ile satışları bayt bayt okuma
            using (FileStream fs = new FileStream("satislar.csv", FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                string satir;
                while ((satir = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;
                    string[] p = satir.Split(',');

                    if (p.Length >= 5)
                    {
                        string urunAd = p[1];
                        int adet = int.Parse(p[2]);
                        double alis = double.Parse(p[3]);
                        double satis = double.Parse(p[4]);

                        toplamUrun += adet;
                        toplamCiro += (satis * adet);
                        toplamMaliyet += (alis * adet);

                        if (urunAdetleri.ContainsKey(urunAd)) urunAdetleri[urunAd] += adet;
                        else urunAdetleri.Add(urunAd, adet);
                    }
                }
            }

            double netKar = toplamCiro - toplamMaliyet;
            lblSatilanUrun.Text = $"Toplam Satılan Ürün: {toplamUrun} Adet";
            lblKazanc.Text = $"Toplam Ciro (Kazanç): {toplamCiro:N2} TL";
            lblKar.Text = $"Net Kâr Durumu: {netKar:N2} TL";

            foreach (var urun in urunAdetleri)
            {
                lstDetaylar.Items.Add($"📦 {urun.Key}: {urun.Value} Adet Satıldı");
            }
        }

        // ♻️ FILESTREAM İLE KASA SIFIRLAMA
        private void btnKasaTemizle_Click(object sender, EventArgs e)
        {
            if (!File.Exists("satislar.csv") || new FileInfo("satislar.csv").Length == 0)
            {
                MessageBox.Show("Temizlenecek satış kaydı zaten yok!");
                return;
            }

            DialogResult onay = MessageBox.Show("Kasa sıfırlansın mı?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                // FileMode.Create modu mevcut dosya içeriğini tamamen boşaltarak sıfırlar kanka
                using (FileStream fs = new FileStream("satislar.csv", FileMode.Create, FileAccess.Write))
                {
                    // Boş bırakarak kapatıyoruz, içi sıfırlanmış oluyor.
                }
                MessageBox.Show("Kasa başarıyla sıfırlandı!");
                Hesapla();
            }
        }
    }
}