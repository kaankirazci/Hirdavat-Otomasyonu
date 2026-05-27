using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Final_Projesi
{
    public partial class UrunForm : Form
    {
        public UrunForm()
        {
            InitializeComponent();
        }

        private void UrunForm_Load(object sender, EventArgs e)
        {
            Listele();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.GridColor = Color.FromArgb(50, 50, 50);
        }

        // 🔍 FILESTREAM İLE SATIR SATIR OKUMA MOTORU
        public void Listele()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Ürün Adı");
            dt.Columns.Add("Stok");
            dt.Columns.Add("Alış Fiyatı");
            dt.Columns.Add("Satış Fiyatı");
            dt.Columns.Add("Tedarikçi");

            if (!File.Exists("urunler.csv"))
            {
                dataGridView1.DataSource = dt;
                lblToplam.Text = "Stok Özeti: 0 Çeşit Ürün";
                return;
            }

            // Hocanın istediği FileStream mimarisi (using bloğu dosya işlemini otomatik kapatır)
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
                            dt.Rows.Add(parca);
                        }
                    }
                }
            }

            dataGridView1.DataSource = dt;
            lblToplam.Text = "Stok Özeti: " + dt.Rows.Count.ToString() + " Çeşit Ürün";
        }

        private void btnUrunEklePencere_Click(object sender, EventArgs e)
        {
            UrunIslemForm uif = new UrunIslemForm(this);
            uif.ShowDialog();
        }

        private void btnUrunDuzenlePencere_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                string ad = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                string stok = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                string alis = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                string satis = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                string ted = dataGridView1.CurrentRow.Cells[5].Value.ToString();

                UrunIslemForm uif = new UrunIslemForm(this, id, ad, stok, alis, satis, ted);
                uif.ShowDialog();
            }
        }

        // 🗑️ FILESTREAM İLE ÜRÜN SİLME MOTORU
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string seciliID = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                string urunAd = dataGridView1.CurrentRow.Cells[1].Value.ToString();

                DialogResult onay = MessageBox.Show($"{urunAd} ürününü silmek istediğinize emin misiniz?", "Ürün Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    List<string> kalacakSatirlar = new List<string>();

                    // Önce mevcut dosyayı FileStream ile okuyup silinmeyecekleri listeye alıyoruz
                    using (FileStream fsRead = new FileStream("urunler.csv", FileMode.Open, FileAccess.Read))
                    using (StreamReader sr = new StreamReader(fsRead))
                    {
                        string satir;
                        while ((satir = sr.ReadLine()) != null)
                        {
                            if (!string.IsNullOrWhiteSpace(satir) && !satir.StartsWith(seciliID + ","))
                            {
                                kalacakSatirlar.Add(satir);
                            }
                        }
                    }

                    // Sonra güncel listeyi FileStream ile dosyayı sıfırlayarak baştan yazıyoruz (Create modu)
                    using (FileStream fsWrite = new FileStream("urunler.csv", FileMode.Create, FileAccess.Write))
                    using (StreamWriter sw = new StreamWriter(fsWrite))
                    {
                        foreach (var s in kalacakSatirlar)
                        {
                            sw.WriteLine(s);
                        }
                    }

                    MessageBox.Show("Ürün başarıyla silindi.", "Kirazcı Hırdavat");
                    Listele();
                }
            }
        }
    }
}