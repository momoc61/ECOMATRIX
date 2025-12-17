using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciProfil : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public KullaniciProfil()
        {
            InitializeComponent();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void btnProfilDuzenle_Click(object sender, EventArgs e)
        {
            KullaniciProfilDuzenleme kpd = new KullaniciProfilDuzenleme();
            kpd.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void KullaniciProfil_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            AdminBilgileriYukle();
            SonAktiviteleriYukle();
        }

        private void AdminBilgileriYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT kullanici_adi, email, rol, olusturma_tarihi, son_giris
                        FROM kullanicilar
                        WHERE kullanici_id = @id
                        LIMIT 1";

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
                MessageBox.Show("Profil bilgileri yüklenirken hata: " + ex.Message);
            }
        }

        // 🔥 Son aktiviteleri çek
        private void SonAktiviteleriYukle()
        {
            flowSonAktiviteler.Controls.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT islem, islem_tipi, ip_adresi, tarayici, olusturma_tarihi
                        FROM kullanici_loglar
                        WHERE kullanici_id = @id
                        ORDER BY olusturma_tarihi DESC
                        LIMIT 7";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                Panel kart = AktiviteKartiOlustur(
                                    dr["islem"].ToString(),
                                    dr["islem_tipi"].ToString(),
                                    dr["ip_adresi"].ToString(),
                                    dr["tarayici"].ToString(),
                                    Convert.ToDateTime(dr["olusturma_tarihi"])
                                );

                                flowSonAktiviteler.Controls.Add(kart);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aktiviteler yüklenirken hata: " + ex.Message);
            }
        }

        // 🔥 İKONSUZ KART TASARIMI
        private Panel AktiviteKartiOlustur(string islem, string tip, string ip, string tarayici, DateTime tarih)
        {
            Panel kart = new Panel();
            kart.Width = flowSonAktiviteler.Width - 25;
            kart.Height = 65;
            kart.BackColor = Color.White;
            kart.Margin = new Padding(5);
            kart.BorderStyle = BorderStyle.FixedSingle;

            // BAŞLIK
            Label lblBaslik = new Label();
            lblBaslik.Text = tip.ToUpper();
            lblBaslik.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBaslik.Location = new Point(10, 8);
            lblBaslik.AutoSize = true;
            kart.Controls.Add(lblBaslik);

            // ALT YAZI
            Label lblDetay = new Label();
            lblDetay.Text = $"IP: {ip}   |   Cihaz: {tarayici}";
            lblDetay.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblDetay.ForeColor = Color.Gray;
            lblDetay.Location = new Point(10, 32);
            lblDetay.AutoSize = true;
            kart.Controls.Add(lblDetay);

            // TARİH
            Label lblTarih = new Label();
            lblTarih.Text = tarih.ToString("dd.MM.yyyy HH:mm");
            lblTarih.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.Anchor = AnchorStyles.Right;
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(kart.Width - 140, 24);
            kart.Controls.Add(lblTarih);

            return kart;
        }
    }
}
