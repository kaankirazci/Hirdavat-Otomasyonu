using System;
using System.IO;
using System.Windows.Forms;

namespace Final_Projesi 
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "kullanicilar.csv";

            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("Hata: kullanicilar.csv dosyası bulunamadı!");
                return;
            }

            // Dosyadaki tüm satırları oku
            string[] satirlar = File.ReadAllLines(dosyaYolu);

            foreach (string satir in satirlar)
            {
                // Satır boşsa atla
                if (string.IsNullOrWhiteSpace(satir)) continue;

                // Satırı virgüle göre ayır
                string[] parcalar = satir.Split(',');

                if (parcalar.Length >= 2)
                {
                    // .Trim() kullanarak sağdaki/soldaki tüm gizli boşlukları ve ENTER karakterlerini sileriz
                    string dosyaKullanici = parcalar[0].Trim();
                    string dosyaSifre = parcalar[1].Trim();

                    string girilenKullanici = txtKullanici.Text.Trim();
                    string girilenSifre = txtSifre.Text.Trim();

                    // Karşılaştırma yap
                    if (girilenKullanici == dosyaKullanici && girilenSifre == dosyaSifre)
                    {
                        AnaForm ana = new AnaForm();
                        ana.Show();
                        this.Hide();
                        return; // Giriş başarılı, metottan çık
                    }
                }
            }

            // Döngü bitti ve eşleşme bulunamadıysa:
            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}