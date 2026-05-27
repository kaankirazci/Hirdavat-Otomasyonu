using System;
using System.Windows.Forms;

namespace Final_Projesi
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void btnUrunGit_Click(object sender, EventArgs e)
        {
            UrunForm uf = new UrunForm();
            uf.ShowDialog();
        }

        private void btnTedarikciGit_Click(object sender, EventArgs e)
        {
            TedarikciForm tf = new TedarikciForm();
            tf.ShowDialog();
        }

        private void btnSatisGit_Click(object sender, EventArgs e)
        {
            SatisForm sf = new SatisForm();
            sf.ShowDialog();
        }

        private void btnRaporGit_Click(object sender, EventArgs e)
        {
            RaporForm rf = new RaporForm();
            rf.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}