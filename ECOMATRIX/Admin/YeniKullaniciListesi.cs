using BCrypt.Net;
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniKullaniciListesi : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        // İzin verilen domainler (projene göre artır)
        private readonly string[] IzinliDomainler =
        {
            "gmail.com",
            "outlook.com",
            "hotmail.com",
            "edu.tr"
        };

        public YeniKullaniciListesi()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------------
        // FORM LOAD → KULLANICILARI LİSTELE
        // -----------------------------------------------------------
        private void YeniKullaniciListesi_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);

            cBRol.Items.Clear();
            cBRol.Items.Add("admin");
            cBRol.Items.Add("kullanici");

            // ✅ Şifreyi gizle
            txtSifre.UseSystemPasswordChar = true;

            ListeyiYenile();
        }

        // -----------------------------------------------------------
        // VALIDASYON METOTLARI
        // -----------------------------------------------------------

        // Kullanıcı adı: 3-15 karakter, sadece harf, rakam, alt çizgi
        private bool KullaniciAdiGecerliMi(string kullaniciAdi)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi)) return false;
            return Regex.IsMatch(kullaniciAdi, @"^[a-zA-Z0-9_]{3,15}$");
        }

        // Email: geçerli format + izin verilen domain kontrolü
        private bool EmailGecerliMi(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(email))
                return false;

            int atIndex = email.LastIndexOf('@');
            if (atIndex < 0 || atIndex == email.Length - 1)
                return false;

            string domain = email.Substring(atIndex + 1).ToLowerInvariant();

            // Sadece birebir domain (gmail.com gibi)
            return IzinliDomainler.Any(d => domain == d);

            // Alt domainleri de kabul etmek istersen:
            // return IzinliDomainler.Any(d => domain == d || domain.EndsWith("." + d));
        }

        // Şifre: min 8 + büyük harf + küçük harf + özel karakter
        private bool SifreGecerliMi(string sifre)
        {
            if (string.IsNullOrWhiteSpace(sifre)) return false;
            if (sifre.Length < 8) return false;

            bool buyukHarf = sifre.Any(char.IsUpper);
            bool kucukHarf = sifre.Any(char.IsLower);
            bool ozelKarakter = sifre.Any(ch => !char.IsLetterOrDigit(ch));

            return buyukHarf && kucukHarf && ozelKarakter;
        }

        // Aynı kullanıcı adı / email var mı?
        private bool KullaniciAdiVeyaEmailVarMi(string kullaniciAdi, string email)
        {
            string q = @"SELECT COUNT(*) 
                         FROM kullanicilar 
                         WHERE kullanici_adi = @ad OR email = @mail";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@mail", email);
                    var count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // -----------------------------------------------------------
        // KULLANICI LİSTESİNİ DATAGRID'E GETİR
        // -----------------------------------------------------------
        private void ListeyiYenile()
        {
            string query = "SELECT kullanici_id, kullanici_adi, email, rol, durum FROM kullanicilar";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dGVKullaniciYeni.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }

        // -----------------------------------------------------------
        // KAYDET → YENİ KULLANICI EKLE
        // -----------------------------------------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtCalisanAdi.Text.Trim();
            string mail = txtMailAdresi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string rol = cBRol.Text.Trim();

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(ad) ||
                string.IsNullOrWhiteSpace(mail) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Kullanıcı adı validasyonu
            if (!KullaniciAdiGecerliMi(ad))
            {
                MessageBox.Show(
                    "Kullanıcı adı 3-15 karakter olmalı ve sadece harf, rakam, alt çizgi (_) içermelidir.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Email validasyonu + domain kontrolü
            if (!EmailGecerliMi(mail))
            {
                MessageBox.Show(
                    "Geçerli bir email adresi giriniz ve izin verilen domainleri kullanınız.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Şifre validasyonu
            if (!SifreGecerliMi(sifre))
            {
                MessageBox.Show(
                    "Şifre en az 8 karakter olmalı ve büyük harf, küçük harf, özel karakter içermelidir.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Aynı kullanıcı adı/email var mı?
            try
            {
                if (KullaniciAdiVeyaEmailVarMi(ad, mail))
                {
                    MessageBox.Show(
                        "Bu kullanıcı adı veya email zaten kayıtlı! Lütfen farklı bir değer giriniz.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Benzersizlik kontrolü hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ Gerçek BCrypt hash
            string hashed = BCrypt.Net.BCrypt.HashPassword(sifre);

            string query = @"
                INSERT INTO kullanicilar (kullanici_adi, email, sifre, rol, durum, olusturma_tarihi)
                VALUES (@ad, @mail, @sifre, @rol, 1, NOW())";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@mail", mail);
                        cmd.Parameters.AddWithValue("@sifre", hashed);
                        cmd.Parameters.AddWithValue("@rol", rol);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kullanıcı başarıyla eklendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------
        // FORM TEMİZLE
        // -----------------------------------------------------------
        private void FormuTemizle()
        {
            txtCalisanAdi.Clear();
            txtMailAdresi.Clear();
            txtSifre.Clear();
            cBRol.SelectedIndex = -1;
        }

        // -----------------------------------------------------------
        // VAZGEÇ
        // -----------------------------------------------------------
        private void btnVazgec_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        // -----------------------------------------------------------
        // GERİ DÖN
        // -----------------------------------------------------------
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
