using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniKullaniciTüketimVerileri : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public YeniKullaniciTüketimVerileri()
        {
            InitializeComponent();
        }

        //------------------------------------------------------------------
        // FORM LOAD – Eski tüketim kayıtlarını getir
        //------------------------------------------------------------------
        private void YeniKullaniciTüketimVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            dateTimePickerOlcumTarihi.Value = DateTime.Now;

            string query = @"
                SELECT 
                    tuketim_id,
                    elektrik,
                    su,
                    dogalgaz,
                    olusturma_tarihi,
                    guncelleme_tarihi
                FROM tuketim
                WHERE kullanici_id = @id and durum = 'onaylandi'
                ORDER BY tuketim_id DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dGVTuketim.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri yükleme hatası: " + ex.Message);
                }
            }
        }

        //------------------------------------------------------------------
        // TÜKETİM VERİSİ KAYDET
        //------------------------------------------------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            decimal elektrik = 0, su = 0, dogalgaz = 0;
            bool girildiMi = false;

            // Elektrik
            if (!string.IsNullOrWhiteSpace(txtElektrikTuketimi.Text))
            {
                if (!decimal.TryParse(txtElektrikTuketimi.Text, out elektrik))
                {
                    MessageBox.Show("Elektrik tüketimi geçerli değil!");
                    return;
                }
                girildiMi = true;
            }

            // Su
            if (!string.IsNullOrWhiteSpace(txtSuTuketimi.Text))
            {
                if (!decimal.TryParse(txtSuTuketimi.Text, out su))
                {
                    MessageBox.Show("Su tüketimi geçerli değil!");
                    return;
                }
                girildiMi = true;
            }

            // Doğalgaz
            if (!string.IsNullOrWhiteSpace(txtDogalgazTuketimi.Text))
            {
                if (!decimal.TryParse(txtDogalgazTuketimi.Text, out dogalgaz))
                {
                    MessageBox.Show("Doğalgaz tüketimi geçerli değil!");
                    return;
                }
                girildiMi = true;
            }

            if (!girildiMi)
            {
                MessageBox.Show("En az bir tüketim değeri girin!");
                return;
            }

            DateTime tarih = dateTimePickerOlcumTarihi.Value.Date;
            string aciklama = richTextBoxAciklama.Text.Trim();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // ---- TÜKETİM KAYDI EKLE ----
                    string insertQuery = @"
                        INSERT INTO tuketim
                        (kullanici_id, elektrik, su, dogalgaz, kayit_tarihi, aciklama, durum)
                        VALUES
                        (@uid, @elektrik, @su, @dogalgaz, @tarih, @aciklama, 'beklemede')";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);
                        cmd.Parameters.AddWithValue("@elektrik", elektrik);
                        cmd.Parameters.AddWithValue("@su", su);
                        cmd.Parameters.AddWithValue("@dogalgaz", dogalgaz);
                        cmd.Parameters.AddWithValue("@tarih", tarih.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@aciklama", aciklama);

                        cmd.ExecuteNonQuery();
                    }

                    // ---- ADMİNE BİLDİRİM GÖNDER ----
                    int adminId = 0;

                    using (MySqlCommand cmd = new MySqlCommand("SELECT kullanici_id FROM kullanicilar WHERE rol='admin' LIMIT 1", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            adminId = Convert.ToInt32(result);
                    }

                    if (adminId > 0)
                    {
                        string bildirimQuery = @"
                            INSERT INTO bildirimler
                            (kullanici_id, bildirim_turu, baslik, mesaj, link, okundu)
                            VALUES
                            (@admin, 'tuketim', 'Yeni Tüketim Kaydı',
                             CONCAT('Kullanıcı ID: ', @uid, ' yeni tüketim verisi ekledi.'),
                             'AdminTuketimOnay', 0)";

                        using (MySqlCommand cmd = new MySqlCommand(bildirimQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@admin", adminId);
                            cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Tüketim verisi başarıyla kaydedildi!");
                TemizleForm();
                YeniKullaniciTüketimVerileri_Load(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        //------------------------------------------------------------------
        private void TemizleForm()
        {
            txtElektrikTuketimi.Clear();
            txtSuTuketimi.Clear();
            txtDogalgazTuketimi.Clear();
            richTextBoxAciklama.Clear();
            dateTimePickerOlcumTarihi.Value = DateTime.Now;
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            TemizleForm();
        }

        //------------------------------------------------------------------
        // MENÜ BUTONLARI
        //------------------------------------------------------------------
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard k = new KullaniciDashboard();
            k.Show();
            this.Hide();
        }

        private void btnHakkimizda_Click(object sender, EventArgs e)
        {
            Hakkimizda h = new Hakkimizda();
            h.Show();
            this.Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler b = new KullaniciBildirimler();
            b.Show();
            this.Hide();
        }

        private void pBYardim_Click(object sender, EventArgs e)
        {
            KullaniciDestek d = new KullaniciDestek();
            d.Show();
            this.Hide();
        }

        private void txtElektrikTuketimi_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtSuTuketimi_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtDogalgazTuketimi_KeyPress(object sender, KeyPressEventArgs e)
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
