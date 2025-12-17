using ECOMATRIX.Admin;
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class Bildirimler : Form
    {
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";
        private List<BildirimKart> bildirimKartlari = new List<BildirimKart>();

        public Bildirimler()
        {
            InitializeComponent();
            BildirimStylingService.ApplyBildirimTheme(this);
        }

        private void Bildirimler_Load(object sender, EventArgs e)
        {
            BildirimStylingService.ApplyBildirimTheme(this);
            LoadBildirimler();
        }

        private void LoadBildirimler()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                bildirimKartlari.Clear();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // ADMIN ID
                    int adminId = 0;
                    string adminQuery = "SELECT kullanici_id FROM kullanicilar WHERE rol = 'admin' LIMIT 1";

                    using (MySqlCommand adminCmd = new MySqlCommand(adminQuery, conn))
                    {
                        object result = adminCmd.ExecuteScalar();
                        if (result != null)
                            adminId = Convert.ToInt32(result);
                    }

                    // BİLDİRİMLER
                    string query = @"
                        SELECT 
                            bildirim_id,
                            baslik,
                            mesaj,
                            bildirim_turu,
                            link,
                            okundu,
                            olusturma_tarihi
                        FROM bildirimler
                        WHERE kullanici_id = @admin_id
                        ORDER BY okundu ASC, olusturma_tarihi DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@admin_id", adminId);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                int id = dr.GetInt32("bildirim_id");
                                string baslik = dr.GetString("baslik");
                                string mesaj = dr.GetString("mesaj");
                                string tur = dr.GetString("bildirim_turu");
                                string link = dr.GetString("link");
                                bool okundu = dr.GetInt32("okundu") == 1;
                                DateTime tarih = dr.GetDateTime("olusturma_tarihi");

                                var kart = CreateBildirimKart(id, baslik, mesaj, tur, link, okundu, tarih);

                                bildirimKartlari.Add(kart);
                                flowLayoutPanel1.Controls.Add(kart);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bildirimler yüklenirken hata: " + ex.Message);
            }
        }

        private BildirimKart CreateBildirimKart(int id, string baslik, string mesaj, string tur, string link, bool okundu, DateTime tarih)
        {
            BildirimKart kart = new BildirimKart
            {
                BildirimId = id,
                Baslik = baslik,
                Mesaj = mesaj,
                BildirimTuru = tur,
                Link = link,
                Okundu = okundu,
                Tarih = tarih,

                Width = 480,
                Height = 180,
                Margin = new Padding(10),
                BackColor = okundu ? Color.White : Color.FromArgb(240, 248, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            Color turRengi = GetBildirimTuruRengi(tur);
            string turIkon = GetBildirimTuruIkon(tur);
            string turAdi = GetBildirimTuruAdi(tur);

            Panel sol = new Panel
            {
                Width = 8,
                Dock = DockStyle.Left,
                BackColor = turRengi
            };
            kart.Controls.Add(sol);

            Panel icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 12F, okundu ? FontStyle.Regular : FontStyle.Bold),
                Location = new Point(10, 5),
                Width = 450
            };
            icerik.Controls.Add(lblBaslik);

            Label lblTur = new Label
            {
                Text = $"{turIkon} {turAdi}",
                ForeColor = turRengi,
                Location = new Point(10, 35)
            };
            icerik.Controls.Add(lblTur);

            Label lblMesaj = new Label
            {
                Text = mesaj.Length > 150 ? mesaj.Substring(0, 150) + "..." : mesaj,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(10, 60),
                Width = 450,
                Height = 60
            };
            icerik.Controls.Add(lblMesaj);

            Label lblTarih = new Label
            {
                Text = tarih.ToString("dd.MM.yyyy HH:mm"),
                ForeColor = Color.DarkGray,
                Location = new Point(10, 130)
            };
            icerik.Controls.Add(lblTarih);

            // Detay butonu
            if (!string.IsNullOrEmpty(link))
            {
                Button btnDetay = new Button
                {
                    Text = "→ Detay",
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = turRengi,
                    Location = new Point(350, 130)
                };
                btnDetay.FlatAppearance.BorderSize = 0;

                btnDetay.Click += (s, e) => HandleLinkClick(link, id);
                icerik.Controls.Add(btnDetay);
            }

            kart.Controls.Add(icerik);

            // Okunmadı noktası
            if (!okundu)
            {
                Panel nokta = new Panel
                {
                    Width = 12,
                    Height = 12,
                    BackColor = turRengi,
                    Location = new Point(455, 10)
                };
                kart.Controls.Add(nokta);
            }

            kart.Click += (s, e) => { if (!okundu) MarkAsRead(id); };

            return kart;
        }

        private Color GetBildirimTuruRengi(string tur)
        {
            switch (tur)
            {
                case "atik":
                    return Color.FromArgb(76, 175, 80);

                case "emisyon":
                    return Color.FromArgb(244, 67, 54);

                case "tuketim":
                    return Color.FromArgb(33, 150, 243);

                default:
                    return Color.FromArgb(150, 150, 150);
            }
        }

        private string GetBildirimTuruIkon(string tur)
        {
            switch (tur)
            {
                case "atik":
                    return "🗑️";

                case "emisyon":
                    return "🌍";

                case "tuketim":
                    return "⚡";

                default:
                    return "🔔";
            }
        }

        private string GetBildirimTuruAdi(string tur)
        {
            switch (tur)
            {
                case "atik":
                    return "Atık";

                case "emisyon":
                    return "Emisyon";

                case "tuketim":
                    return "Tüketim";

                default:
                    return "Genel";
            }
        }

        private void HandleLinkClick(string link, int id)
        {
            // Önce bildirimi okundu işaretle
            MarkAsRead(id);

            // Link içeriğine göre ilgili modüle yönlendir
            string l = (link ?? string.Empty).ToLowerInvariant();
            Form hedefForm;

            // Admin onay kuyruğu (öncelik)
            if (l.Contains("onay") || l.Contains("kuyruk"))
            {
                hedefForm = new AdminOnayKuyrugu();
            }
            // Atık verileri ekranı
            else if (l.Contains("atik"))
            {
                hedefForm = new AtıkVerileri();
            }
            // Emisyonlar ekranı
            else if (l.Contains("emisyon"))
            {
                hedefForm = new Emisyonlar();
            }
            // Tüketim verileri ekranı
            else if (l.Contains("tuketim") || l.Contains("tüketim"))
            {
                hedefForm = new TuketimVerileri();
            }
            // Bilinmeyen link => AdminDashboard
            else
            {
                hedefForm = new AdminDashboard();
            }

            hedefForm.Show();
            this.Hide();
        }

        private void MarkAsRead(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "UPDATE bildirimler SET okundu = 1 WHERE bildirim_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadBildirimler();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    public class BildirimKart : Panel
    {
        public int BildirimId { get; set; }
        public string Baslik { get; set; }
        public string Mesaj { get; set; }
        public string BildirimTuru { get; set; }
        public string Link { get; set; }
        public bool Okundu { get; set; }
        public DateTime Tarih { get; set; }
    }
}
