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
    public partial class TedarkiciYonetim : Form
    {
        public TedarkiciYonetim()
        {
            InitializeComponent();
        }

        private void btnYeniTedarikci_Click(object sender, EventArgs e)
        {
            YeniTedarikciYonetim yty = new YeniTedarikciYonetim();
            yty.Show();
            this.Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void TedarkiciYonetim_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = @"
            SELECT 
                t.tedarikci_kayit_id,
                tf.tedarikci_ad,
                yt.ad AS yakit_adi,
                t.tuketim,
                t.mesafe,
                t.emisyon,
                t.olcum_tarihi,
                t.aciklama,
                t.olusturma_tarihi
            FROM tedarikciler t
            INNER JOIN tedarikci_firmalar tf ON t.tedarikci_id=tf.tedarikci_id
            INNER JOIN yakittürleri yt ON t.yakit_turu_id = yt.yakit_turu_id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dGVTedarikciler.DataSource = dt;

                GuncelleOzetLabel(dt);
                HazirlaGrafikler(dt);
            }
        }

        private void GuncelleOzetLabel(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                label2.Text = "0";
                label4.Text = "0";
                label11.Text = "0";
                label10.Text = "0";
                return;
            }

            label2.Text =
                dt.AsEnumerable().Select(r => r["tedarikci_ad"].ToString())
                .Distinct().Count().ToString();

            decimal toplamEmisyon =
                dt.AsEnumerable().Where(r => r["emisyon"] != DBNull.Value)
                .Sum(r => Convert.ToDecimal(r["emisyon"]));

            decimal toplamMesafe =
                dt.AsEnumerable().Where(r => r["mesafe"] != DBNull.Value)
                .Sum(r => Convert.ToDecimal(r["mesafe"]));

            label4.Text = toplamEmisyon.ToString("N2");
            label10.Text = toplamMesafe.ToString("N2");

            label11.Text = dt.Rows.Count > 0
                ? (toplamEmisyon / dt.Rows.Count).ToString("N2")
                : "0";
        }

        private void HazirlaGrafikler(DataTable dt)
        {
            // ================================
            // C1 → Yakıt Türü Dağılımı (BAR)
            // ================================
            C1.Series.Clear();
            C1.ChartAreas[0].AxisX.Interval = 1;

            Series yakitSeri = new Series("Yakıt Dağılımı");
            yakitSeri.ChartType = SeriesChartType.Column;

            var yakitGruplar = dt.AsEnumerable()
                .GroupBy(r => r["yakit_adi"].ToString());

            foreach (var g in yakitGruplar)
            {
                decimal toplam = g.Sum(r => Convert.ToDecimal(r["emisyon"]));
                yakitSeri.Points.AddXY(g.Key, toplam);
            }

            C1.Series.Add(yakitSeri);
            C1.Titles.Clear();
            C1.Titles.Add("Yakıt Türü Dağılımı");

            // ================================
            // C2 → Tedarikçi – Emisyon (AREA)
            // ================================
            C2.Series.Clear();
            C2.ChartAreas[0].AxisX.Interval = 1;

            Series emisyonSeri = new Series("Tedarikçi Emisyonları");
            emisyonSeri.ChartType = SeriesChartType.Area;

            var tedarikciGruplar = dt.AsEnumerable()
                .GroupBy(r => r["tedarikci_ad"].ToString());

            foreach (var g in tedarikciGruplar)
            {
                decimal toplam = g.Sum(r => Convert.ToDecimal(r["emisyon"]));
                emisyonSeri.Points.AddXY(g.Key, toplam);
            }

            C2.Series.Add(emisyonSeri);
            C2.Titles.Clear();
            C2.Titles.Add("Tedarikçi – Emisyon Karşılaştırma");

            // ================================
            // C3 → Tedarikçi – Mesafe (AREA)
            // ================================
            C3.Series.Clear();
            C3.ChartAreas[0].AxisX.Interval = 1;

            Series mesafeSeri = new Series("Tedarikçi Mesafe");
            mesafeSeri.ChartType = SeriesChartType.Area;

            foreach (var g in tedarikciGruplar)
            {
                decimal toplam = g.Sum(r => Convert.ToDecimal(r["mesafe"]));
                mesafeSeri.Points.AddXY(g.Key, toplam);
            }

            C3.Series.Add(mesafeSeri);
            C3.Titles.Clear();
            C3.Titles.Add("Tedarikçi – Mesafe Karşılaştırma");
        }
    }
}
