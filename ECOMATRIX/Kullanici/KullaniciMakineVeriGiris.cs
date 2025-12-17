using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciMakineVeriGiris : Form
    {
        // DOĞRU VERİTABANI
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public KullaniciMakineVeriGiris()
        {
            InitializeComponent();
        }

        private void KullaniciMakineVeriGiris_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            VerileriYukle();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler b = new KullaniciBildirimler();
            b.Show();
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

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // --- 1) GİRİŞ DOĞRULAMA ---
            decimal elektrik = 0, su = 0, uretilenUrun = 0;

            if (string.IsNullOrWhiteSpace(txtHarcananElektrik.Text) ||
                string.IsNullOrWhiteSpace(txtSuVerileri.Text) ||
                string.IsNullOrWhiteSpace(txtUretilenUrun.Text))
            {
                MessageBox.Show("Lütfen üç alanı da doldurun!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHarcananElektrik.Text, out elektrik) || elektrik < 0 ||
                !decimal.TryParse(txtSuVerileri.Text, out su) || su < 0 ||
                !decimal.TryParse(txtUretilenUrun.Text, out uretilenUrun) || uretilenUrun < 0)
            {
                MessageBox.Show("Lütfen geçerli sayısal değerler girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // --- 2) Bu kullanıcıya zimmetli aktif makineyi bul ---
                    int makineId = 0;
                    string zimmetQuery = @"
                SELECT makine_id FROM makine_zimmetleri
                WHERE kullanici_id=@kullanici_id AND aktif=1
                ORDER BY zimmet_tarihi DESC LIMIT 1";

                    using (MySqlCommand zimCmd = new MySqlCommand(zimmetQuery, conn))
                    {
                        zimCmd.Parameters.AddWithValue("@kullanici_id", Session.KullaniciID);
                        object result = zimCmd.ExecuteScalar();
                        if (result != null)
                            makineId = Convert.ToInt32(result);
                    }

                    if (makineId == 0)
                    {
                        MessageBox.Show("Bu kullanıcıya zimmetli aktif bir makine yok!\nÖnce zimmet yapılmalı.",
                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // --- 3) makine_verileri'ne KAYIT (durum = beklemede) ---
                    string insertQuery = @"
                INSERT INTO makine_verileri
                    (makine_id, kullanici_id, elektrik_tuketimi, su_tuketimi, uretilen_adet, kayit_tarihi, durum)
                VALUES
                    (@makine_id, @kullanici_id, @elektrik, @su, @uretilen, NOW(), 'beklemede')";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@makine_id", makineId);
                        cmd.Parameters.AddWithValue("@kullanici_id", Session.KullaniciID);
                        cmd.Parameters.AddWithValue("@elektrik", elektrik);
                        cmd.Parameters.AddWithValue("@su", su);
                        cmd.Parameters.AddWithValue("@uretilen", uretilenUrun);
                        cmd.ExecuteNonQuery();
                    }

                    // --- 4) ADMİN'E BİLDİRİM ---
                    try
                    {
                        int adminId = 0;
                        string adminQuery = "SELECT kullanici_id FROM kullanicilar WHERE rol='admin' LIMIT 1";

                        using (MySqlCommand adminCmd = new MySqlCommand(adminQuery, conn))
                        {
                            object res = adminCmd.ExecuteScalar();
                            if (res != null)
                                adminId = Convert.ToInt32(res);
                        }

                        if (adminId > 0)
                        {
                            string bildirimQuery = @"
                        INSERT INTO bildirimler 
                            (kullanici_id, bildirim_turu, baslik, mesaj, link, okundu)
                        VALUES 
                            (@admin_id, 'makine_veri', 'Yeni Makine Verisi', 
                             CONCAT('Kullanıcı ID: ', @kullanici_id, 
                                    ' yeni makine verisi girdi. Onay bekliyor.'), 
                             'AdminOnayKuyrugu', 0)";

                            using (MySqlCommand bCmd = new MySqlCommand(bildirimQuery, conn))
                            {
                                bCmd.Parameters.AddWithValue("@admin_id", adminId);
                                bCmd.Parameters.AddWithValue("@kullanici_id", Session.KullaniciID);
                                bCmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception exNotif)
                    {
                        System.Diagnostics.Debug.WriteLine("Bildirim hatası: " + exNotif.Message);
                    }
                }

                MessageBox.Show("Makine verisi kaydedildi!\nOnay için yönlendirildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TemizleForm();
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VerileriYukle()
        {
            string query = @"
                SELECT 
                    veri_id AS ID,
                    elektrik_tuketimi AS 'Elektrik (kWh)',
                    su_tuketimi AS 'Su (m³)',
                    uretilen_adet AS 'Üretilen Ürün',
                    kayit_tarihi AS 'Kayıt Tarihi'
                FROM makine_verileri
                WHERE kullanici_id = @id AND durum = 'onaylandi'
                ORDER BY kayit_tarihi DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dGVMakineVerileri.AutoGenerateColumns = true;
                        dGVMakineVerileri.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            TemizleForm();
        }

        private void TemizleForm()
        {
            txtHarcananElektrik.Clear();
            txtSuVerileri.Clear();
            txtUretilenUrun.Clear();
        }

        private void txtHarcananElektrik_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nokta kullanımını tamamen engelle
            if (e.KeyChar == '.')
            {
                e.Handled = true; // karakteri iptal et
                return;
            }

            // Sadece rakam, virgül ve silme tuşlarına izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }

            // Tek bir virgüle izin ver
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ',' && txt.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtSuVerileri_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nokta kullanımını tamamen engelle
            if (e.KeyChar == '.')
            {
                e.Handled = true; // karakteri iptal et
                return;
            }

            // Sadece rakam, virgül ve silme tuşlarına izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }

            // Tek bir virgüle izin ver
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ',' && txt.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtUretilenUrun_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Nokta kullanımını tamamen engelle
            if (e.KeyChar == '.')
            {
                e.Handled = true; // karakteri iptal et
                return;
            }

            // Sadece rakam, virgül ve silme tuşlarına izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }

            // Tek bir virgüle izin ver
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ',' && txt.Text.Contains(","))
            {
                e.Handled = true;
            }
        }
    }
}
