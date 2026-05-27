using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Final_Projesi
{
    public partial class UrunIslemForm : Form
    {
        private string _mod = "EKLE";
        private string _eskiID = "";
        private UrunForm _anaForm;

        public UrunIslemForm() { InitializeComponent(); }

        public UrunIslemForm(UrunForm anaForm)
        {
            InitializeComponent();
            _anaForm = anaForm;
            _mod = "EKLE";
        }

        public UrunIslemForm(UrunForm anaForm, string id, string ad, string stok, string alis, string satis, string tedarikci)
        {
            InitializeComponent();
            _anaForm = anaForm;
            _mod = "DUZENLE";
            _eskiID = id;

            txtID.Text = id; txtAd.Text = ad; txtStok.Text = stok;
            txtAlisFiyat.Text = alis; txtSatisFiyat.Text = satis; txtTedarikci.Text = tedarikci;
            txtID.ReadOnly = true;
        }

        // 💾 FILESTREAM İLE EKLEME VE GÜNCELLEME MOTORU
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string yeniSatir = $"{txtID.Text.Trim()},{txtAd.Text.Trim()},{txtStok.Text.Trim()},{txtAlisFiyat.Text.Trim()},{txtSatisFiyat.Text.Trim()},{txtTedarikci.Text.Trim()}";

            if (_mod == "EKLE")
            {
                // FileMode.Append ile dosyanın en alt satırına güvenle ekleme yapıyoruz
                using (FileStream fs = new FileStream("urunler.csv", FileMode.Append, FileAccess.Write))
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.WriteLine(yeniSatir);
                }
            }
            else if (_mod == "DUZENLE")
            {
                List<string> satirlar = new List<string>();

                // Dosyayı oku ve değiştireceğimiz satırı güncelle
                using (FileStream fsRead = new FileStream("urunler.csv", FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fsRead))
                {
                    string satir;
                    while ((satir = sr.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(satir))
                        {
                            if (satir.StartsWith(_eskiID + ","))
                                satirlar.Add(yeniSatir); // Eski veriyi yenisiyle ez
                            else
                                satirlar.Add(satir);
                        }
                    }
                }

                // Güncel listeyi dosyaya geri kus
                using (FileStream fsWrite = new FileStream("urunler.csv", FileMode.Create, FileAccess.Write))
                using (StreamWriter sw = new StreamWriter(fsWrite))
                {
                    foreach (var s in satirlar)
                    {
                        sw.WriteLine(s);
                    }
                }
            }

            if (_anaForm != null) _anaForm.Listele();
            this.Close();
        }
    }
}