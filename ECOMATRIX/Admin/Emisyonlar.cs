using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class Emisyonlar : Form
    {
        public Emisyonlar()
        {
            InitializeComponent();
        }

        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        private void Emisyonlar_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            YenileTumVeriler();
        }

        private void YenileTumVeriler()
        {
            LoadToplamKarbon();
            LoadKarbonChart();
            LoadEmisyonTablosu();
        }

        // 🔹 TOPLAM EMİSYON KARTI YENİLE
        private void LoadToplamKarbon()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT SUM(e.toplam_emisyon) AS toplam 
                        FROM emisyonlar e 
                        WHERE e.durum = 'onaylandi'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read() && dr["toplam"] != DBNull.Value)
                        {
                            decimal toplam = Convert.ToDecimal(dr["toplam"]);
                            label4.Text = toplam.ToString("N2"); // özel kart güncellenir
                        }
                        else
                        {
                            label4.Text = "0,00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Toplam karbon hesaplanamadı: " + ex.Message);
            }
        }

        // 🔹 CHART YENİLE
        private void LoadKarbonChart()
        {
            chart1.Series[0].Points.Clear();

            string query = @"
                SELECT et.emisyon_adi, SUM(e.toplam_emisyon) AS toplam
                FROM emisyonlar e 
                INNER JOIN emisyon_turleri et 
                    ON e.emisyon_turu_id = et.emisyon_turu_id
                WHERE e.durum = 'onaylandi'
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
                        chart1.Series[0].Points.AddXY(tur, toplam);
                    }
                }
            }
        }

        // 🔹 ALTTAKİ DATAGRID YENİLE
        private void LoadEmisyonTablosu()
        {
            string query = @"
                SELECT 
                    e.kullanici_id,
                    s.scope_adi,
                    et.emisyon_adi,
                    e.toplam_emisyon,
                    e.olcum_tarihi,  
                    e.olusturma_tarihi,
                    e.guncelleme_tarihi 
                FROM emisyonlar e 
                INNER JOIN emisyon_turleri et 
                    ON e.emisyon_turu_id = et.emisyon_turu_id 
                INNER JOIN scope_turleri s 
                    ON e.scope_id = s.scope_id
                WHERE e.durum = 'onaylandi'
                ORDER BY e.olcum_tarihi DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dGVKarbon.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tablo yükleme hatası: " + ex.Message);
                }
            }
        }

        // 🔹 ADMİN PANELİNE GERİ DÖN
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }
    }
}
