using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciEmisyonlar : Form
    {
        public KullaniciEmisyonlar()
        {
            InitializeComponent();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }

        private void pBYeniEmisyon_Click(object sender, EventArgs e)
        {
            YeniKullaniciEmisyonlar ykka = new YeniKullaniciEmisyonlar();
            ykka.Show();
            this.Hide();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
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

        private void KullaniciEmisyonlar_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            LoadUserEmisyon();
            LoadUserTable();
            LoadEmisyonTuruChart();
            LoadScopeTuruChart();
        }

        // ==========================
        //  TOPLAM EMİSYON KARTI
        // ==========================
        private void LoadUserEmisyon()
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";
            int userId = Session.KullaniciID;

            string query = @"SELECT SUM(toplam_emisyon) AS toplam 
                             FROM emisyonlar 
                             WHERE kullanici_id = @uid AND durum = 'onaylandi'";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read() && dr["toplam"] != DBNull.Value)
                            label4.Text = Convert.ToDecimal(dr["toplam"]).ToString("N2") + " kg CO₂e";
                        else
                            label4.Text = "0 kg CO₂e";
                    }
                }
            }
        }

        // ======================================
        //  TABLO (GEÇMİŞ EMİSYON KAYITLARI)
        // ======================================
        private void LoadUserTable()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = @"SELECT 
                                e.emisyon_id,
                                s.scope_adi,
                                et.emisyon_adi,
                                e.toplam_emisyon,
                                et.birim,
                                e.olcum_tarihi,
                                e.olusturma_tarihi,
                                e.guncelleme_tarihi 
                             FROM emisyonlar e
                             INNER JOIN emisyon_turleri et ON e.emisyon_turu_id = et.emisyon_turu_id
                             INNER JOIN scope_turleri s ON e.scope_id = s.scope_id
                             WHERE kullanici_id = @id AND durum = 'onaylandi'";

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

                    dGVKarbon.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }

        // ======================================
        //  CHART 1 – EMİSYON TÜRÜ DAĞILIMI (PIE)
        // ======================================
        private void LoadEmisyonTuruChart()
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";

            string query = @"SELECT et.emisyon_adi, SUM(e.toplam_emisyon) AS toplam
                     FROM emisyonlar e
                     INNER JOIN emisyon_turleri et ON e.emisyon_turu_id = et.emisyon_turu_id
                     WHERE e.kullanici_id = @uid AND e.durum = 'onaylandi'
                     GROUP BY et.emisyon_adi";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);

                MySqlDataReader dr = cmd.ExecuteReader();

                // Series temizle
                emisyonTuru.Series["Series1"].Points.Clear();

                // 🔥 DİKEY SÜTUN GRAFİĞİ
                emisyonTuru.Series["Series1"].ChartType =
                    System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                // X ve Y verilerini doldur
                while (dr.Read())
                {
                    string tur = dr["emisyon_adi"].ToString();
                    decimal toplam = Convert.ToDecimal(dr["toplam"]);

                    emisyonTuru.Series["Series1"].Points.AddXY(tur, toplam);
                }
            }

            // Ekseni daha okunur yap
            emisyonTuru.ChartAreas[0].AxisX.Interval = 1;
            emisyonTuru.ChartAreas[0].AxisX.LabelStyle.Angle = -45;

            // Legend açık kalsın
            emisyonTuru.Legends[0].Enabled = true;

            // Başlık ekle
            emisyonTuru.Titles.Clear();
            emisyonTuru.Titles.Add("Emisyon Türü Dağılımı");
        }


        // ======================================
        //  CHART 2 – SCOPE DAĞILIMI (PIE)
        // ======================================
        private void LoadScopeTuruChart()
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";

            string query = @"SELECT s.scope_adi, SUM(e.toplam_emisyon) AS toplam
                             FROM emisyonlar e
                             INNER JOIN scope_turleri s ON e.scope_id = s.scope_id
                             WHERE e.kullanici_id = @uid AND e.durum = 'onaylandi'
                             GROUP BY s.scope_adi";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);

                MySqlDataReader dr = cmd.ExecuteReader();

                scopeTuru.Series["Series1"].Points.Clear();
                scopeTuru.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                while (dr.Read())
                {
                    string tur = dr["scope_adi"].ToString();
                    decimal toplam = Convert.ToDecimal(dr["toplam"]);

                    scopeTuru.Series["Series1"].Points.AddXY(tur, toplam);
                }
            }

            scopeTuru.Legends[0].Enabled = true;
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}
