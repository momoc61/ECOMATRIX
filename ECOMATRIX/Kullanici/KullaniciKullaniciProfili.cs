using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciKullaniciProfili : Form
    {
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public KullaniciKullaniciProfili()
        {
            InitializeComponent();
        }

        private void KullaniciKullaniciProfili_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            KullaniciBilgileriniYukle();
            AktiviteSayilariniYukle();
            YukleSonAktiviteler();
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

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

        private void btnProfilDuzenle_Click(object sender, EventArgs e)
        {
            KullaniciKullaniciProfilDuzenleme kkpd = new KullaniciKullaniciProfilDuzenleme();
            kkpd.ShowDialog();
        }

        private void KullaniciBilgileriniYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT kullanici_adi, email, rol,
                                            olusturma_tarihi, son_giris
                                     FROM kullanicilar
                                     WHERE kullanici_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtKullaniciAdi.Text = dr["kullanici_adi"].ToString();
                                txtMail.Text = dr["email"].ToString();

                                cBRol.Items.Clear();
                                cBRol.Items.Add("admin");
                                cBRol.Items.Add("kullanici");
                                cBRol.Text = dr["rol"].ToString();

                                if (dr["olusturma_tarihi"] != DBNull.Value)
                                    dTPKayitTarihi.Value = Convert.ToDateTime(dr["olusturma_tarihi"]);

                                if (dr["son_giris"] != DBNull.Value)
                                    dTPSonGiris.Value = Convert.ToDateTime(dr["son_giris"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil yükleme hatası: " + ex.Message);
            }
        }

        // 🔥 DGV kaldırıldığı için sadece sayıları çekiyoruz
        private void AktiviteSayilariniYukle()
        {
            int kid = Session.KullaniciID;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1️⃣ ATIK SAYISI
                    string qAtik = @"SELECT COUNT(*) FROM atik_yonetimi 
                                     WHERE kullanici_id = @id AND durum = 'onaylandi'";
                    using (MySqlCommand cmd = new MySqlCommand(qAtik, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kid);
                        lbl_atik.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 2️⃣ EMİSYON SAYISI
                    string qEmisyon = @"SELECT COUNT(*) FROM emisyonlar 
                                        WHERE kullanici_id = @id AND durum = 'onaylandi'";
                    using (MySqlCommand cmd = new MySqlCommand(qEmisyon, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kid);
                        lbl_emisyon.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 3️⃣ TÜKETİM SAYISI
                    string qTuketim = @"SELECT COUNT(*) FROM tuketim 
                                        WHERE kullanici_id = @id AND durum = 'onaylandi'";
                    using (MySqlCommand cmd = new MySqlCommand(qTuketim, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kid);
                        lbl_tuketim.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aktivite istatistikleri yüklenirken hata: " + ex.Message);
            }
        }

        private void YukleSonAktiviteler()
        {
            flowSon.Controls.Clear();

            string query = @"
               (
            SELECT 
                'Atık' COLLATE utf8mb4_general_ci AS tur,
                CONCAT(at.atik_turu_adi, ' atık verisi girdi') COLLATE utf8mb4_general_ci AS mesaj,
                a.toplama_tarihi AS tarih
            FROM atik_yonetimi a 
            INNER JOIN atik_turleri at ON a.atik_turu_id = at.atik_turu_id
            WHERE kullanici_id = @id AND durum <> 'reddedildi'
        )
        UNION ALL
        (
            SELECT 
                'Tüketim' COLLATE utf8mb4_general_ci AS tur,
                'Tüketim verisi girdi' COLLATE utf8mb4_general_ci AS mesaj,
                kayit_tarihi AS tarih
            FROM tuketim
            WHERE kullanici_id = @id AND durum <> 'reddedildi'
        )
        UNION ALL
        (
            SELECT 
                'Emisyon' COLLATE utf8mb4_general_ci AS tur,
                CONCAT(s.scope_adi, ' - ', et.emisyon_adi, ' emisyon verisi girdi') COLLATE utf8mb4_general_ci AS mesaj,
                e.olcum_tarihi AS tarih
            FROM emisyonlar e 
            INNER JOIN scope_turleri s ON e.scope_id = s.scope_id 
            INNER JOIN emisyon_turleri et ON e.emisyon_turu_id = et.emisyon_turu_id
            WHERE kullanici_id = @id AND durum <> 'reddedildi'
        )
        ORDER BY tarih DESC
        LIMIT 10;
    ";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string tur = dr["tur"].ToString();
                                string mesaj = dr["mesaj"].ToString();
                                DateTime tarih = Convert.ToDateTime(dr["tarih"]);

                                Panel kart = OlusturAktiviteKarti(tur, mesaj, tarih);
                                flowSon.Controls.Add(kart);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Son aktiviteler yüklenirken hata: " + ex.Message);
            }
        }

        private Panel OlusturAktiviteKarti(string tur, string mesaj, DateTime tarih)
        {
            Panel kart = new Panel();
            kart.Width = 520;
            kart.Height = 70;
            kart.Margin = new Padding(10);
            kart.BackColor = Color.White;
            kart.BorderStyle = BorderStyle.FixedSingle;

            Panel sol = new Panel();
            sol.Width = 6;
            sol.Dock = DockStyle.Left;
            sol.BackColor = AktiviteRenk(tur);
            kart.Controls.Add(sol);

            Panel ic = new Panel();
            ic.Dock = DockStyle.Fill;
            ic.Padding = new Padding(10, 5, 10, 5);

            Label lblTur = new Label();
            lblTur.Text = AktiviteIkon(tur) + " " + tur;
            lblTur.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTur.ForeColor = AktiviteRenk(tur);
            lblTur.AutoSize = true;
            lblTur.Location = new Point(10, 5);
            ic.Controls.Add(lblTur);

            Label lblMesaj = new Label();
            lblMesaj.Text = mesaj;
            lblMesaj.Font = new Font("Segoe UI", 9F);
            lblMesaj.ForeColor = Color.FromArgb(60, 60, 60);
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(10, 28);
            ic.Controls.Add(lblMesaj);

            Label lblTarih = new Label();
            lblTarih.Text = tarih.ToString("dd MMM yyyy - HH:mm");
            lblTarih.Font = new Font("Segoe UI", 8F);
            lblTarih.ForeColor = Color.Gray;
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(10, 48);
            ic.Controls.Add(lblTarih);

            kart.Controls.Add(ic);

            return kart;
        }

        private Color AktiviteRenk(string tur)
        {
            switch (tur)
            {
                case "Atık": return Color.FromArgb(76, 175, 80);
                case "Tüketim": return Color.FromArgb(33, 150, 243);
                case "Emisyon": return Color.FromArgb(244, 67, 54);
                default: return Color.Gray;
            }
        }

        private string AktiviteIkon(string tur)
        {
            switch (tur)
            {
                case "Atık": return "🗑️";
                case "Tüketim": return "⚡";
                case "Emisyon": return "🌍";
                default: return "🔔";
            }
        }
    }
}
