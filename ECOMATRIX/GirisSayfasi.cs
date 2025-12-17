using BCrypt.Net; // NuGet: BCrypt.Net-Next
using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
        }

        private void FormGiris_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            // ✔ Şifre kutusu artık gizli
            txtSifre.PasswordChar = '●';
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "server=localhost;database=sdgg;user=root;password=;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT kullanici_id, kullanici_adi, email, sifre, rol, durum " +
                               "FROM kullanicilar WHERE kullanici_adi=@kadi LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Kullanıcı bulunamadı!");
                            return;
                        }

                        string hash = dr["sifre"].ToString();
                        string rol = dr["rol"].ToString();
                        int durum = Convert.ToInt32(dr["durum"]);
                        int id = Convert.ToInt32(dr["kullanici_id"]);
                        string email = dr["email"].ToString();
                        string kadi = dr["kullanici_adi"].ToString();

                        // ✔ Kullanıcı pasif mi kontrol et
                        if (durum == 0)
                        {
                            MessageBox.Show("Bu hesap PASİF olduğu için giriş yapılamaz!",
                                "Hesap Pasif", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }

                        // ✔ Şifre kontrolü
                        bool sifreDogruMu = BCrypt.Net.BCrypt.Verify(sifre, hash);

                        if (!sifreDogruMu)
                        {
                            MessageBox.Show("Şifre hatalı!", "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // ✔ Session'a yaz
                        Session.KullaniciID = id;
                        Session.KullaniciAdi = kadi;
                        Session.Email = email;
                        Session.Rol = rol;
                        Session.Durum = durum;
                        Session.SifreHash = hash;

                        LogEkle(id, "login");

                        MessageBox.Show("Hoş geldin " + kadi + "!");

                        // ✔ Rol yönlendirme
                        if (rol == "admin")
                            new AdminDashboard().Show();
                        else
                            new KullaniciDashboard().Show();

                        this.Hide();
                    }
                }
            }
        }

        private void LogEkle(int kullaniciId, string islem)
        {
            try
            {
                string connectionString = "server=localhost;database=sdgg;user=root;password=;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO kullanici_loglar
                            (kullanici_id, islem, islem_tipi, ip_adresi, tarayici, olusturma_tarihi)
                            VALUES (@id, @islem, @tip, @ip, @tarayici, NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kullaniciId);
                        cmd.Parameters.AddWithValue("@islem", islem);
                        cmd.Parameters.AddWithValue("@tip", islem);
                        cmd.Parameters.AddWithValue("@ip", "127.0.0.1");
                        cmd.Parameters.AddWithValue("@tarayici", Environment.MachineName);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Log yazılamasa bile sorun olmaz
            }
        }
    }
}
