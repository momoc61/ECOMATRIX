using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class MakineZimmetleme : Form
    {
        string connStr = "server=localhost;database=sdgg;user=root;password=;";

        public MakineZimmetleme()
        {
            InitializeComponent();
        }

        private void MakineZimmetleme_Load_1(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            TumSistemiTestEt();
            ZimmetleriYukle();
        }

        private void TumSistemiTestEt()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    

                    // Tablo kontrolü
                    string[] tablolar = {
                        "makine_zimmetleri",
                        "makineler",
                        "kullanicilar"
                    };

                    foreach (string t in tablolar)
                    {
                        MySqlCommand c = new MySqlCommand(
                            $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='sdgg' AND TABLE_NAME='{t}'",
                            conn);
                        int ex = Convert.ToInt32(c.ExecuteScalar());
                        if (ex == 0)
                        {
                            MessageBox.Show($"❌ Tablo eksik: {t}");
                            return;
                        }
                    }

                 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Test hatası: " + ex.Message);
            }
        }

        private void ZimmetleriYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            z.zimmet_tarihi AS Tarih,
                            DATE_FORMAT(z.zimmet_tarihi, '%H:%i') AS Saat,
                            k.kullanici_adi AS KullaniciAdi,
                            k.kullanici_id AS KullaniciID,
                            m.makine_adi AS MakineAdi,
                            m.makine_id AS MakineID
                        FROM makine_zimmetleri z
                        LEFT JOIN kullanicilar k ON k.kullanici_id = z.kullanici_id
                        LEFT JOIN makineler m ON m.makine_id = z.makine_id
                        WHERE z.aktif = 1
                        ORDER BY z.zimmet_tarihi DESC
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    d1.AutoGenerateColumns = true;
                    d1.DataSource = dt;

                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme hatası: " + ex.Message);
            }
        }

        private void btnYeniZimmet_Click(object sender, EventArgs e)
        {
            YeniMakineZimmetleme yeniMakineZimmetleme = new YeniMakineZimmetleme();
            yeniMakineZimmetleme.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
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
    }
}
