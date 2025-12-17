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
    public partial class KullaniciTuketimVerileri : Form
    {
        public KullaniciTuketimVerileri()
        {
            InitializeComponent();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();

        }

        private void btnYeniEmisyon_Click(object sender, EventArgs e)
        {
            YeniKullaniciTüketimVerileri yktv = new YeniKullaniciTüketimVerileri();
            yktv.Show();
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

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

        private void KullaniciTuketimVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = "SELECT tuketim_id, kullanici_id,elektrik,su,dogalgaz,aciklama,durum,olusturma_tarihi, guncelleme_tarihi FROM tuketim WHERE kullanici_id=@id AND durum='onaylandi'";
            LoadUserTuketim();
            LoadUserTuketimGrid();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 🔹 DataAdapter kullanarak tabloyu dolduruyoruz
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // 🔹 DataGridView’e tabloyu bağla
                    dGVTuketim.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }
        private void LoadUserTuketimGrid(DateTime? baslangic = null, DateTime? bitis = null)
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";
            int userId = Session.KullaniciID;

            string query = @"SELECT 
                        elektrik,
                        su,
                        dogalgaz,
                        kayit_tarihi,
                        aciklama
                     FROM tuketim
                     WHERE kullanici_id = @uid AND durum = 'onaylandi'";

            // Filtre varsa WHERE’e ekle
            if (baslangic.HasValue && bitis.HasValue)
            {
                query += " AND kayit_tarihi BETWEEN @baslangic AND @bitis";
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);

                    if (baslangic.HasValue && bitis.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.Value.ToString("yyyy-MM-dd"));
                    }

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dGVTuketim.DataSource = dt;   // 🔥 DataGridView burada güncelleniyor
                    }
                }
            }
        }
        private void LoadUserTuketim(DateTime? baslangic = null, DateTime? bitis = null)
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";
            int userId = Session.KullaniciID;

            string query = @"SELECT 
                        SUM(elektrik) AS elektrik,
                        SUM(su) AS su,
                        SUM(dogalgaz) AS dogalgaz
                     FROM tuketim
                     WHERE kullanici_id = @uid AND durum = 'onaylandi'";

            // Tarih filtresi varsa WHERE’e eklenir
            if (baslangic.HasValue && bitis.HasValue)
            {
                query += " AND kayit_tarihi BETWEEN @baslangic AND @bitis";
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);

                    if (baslangic.HasValue && bitis.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.Value.ToString("yyyy-MM-dd"));
                    }

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            decimal elektrik = dr["elektrik"] != DBNull.Value ? Convert.ToDecimal(dr["elektrik"]) : 0;
                            decimal su = dr["su"] != DBNull.Value ? Convert.ToDecimal(dr["su"]) : 0;
                            decimal dogalgaz = dr["dogalgaz"] != DBNull.Value ? Convert.ToDecimal(dr["dogalgaz"]) : 0;

                            // 🔵 LABEL'LARI DOLDUR
                            label2.Text = elektrik.ToString("N2") + " kWh";
                            label4.Text = su.ToString("N2") + " m³";
                            label6.Text = dogalgaz.ToString("N2") + " m³";

                            // 🔵 CHART’I DOLDUR
                            chart1.Series[0].Points.Clear();
                            chart1.Series[0].Points.AddXY("Elektrik", elektrik);
                            chart1.Series[0].Points.AddXY("Su", su);
                            chart1.Series[0].Points.AddXY("Doğalgaz", dogalgaz);
                        }
                    }
                }
            }
        }
       

        private void btnFiltrele_Click_1(object sender, EventArgs e)
        {
            DateTime baslangic = dTPbaslangic.Value;
            DateTime bitis = dTPBitis.Value;

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç tarihi bitişten büyük olamaz!");
                return;
            }

            LoadUserTuketim(baslangic, bitis);       // Chart + Label
            LoadUserTuketimGrid(baslangic, bitis);   // DataGridView
        }

        private void dGVTuketim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
