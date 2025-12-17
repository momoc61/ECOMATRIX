using BCrypt.Net;
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciKullaniciProfilDuzenleme : Form
    {
        string connStr = "server=localhost;database=sdgg;user=root;password=;";

        public KullaniciKullaniciProfilDuzenleme()
        {
            InitializeComponent();
        }

        private void KullaniciKullaniciProfilDuzenleme_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            KullaniciBilgileriniYukle();
        }

        private void KullaniciBilgileriniYukle()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT kullanici_adi, email FROM kullanicilar WHERE kullanici_id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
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

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string mevcutSifre = txtMevcutSifre.Text.Trim();
            string yeniSifre = txtYeniSifre.Text.Trim();
            string yeniSifreTekrar = txtYeniSifreTekrar.Text.Trim();
            string yeniKullaniciAdi = txtKullaniciAdi.Text.Trim();
            string yeniEmail = txtMail.Text.Trim();

            // 📌 1) Mevcut şifre boşsa hata
            if (string.IsNullOrEmpty(mevcutSifre))
            {
                MessageBox.Show("Mevcut şifrenizi giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 📌 2) Mevcut şifreyi doğrula
            string dbHash = "";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string q = "SELECT sifre FROM kullanicilar WHERE kullanici_id = @id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    dbHash = result.ToString();
                }
            }

            if (!BCrypt.Net.BCrypt.Verify(mevcutSifre, dbHash))
            {
                MessageBox.Show("Mevcut şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 📌 3) Yeni şifre doldurulmuşsa doğrula
            string yeniSifreHash = dbHash; // varsayılan mevcut hash (şifre değiştirilmezse)

            if (!string.IsNullOrEmpty(yeniSifre) || !string.IsNullOrEmpty(yeniSifreTekrar))
            {
                if (yeniSifre != yeniSifreTekrar)
                {
                    MessageBox.Show("Yeni şifreler eşleşmiyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (yeniSifre.Length < 6)
                {
                    MessageBox.Show("Yeni şifre en az 6 karakter olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 📌 Yeni şifreyi BCrypt ile hashle
                yeniSifreHash = BCrypt.Net.BCrypt.HashPassword(yeniSifre);
            }

            // 📌 4) Kullanıcı bilgilerini güncelle
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string update = @"UPDATE kullanicilar 
                                  SET kullanici_adi = @ad, email = @mail, sifre = @sifre 
                                  WHERE kullanici_id = @id";

                MySqlCommand cmd = new MySqlCommand(update, conn);
                cmd.Parameters.AddWithValue("@ad", yeniKullaniciAdi);
                cmd.Parameters.AddWithValue("@mail", yeniEmail);
                cmd.Parameters.AddWithValue("@sifre", yeniSifreHash);
                cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Profil başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
