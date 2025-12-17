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
    public partial class TuketimVerileri : Form
    {
        public TuketimVerileri()
        {
            InitializeComponent();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Close();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Close();
        }


        private void TuketimVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = "SELECT  kullanici_id,elektrik,su,dogalgaz,kayit_tarihi,olusturma_tarihi, guncelleme_tarihi FROM tuketim";
            LoadTuketimData();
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
                    dGVTuketim.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }
        private void LoadTuketimData(DateTime? baslangic = null, DateTime? bitis = null)
        {
            string connStr = "server=localhost;database=sdgg;user=root;password=;";

            string query = @"SELECT 
                        SUM(elektrik) AS elektrik,
                        SUM(su) AS su,
                        SUM(dogalgaz) AS dogalgaz
                    FROM tuketim";

            // Eğer filtre uygulanmışsa WHERE ekle
            if (baslangic.HasValue && bitis.HasValue)
            {
                query += " WHERE kayit_tarihi BETWEEN @baslangic AND @bitis";
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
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

                            // LABEL'LARI DOLDUR
                         label2 .Text = elektrik.ToString("N2") + " kWh";
                           label4.Text = su.ToString("N2") + " m³";
                         label6.Text= dogalgaz.ToString("N2") + " m³";

                            // CHART'I DOLDUR
                            chart1.Series[0].Points.Clear();
                            chart1.Series[0].Points.AddXY("Elektrik", elektrik);
                            chart1.Series[0].Points.AddXY("Su", su);
                            chart1.Series[0].Points.AddXY("Doğalgaz", dogalgaz);
                        }
                    }
                }
            }
        }


        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dTPbaslangic.Value;
            DateTime bitis = dTPBitis.Value;

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz!");
                return;
            }

            LoadTuketimData(baslangic, bitis);
        }
    }
}
