using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Final_Projesi
{
    public partial class TedarikciForm : Form
    {
        public TedarikciForm() { InitializeComponent(); }

        private void TedarikciForm_Load(object sender, EventArgs e)
        {
            Listele();
            dgvTedarikciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTedarikciler.AllowUserToAddRows = false;
            dgvTedarikciler.RowHeadersVisible = false;
            dgvTedarikciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTedarikciler.ReadOnly = true;
            dgvTedarikciler.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dgvTedarikciler.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        public void Listele()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Firma Adı"); dt.Columns.Add("Telefon");

            if (!File.Exists("tedarikciler.csv")) { dgvTedarikciler.DataSource = dt; return; }

            using (FileStream fs = new FileStream("tedarikciler.csv", FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                string satir;
                while ((satir = sr.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(satir))
                    {
                        string[] parca = satir.Split(',');
                        if (parca.Length == 2) dt.Rows.Add(parca);
                    }
                }
            }
            dgvTedarikciler.DataSource = dt;
        }

        private void btnTedarikciEkle_Click(object sender, EventArgs e)
        {
            TedarikciIslemForm tif = new TedarikciIslemForm(this);
            tif.ShowDialog();
        }

        private void btnTedarikciSil_Click(object sender, EventArgs e)
        {
            if (dgvTedarikciler.CurrentRow != null)
            {
                string seciliFirmaAd = dgvTedarikciler.CurrentRow.Cells[0].Value.ToString();
                DialogResult secim = MessageBox.Show($"{seciliFirmaAd} silinsin mi?", "Onay", MessageBoxButtons.YesNo);

                if (secim == DialogResult.Yes && File.Exists("tedarikciler.csv"))
                {
                    List<string> kalacaklar = new List<string>();
                    using (FileStream fs = new FileStream("tedarikciler.csv", FileMode.Open, FileAccess.Read))
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        string s;
                        while ((s = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(s) && !s.StartsWith(seciliFirmaAd + ",")) kalacaklar.Add(s);
                        }
                    }

                    using (FileStream fsWrite = new FileStream("tedarikciler.csv", FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fsWrite))
                    {
                        foreach (var k in kalacaklar) sw.WriteLine(k);
                    }
                    MessageBox.Show("Tedarikçi Silindi.");
                    Listele();
                }
            }
        }
    }
}