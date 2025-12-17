using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciBildirimler : Form
    {
        // ✅ VERİTABANI ADI DÜZELTİLDİ: sdgg
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";
        private List<KullaniciBildirimKart> bildirimKartlari = new List<KullaniciBildirimKart>();

        public KullaniciBildirimler()
        {
            InitializeComponent();
            BildirimStylingService.ApplyBildirimTheme(this);
        }

        private void KullaniciBildirimler_Load(object sender, EventArgs e)
        {
            BildirimStylingService.ApplyBildirimTheme(this);
            LoadBildirimler();
        }

        private void LoadBildirimler()
        {
            try
            {
                flowLayoutPanel1.SuspendLayout();
                flowLayoutPanel1.Controls.Clear();
                bildirimKartlari.Clear();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            b.bildirim_id,
                            b.baslik,
                            b.mesaj,
                            b.okundu,
                            b.bildirim_turu,
                            b.link,
                            b.olusturma_tarihi
                        FROM bildirimler b
                        WHERE b.kullanici_id = @kullanici_id
                        ORDER BY b.okundu ASC, b.olusturma_tarihi DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kullanici_id", Session.KullaniciID);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            bool hasData = false;

                            while (dr.Read())
                            {
                                hasData = true;

                                var kart = new KullaniciBildirimKart
                                {
                                    BildirimId = Convert.ToInt32(dr["bildirim_id"]),
                                    Baslik = dr["baslik"].ToString(),
                                    Mesaj = dr["mesaj"].ToString(),

                                    // ✅ okundu tinyint(1) -> bool
                                    Okundu = dr["okundu"] != DBNull.Value &&
                                             Convert.ToInt32(dr["okundu"]) == 1,

                                    BildirimTuru = dr["bildirim_turu"] == DBNull.Value
                                        ? "genel"
                                        : dr["bildirim_turu"].ToString(),

                                    Link = dr["link"] == DBNull.Value
                                        ? null
                                        : dr["link"].ToString(),

                                    Tarih = dr["olusturma_tarihi"] == DBNull.Value
                                        ? DateTime.Now
                                        : Convert.ToDateTime(dr["olusturma_tarihi"])
                                };

                                Panel kartPanel = BuildNotificationCard(kart);
                                flowLayoutPanel1.Controls.Add(kartPanel);
                                bildirimKartlari.Add(kart);
                            }

                            if (!hasData)
                            {
                                Label emptyLabel = new Label
                                {
                                    Text = "Henüz bildiriminiz bulunmuyor.",
                                    AutoSize = true,
                                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                                    ForeColor = Color.Gray,
                                    Margin = new Padding(10)
                                };
                                flowLayoutPanel1.Controls.Add(emptyLabel);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bildirimler yüklenirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout();
            }
        }

        private Panel BuildNotificationCard(KullaniciBildirimKart kart)
        {
            Panel card = new Panel
            {
                Width = 320,
                Height = 170,
                BackColor = kart.Okundu ? Color.White : Color.FromArgb(235, 248, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Padding = new Padding(15),
                Cursor = Cursors.Hand
            };

            // Sol renk şeridi
            Panel indicator = new Panel
            {
                Width = 5,
                Dock = DockStyle.Left,
                BackColor = GetTypeColor(kart.BildirimTuru)
            };
            card.Controls.Add(indicator);

            Label lblBaslik = new Label
            {
                Text = kart.Baslik,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                MaximumSize = new Size(card.Width - 40, 0),
                Location = new Point(20, 10)
            };
            card.Controls.Add(lblBaslik);

            Label lblMesaj = new Label
            {
                Text = kart.Mesaj,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                MaximumSize = new Size(card.Width - 30, 0),
                Location = new Point(20, lblBaslik.Bottom + 5)
            };
            card.Controls.Add(lblMesaj);

            Label lblTarih = new Label
            {
                Text = kart.Tarih.ToString("dd.MM.yyyy HH:mm"),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, card.Height - 30)
            };
            card.Controls.Add(lblTarih);

            Label lblBadge = new Label
            {
                Text = GetTurLabel(kart.BildirimTuru).ToUpper(),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetTypeColor(kart.BildirimTuru),
                AutoSize = true,
                Padding = new Padding(5, 2, 5, 2),
                Location = new Point(card.Width - 120, 10)
            };
            card.Controls.Add(lblBadge);

            if (!string.IsNullOrEmpty(kart.Link))
            {
                Button btnDetay = new Button
                {
                    Text = "Detay",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    BackColor = Color.FromArgb(25, 118, 210),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(70, 25),
                    Location = new Point(card.Width - 95, card.Height - 35),
                    Tag = kart
                };
                btnDetay.FlatAppearance.BorderSize = 0;
                btnDetay.Click += (s, e) => HandleLinkClick(kart);
                card.Controls.Add(btnDetay);
            }

            // Kartın herhangi bir yerine tıklayınca okundu işaretle
            card.Click += (s, e) => MarkAsReadAndReload(kart.BildirimId);
            foreach (Control control in card.Controls)
            {
                if (!(control is Button))
                {
                    control.Click += (s, e) => MarkAsReadAndReload(kart.BildirimId);
                }
            }

            return card;
        }

        private Color GetTypeColor(string tur)
        {
            switch ((tur ?? "").ToLower())
            {
                case "atik":
                    return Color.FromArgb(46, 125, 50);
                case "emisyon":
                    return Color.FromArgb(211, 47, 47);
                case "tuketim":
                    return Color.FromArgb(25, 118, 210);
                case "rapor":
                    return Color.FromArgb(255, 143, 0);
                default:
                    return Color.Gray;
            }
        }

        private string GetTurLabel(string tur)
        {
            switch ((tur ?? "").ToLower())
            {
                case "atik":
                    return "Atık";
                case "emisyon":
                    return "Emisyon";
                case "tuketim":
                    return "Tüketim";
                case "rapor":
                    return "Rapor";
                case "report_approved":
                    return "Rapor Onaylandı";
                case "report_rejected":
                    return "Rapor Reddedildi";
                default:
                    return "Genel";
            }
        }

        private void HandleLinkClick(KullaniciBildirimKart kart)
        {
            // Önce bildirimi okundu işaretle
            MarkAsReadAndReload(kart.BildirimId);

            // Öncelik bildirim türü üzerinden yönlendirme
            string tur = (kart.BildirimTuru ?? string.Empty).ToLower();
            string link = (kart.Link ?? string.Empty).ToLower();

            Form hedefForm = null;

            if (tur == "atik" || link.Contains("atik"))
            {
                hedefForm = new KullaniciAtikVerileri();
            }
            else if (tur == "tuketim" || tur == "tüketim" || link.Contains("tuketim") || link.Contains("tüketim"))
            {
                hedefForm = new KullaniciTuketimVerileri();
            }
            else if (tur == "emisyon" || link.Contains("emisyon"))
            {
                hedefForm = new KullaniciEmisyonlar();
            }

            if (hedefForm != null)
            {
                hedefForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Bu bildirim için özel bir yönlendirme bulunmuyor.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MarkAsReadAndReload(int bildirimId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE bildirimler SET okundu = 1 WHERE bildirim_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bildirimId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadBildirimler();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bildirim güncellenirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

  
    }

    public class KullaniciBildirimKart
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
