using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ECOMATRIX
{
    public partial class KullaniciAtikVerileri : Form
    {
        public KullaniciAtikVerileri()
        {
            InitializeComponent();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

        private void pBYardim_Click(object sender, EventArgs e)
        {
            KullaniciDestek kullaniciDestek = new KullaniciDestek();
            kullaniciDestek.Show();
            this.Hide();
        }

        private void btnHakkimizda_Click(object sender, EventArgs e)
        {
            Hakkimizda h = new Hakkimizda();
            h.Show();
            this.Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }

        private void btnAtik_Click(object sender, EventArgs e)
        {
            YeniKullaniciAtıkVerileri ykav = new YeniKullaniciAtıkVerileri();
            ykav.Show();
            this.Hide();
        }

        private void KullaniciAtikVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";

            string query = @"
                SELECT  
                    a.atik_id,
                    a.toplama_tarihi,
                    at.atik_turu_adi,
                    ad.toplam_atik,
                    bertaraf_yontemleri.bertaraf_adi,
                    a.birim,
                    a.aciklama,
                    a.durum
                FROM atik_yonetimi a
                INNER JOIN atik_detay ad ON ad.atik_id = a.atik_id
                INNER JOIN atik_turleri at ON a.atik_turu_id = at.atik_turu_id
                INNER JOIN bertaraf_yontemleri ON ad.bertaraf_id = bertaraf_yontemleri.bertaraf_id
                WHERE a.kullanici_id = @id AND a.durum = 'onaylandi'";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dGWAtik.DataSource = dt;

                    // ✔ Grafik 1: Atık Türü Dağılımı
                    CizAtikTuruGrafigi(dt);

                    // ✔ Grafik 2: Bertaraf Yöntemi Dağılımı
                    CizBertarafGrafigi(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }

        // -------------------------------------------------------------------------
        // ✔ GRAFIK 1 - atikTuru : Atık Türü Dağılımı
        // -------------------------------------------------------------------------
        private void CizAtikTuruGrafigi(DataTable dt)
        {
            atikTuru.Series.Clear();
            atikTuru.ChartAreas[0].AxisX.Interval = 1;
            atikTuru.Series.Add("Atık Türü Dağılımı");
            atikTuru.Series[0].ChartType = SeriesChartType.Column;

            var turGruplari = dt.AsEnumerable()
                .GroupBy(r => r["atik_turu_adi"].ToString());

            foreach (var grup in turGruplari)
            {
                decimal toplam = grup.Sum(r => r["toplam_atik"] != DBNull.Value
                                                ? Convert.ToDecimal(r["toplam_atik"])
                                                : 0);

                atikTuru.Series[0].Points.AddXY(grup.Key, toplam);
            }

            atikTuru.Titles.Clear();
            atikTuru.Titles.Add("Atık Türlerine Göre Dağılım");
        }

        // -------------------------------------------------------------------------
        // ✔ GRAFIK 2 - aylikAtikTrendi : Bertaraf Yöntemi Dağılımı
        // -------------------------------------------------------------------------
        private void CizBertarafGrafigi(DataTable dt)
        {
            aylikAtikTrendi.Series.Clear();
            aylikAtikTrendi.ChartAreas[0].AxisX.Interval = 1;
            aylikAtikTrendi.Series.Add("Bertaraf Yöntemi");
            aylikAtikTrendi.Series[0].ChartType = SeriesChartType.Column;

            // 🔥 NULL veya boş bertaraf yöntemlerini ele
            var bertarafGruplari = dt.AsEnumerable()
                .Where(r => r["bertaraf_adi"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(r["bertaraf_adi"].ToString()))
                .GroupBy(r => r["bertaraf_adi"].ToString());

            foreach (var grup in bertarafGruplari)
            {
                decimal toplam = grup.Sum(r => r["toplam_atik"] != DBNull.Value
                                                ? Convert.ToDecimal(r["toplam_atik"])
                                                : 0);

                aylikAtikTrendi.Series[0].Points.AddXY(grup.Key, toplam);
            }

            aylikAtikTrendi.Titles.Clear();
            aylikAtikTrendi.Titles.Add("Bertaraf Yöntemi Dağılımı");
        }

    }
}
