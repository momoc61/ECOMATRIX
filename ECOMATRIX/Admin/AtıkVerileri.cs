
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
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
    public partial class AtıkVerileri : Form
    {
        public AtıkVerileri()
        {
            InitializeComponent();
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

        private void AtıkVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);// Modern tasarımı uygula
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = "SELECT a.kullanici_id, at.atik_turu_adi, ad.toplam_atik,a.birim,a.toplama_tarihi,a.olusturma_tarihi,a.guncelleme_tarihi FROM atik_yonetimi a inner join atik_detay ad on ad.atik_id=a.atik_id inner join atik_turleri at on a.atik_turu_id =at.atik_turu_id";
            LoadAtikChart();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 🔹 DataAdapter kullanarak tabloyu dolduruyoruz
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // 🔹 DataGridView’e tabloyu bağla
                    dGWAtik.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }
        private void LoadAtikChart()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            chart1.Series[0].Points.Clear();

            string query = @"SELECT at.atik_turu_adi, SUM(ad.toplam_atik) AS toplam
                     FROM atik_yonetimi a
                    inner join atik_detay ad on ad.atik_id = a.atik_id
                    inner join atik_turleri at on a.atik_turu_id=at.atik_turu_id
                     GROUP BY atik_turu_adi";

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
                        chart1.Series[0].Points.AddXY(tur, toplam);
                    }
                }
            }
        }

    }
}
