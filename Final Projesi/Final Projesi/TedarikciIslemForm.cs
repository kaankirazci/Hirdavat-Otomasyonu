using System;
using System.IO;
using System.Windows.Forms;

namespace Final_Projesi
{
    public partial class TedarikciIslemForm : Form
    {
        private TedarikciForm _anaForm;
        public TedarikciIslemForm() { InitializeComponent(); }
        public TedarikciIslemForm(TedarikciForm anaForm) { InitializeComponent(); _anaForm = anaForm; }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAd.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen alanları doldurun!"); return;
            }

            string yeniSatir = $"{txtFirmaAd.Text.Trim()},{txtTelefon.Text.Trim()}";

            // FileStream APPEND Modu ile veri ekleme
            using (FileStream fs = new FileStream("tedarikciler.csv", FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(yeniSatir);
            }

            MessageBox.Show("Tedarikçi başarıyla eklendi!");
            if (_anaForm != null) _anaForm.Listele();
            this.Close();
        }
    }
}