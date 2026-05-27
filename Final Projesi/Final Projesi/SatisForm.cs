using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Final_Projesi
{
    public partial class SatisForm : Form
    {
        public SatisForm()
        {
            InitializeComponent();
        }

        private void SatisForm_Load(object sender, EventArgs e)
        {
            Listele();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.GridColor = Color.FromArgb(50, 50, 50);
        }

        // 🔍 FILESTREAM TABLO LİSTELEME
        private void Listele()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID"); dt.Columns.Add("Ürün Adı"); dt.Columns.Add("Stok"); dt.Columns.Add("Satış Fiyatı (TL)"); dt.Columns.Add("Tedarikçi");

            if (!File.Exists("urunler.csv")) return;

            using (FileStream fs = new FileStream("urunler.csv", FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                string satir;
                while ((satir = sr.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(satir))
                    {
                        string[] parca = satir.Split(',');
                        if (parca.Length == 6)
                        {
                            dt.Rows.Add(parca[0], parca[1], parca[2], parca[4], parca[5]);
                        }
                    }
                }
            }
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string satisFiyati = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                lblBirimFiyat.Text = $"Ürün Satış Fiyatı: {satisFiyati} TL";
                ToplamHesapla();
            }
        }

        private void txtAdet_TextChanged(object sender, EventArgs e)
        {
            ToplamHesapla();
        }

        private void ToplamHesapla()
        {
            if (dataGridView1.CurrentRow != null && !string.IsNullOrWhiteSpace(txtAdet.Text))
            {
                double birimFiyat = double.Parse(dataGridView1.CurrentRow.Cells[3].Value.ToString());
                int adet;
                if (int.TryParse(txtAdet.Text.Trim(), out adet) && adet > 0)
                {
                    double toplam = birimFiyat * adet;
                    lblToplamFiyat.Text = $"Toplam Tutar: {toplam:N0} TL";
                }
                else lblToplamFiyat.Text = "Toplam Tutar: 0 TL";
            }
            else lblToplamFiyat.Text = "Toplam Tutar: 0 TL";
        }

        // 💳 FILESTREAM İLE ONLINE SATIŞI ONAYLAMA
        private void btnSatisOnayla_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || string.IsNullOrWhiteSpace(txtAdet.Text))
            {
                MessageBox.Show("Lütfen tablodan satılacak ürünü seçin ve adet girin!", "Uyarı");
                return;
            }

            string urunID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            string urunAd = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            int mevcutStok = int.Parse(dataGridView1.CurrentRow.Cells[2].Value.ToString());
            int satilacakAdet = int.Parse(txtAdet.Text.Trim());

            if (satilacakAdet > mevcutStok)
            {
                MessageBox.Show($"Stok yetersiz! Mevcut Stok: {mevcutStok}");
                return;
            }

            double alisFiyati = 0;
            double satisFiyati = 0;
            List<string> tumUrunler = new List<string>();

            // 1. Ürün bilgilerini FileStream ile tara ve oku
            using (FileStream fsRead = new FileStream("urunler.csv", FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fsRead))
            {
                string satir;
                while ((satir = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;
                    string[] p = satir.Split(',');
                    if (p.Length == 6)
                    {
                        if (p[0] == urunID)
                        {
                            alisFiyati = double.Parse(p[3]);
                            satisFiyati = double.Parse(p[4]);
                            int yeniStok = mevcutStok - satilacakAdet;
                            tumUrunler.Add($"{p[0]},{p[1]},{yeniStok},{p[3]},{p[4]},{p[5]}");
                        }
                        else
                        {
                            tumUrunler.Add(satir);
                        }
                    }
                }
            }

            // 2. satislar.csv dosyasına APPEND moduyla kasayı ekle
            string satisSatiri = $"{urunID},{urunAd},{satilacakAdet},{alisFiyati},{satisFiyati}";
            using (FileStream fsSatis = new FileStream("satislar.csv", FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fsSatis))
            {
                sw.WriteLine(satisSatiri);
            }

            // 3. urunler.csv envanter dosyasını güncel stokla yeniden yaz
            using (FileStream fsUrunYaz = new FileStream("urunler.csv", FileMode.Create, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fsUrunYaz))
            {
                foreach (var u in tumUrunler) sw.WriteLine(u);
            }

            MessageBox.Show("Online Satış Başarıyla Tamamlandı!", "Kirazcı Hırdavat");
            txtAdet.Clear();
            lblToplamFiyat.Text = "Toplam Tutar: 0 TL";
            Listele();
        }
    }
}