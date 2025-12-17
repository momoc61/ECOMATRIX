using ECOMATRIX.Admin;
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnOnayKuyrugu_Click(object sender, EventArgs e)
        {
            AdminOnayKuyrugu aok = new AdminOnayKuyrugu();
            aok.Show();
            this.Hide();
        }

        private void btnLogKayit_Click(object sender, EventArgs e)
        {
            LogKayitlari lg = new LogKayitlari();
            lg.Show();
            this.Hide();
        }

        private void btnTedarikci_Click(object sender, EventArgs e)
        {
            TedarkiciYonetim ty = new TedarkiciYonetim();
            ty.Show();
            this.Hide();
        }

        private void btnMakineZimmetleme_Click(object sender, EventArgs e)
        {
            MakineZimmetleme mz = new MakineZimmetleme();
            mz.Show();
            this.Hide();

        }

        private void btnRaporlama_Click(object sender, EventArgs e)
        {
            AdminRaporlama ar = new AdminRaporlama();
            ar.Show();
            this.Hide();
        }

        private void btnYesilSkor_Click(object sender, EventArgs e)
        {
            YesilSkorKarti ysk = new YesilSkorKarti();
            ysk.Show();
            this.Hide();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            KullaniciListesi kl = new KullaniciListesi();
            kl.Show();
            this.Hide();

        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            KullaniciProfil kp = new KullaniciProfil();
            kp.Show();
            this.Hide();
        }
        private void LogEkle(int kullaniciId, string islem)
        {
            try
            {
                string connectionString = "server=localhost;database=sdgg;user=root;password=;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO kullanici_loglar
                            (kullanici_id, islem, islem_tipi, ip_adresi, tarayici, olusturma_tarihi)
                            VALUES (@id, @islem, @tip, @ip, @tarayici, NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kullaniciId);
                        cmd.Parameters.AddWithValue("@islem", islem);
                        cmd.Parameters.AddWithValue("@tip", islem);
                        cmd.Parameters.AddWithValue("@ip", "127.0.0.1");
                        cmd.Parameters.AddWithValue("@tarayici", Environment.MachineName);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // log yazılamasa bile giriş çalışmaya devam eder
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
           
                LogEkle(Session.KullaniciID, "logout");

                Session.KullaniciID = 0;
                Session.KullaniciAdi = "";
                Session.Email = "";
                Session.Rol = "";
                Session.Durum = 0;
                Session.SifreHash = "";

                FormGiris g = new FormGiris();
                g.Show();
                this.Hide();
            }


            private void chartKarbon_Click(object sender, EventArgs e)
        {
           
            Emisyonlar kf = new Emisyonlar();
            kf.Show();
            this.Hide();
        }

        private void chartTuketim_Click(object sender, EventArgs e)
        {
           
            TuketimVerileri tv = new TuketimVerileri();
            tv.Show();
            this.Hide();
        }

        private void chartAtik_Click(object sender, EventArgs e)
        {
           
            AtıkVerileri av = new AtıkVerileri();
            av.Show();
            this.Hide();
        }

            private void pBBildirimler_Click(object sender, EventArgs e)
            {
                Bildirimler bd = new Bildirimler();
                bd.Show();
                this.Hide();
            }
        private void LoadKarbonChart()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            chartKarbon.Series[0].Points.Clear();

            string query = @"SELECT et.emisyon_adi, SUM(e.toplam_emisyon) AS toplam
                     FROM emisyonlar e
                    inner join emisyon_turleri et on e.emisyon_turu_id = et.emisyon_turu_id
                     GROUP BY et.emisyon_adi";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string tur = dr["emisyon_adi"].ToString();
                        decimal toplam = Convert.ToDecimal(dr["toplam"]);
                        chartKarbon.Series[0].Points.AddXY(tur, toplam);
                    }
                }
            }
        }
        private void LoadTuketimChart()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            chartTuketim.Series[0].Points.Clear();

            string query = @"SELECT 
                        SUM(elektrik) AS elektrik,
                        SUM(su) AS su,
                        SUM(dogalgaz) AS dogalgaz
                     FROM tuketim";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        chartTuketim.Series[0].Points.AddXY("Elektrik", dr["elektrik"]);
                        chartTuketim.Series[0].Points.AddXY("Su", dr["su"]);
                        chartTuketim.Series[0].Points.AddXY("Doğalgaz", dr["dogalgaz"]);
                    }
                }
            }
        }
        private void LoadAtikChart()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            chartAtik.Series[0].Points.Clear();

            string query = @"SELECT at.atik_turu_adi, SUM(ad.toplam_atik) AS toplam
                     FROM atik_yonetimi a
                    inner join atik_detay ad on ad.atik_id = a.atik_id
                    inner join atik_turleri at on a.atik_turu_id=at.atik_turu_id
                     GROUP BY at.atik_turu_adi";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string tur = dr["atik_turu_adi"].ToString();
                        decimal toplam = Convert.ToDecimal(dr["toplam"]);
                        chartAtik.Series[0].Points.AddXY(tur, toplam);
                    }
                }
            }
        }


        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            
            // Form yüksekliğini en alt kontrole göre ayarla
            int maxY = 0;
            foreach (Control c in this.Controls)
            {
                int controlBottom = c.Location.Y + c.Height;
                if (controlBottom > maxY)
                    maxY = controlBottom;
            }
            
            // Form yüksekliğini en alt kontrole göre ayarla (padding ekle)
            int requiredHeight = maxY + 20;
            Screen primaryScreen = Screen.PrimaryScreen;
            int maxScreenHeight = (int)(primaryScreen.WorkingArea.Height * 0.98);
            
            // Form yüksekliğini ayarla (ekran boyutunu aşmamak için)
            if (requiredHeight > this.Height && requiredHeight <= maxScreenHeight)
                this.Height = requiredHeight;
            else if (this.Height > maxScreenHeight)
                this.Height = maxScreenHeight;
            
            // Formu ekranın ortasına al
            this.CenterToScreen();
            
            LoadKarbonChart();
            LoadTuketimChart();
            LoadAtikChart();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            AdminMakineVerileri adminMakineVerileri = new AdminMakineVerileri();
            adminMakineVerileri.Show();
            this.Hide();
        }
    }
    }

 
