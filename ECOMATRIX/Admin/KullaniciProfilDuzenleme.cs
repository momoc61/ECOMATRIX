using BCrypt.Net;
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciProfilDuzenleme : Form
    {
        private readonly string connStr = "server=localhost;database=sdgg;user=root;password=;";

        // İzin verilen domainler (projene göre artırabilirsin)
        private readonly string[] IzinliDomainler =
        {
            "gmail.com",
            "outlook.com",
            "hotmail.com",
            "edu.tr"
        };

        public KullaniciProfilDuzenleme()
        {
            InitializeComponent();
        }

        private void KullaniciProfilDuzenleme_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            AdminBilgileriniYukle();

            // ✅ Şifre alanlarını gizle
            txtMevcutSifre.UseSystemPasswordChar = true;
            txtYeniSifre.UseSystemPasswordChar = true;
            txtYeniSifreTekrar.UseSystemPasswordChar = true;
        }

        private void AdminBilgileriniYukle()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT kullanici_adi, email FROM kullanicilar WHERE kullanici_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtKullaniciAdi.Text = dr["kullanici_adi"].ToString();
                            txtMail.Text = dr["email"].ToString();
                        }
                    }
                }
            }
        }

        // =====================
        // VALIDASYON METOTLARI
        // =====================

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

            // Sadece birebir eşleşme (gmail.com, outlook.com gibi)
            return IzinliDomainler.Any(d => domain == d);

            // Alt domainleri de kabul etmek istersen (örn: inonu.edu.tr):
            // return IzinliDomainler.Any(d => domain == d || domain.EndsWith("." + d));
        }

        // Şifre: min 8 karakter + büyük harf + küçük harf + özel karakter
        private bool SifreGecerliMi(string sifre)
        {
            if (string.IsNullOrWhiteSpace(sifre)) return false;
            if (sifre.Length < 8) return false;

            bool buyukHarf = sifre.Any(char.IsUpper);
            bool kucukHarf = sifre.Any(char.IsLower);
            bool ozelKarakter = sifre.Any(ch => !char.IsLetterOrDigit(ch));

            return buyukHarf && kucukHarf && ozelKarakter;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string mevcutSifre = txtMevcutSifre.Text.Trim();
            string yeniSifre = txtYeniSifre.Text.Trim();
            string yeniSifreTekrar = txtYeniSifreTekrar.Text.Trim();
            string yeniKullaniciAdi = txtKullaniciAdi.Text.Trim();
            string yeniEmail = txtMail.Text.Trim();

            // 0) Mevcut şifre zorunlu (profil güncelleme güvenliği için)
            if (string.IsNullOrWhiteSpace(mevcutSifre))
            {
                MessageBox.Show("Mevcut şifrenizi giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 0.1) Kullanıcı adı validasyonu
            if (!KullaniciAdiGecerliMi(yeniKullaniciAdi))
            {
                MessageBox.Show(
                    "Kullanıcı adı 3-15 karakter olmalı ve sadece harf, rakam, alt çizgi (_) içermelidir.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 0.2) Email validasyonu + domain kontrolü
            if (!EmailGecerliMi(yeniEmail))
            {
                MessageBox.Show(
                    "Geçerli bir email adresi giriniz ve izin verilen domainleri kullanınız.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 1) Mevcut hash'i çek
            string dbHash = "";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string q = "SELECT sifre FROM kullanicilar WHERE kullanici_id=@id";

                using (MySqlCommand cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    object res = cmd.ExecuteScalar();
                    if (res != null)
                        dbHash = res.ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(dbHash))
            {
                MessageBox.Show("Kullanıcı bulunamadı veya şifre kaydı okunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2) Mevcut şifre doğrulaması
            if (!BCrypt.Net.BCrypt.Verify(mevcutSifre, dbHash))
            {
                MessageBox.Show("Mevcut şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3) Yeni şifre doldurulduysa kontrol et
            string yeniHash = dbHash;

            if (!string.IsNullOrEmpty(yeniSifre) || !string.IsNullOrEmpty(yeniSifreTekrar))
            {
                if (yeniSifre != yeniSifreTekrar)
                {
                    MessageBox.Show("Yeni şifreler eşleşmiyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Güçlü şifre validasyonu
                if (!SifreGecerliMi(yeniSifre))
                {
                    MessageBox.Show(
                        "Şifre en az 8 karakter olmalı ve büyük harf, küçük harf, özel karakter içermelidir.",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Validasyon geçti → hashle
                yeniHash = BCrypt.Net.BCrypt.HashPassword(yeniSifre);
            }

            // 4) Güncelleme işlemi
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string update = @"UPDATE kullanicilar 
                                  SET kullanici_adi=@ad, email=@mail, sifre=@sifre 
                                  WHERE kullanici_id=@id";

                using (MySqlCommand cmd = new MySqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@ad", yeniKullaniciAdi);
                    cmd.Parameters.AddWithValue("@mail", yeniEmail);
                    cmd.Parameters.AddWithValue("@sifre", yeniHash);
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Profil başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
