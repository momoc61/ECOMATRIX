using ECOMATRIX.Design;
using ECOMATRIX;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciDashboard : Form
    {
        public KullaniciDashboard()
        {
            InitializeComponent();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }

        private void pBYardim_Click(object sender, EventArgs e)
        {
            KullaniciDestek kd = new KullaniciDestek();
            kd.Show();
            this.Hide();

        }

        private void btnHakkimizda_Click(object sender, EventArgs e)
        {
            Hakkimizda h = new Hakkimizda();
            h.Show();
            this.Hide();

        }

        private void btnKarbon_Click(object sender, EventArgs e)
        {
            KullaniciEmisyonlar kka = new KullaniciEmisyonlar();
            kka.Show();
            this.Hide();

        }

        private void btnTuketim_Click(object sender, EventArgs e)
        {
            KullaniciTuketimVerileri ktv = new KullaniciTuketimVerileri();
            ktv.Show();
            this.Hide();

        }

        private void btnAtik_Click(object sender, EventArgs e)
        {
            KullaniciAtikVerileri kav = new KullaniciAtikVerileri();
            kav.Show();
            this.Hide();

        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            KullaniciKullaniciProfili kkp = new KullaniciKullaniciProfili();
            kkp.Show();
            this.Hide();

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            FormGiris fg = new FormGiris();
            fg.Show();
            this.Hide();

        }

        private void KullaniciDashboard_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);

            lblKullaniciAdi.Text = Session.KullaniciAdi;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            KullaniciMakineVeriGiris kmvg = new KullaniciMakineVeriGiris();
            kmvg.Show();
            this.Hide();
        }
    }
}
