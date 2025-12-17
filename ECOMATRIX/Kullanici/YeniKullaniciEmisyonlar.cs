using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniKullaniciEmisyonlar : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public YeniKullaniciEmisyonlar()
        {
            InitializeComponent();
        }

        private void YeniKullaniciEmisyonlar_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            LoadScopeTurleri();
            LoadEmisyonTurleri();

            dateTimePickerOlcumTarihi.Value = DateTime.Now;

            LoadGecmisKayitlar();

            // CheckedListBox'ları tek seçim (single-check) moduna al
            checkedListBoxScopeTuru.ItemCheck += CheckedListBox_SingleSelect;
            checkedListBoxEmisyonTuru.ItemCheck += CheckedListBox_SingleSelect;
        }

        //--------------------------------------------------------
        // CheckedListBox TEK SEÇİM (SINGLE-CHECK) ORTAK METOT
        //--------------------------------------------------------
        private void CheckedListBox_SingleSelect(object sender, ItemCheckEventArgs e)
        {
            CheckedListBox clb = sender as CheckedListBox;
            if (clb == null)
                return;

            // Yeni durum Checked olacaksa, diğer tüm itemların tikini kaldır
            if (e.NewValue == CheckState.Checked)
            {
                for (int i = 0; i < clb.Items.Count; i++)
                {
                    if (i != e.Index && clb.GetItemChecked(i))
                    {
                        clb.SetItemChecked(i, false);
                    }
                }
            }
        }

        //--------------------------------------------------------
        // SCOPE TÜRÜ YÜKLEME (scope_turleri)
        //--------------------------------------------------------
        private void LoadScopeTurleri()
        {
            checkedListBoxScopeTuru.Items.Clear();

            string sql = "SELECT scope_id, scope_adi FROM scope_turleri ORDER BY scope_id ASC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxScopeTuru.Items.Add(
                            new ComboItem(
                                dr["scope_adi"].ToString(),
                                Convert.ToInt32(dr["scope_id"])
                            )
                        );
                    }
                }
            }
        }

        //--------------------------------------------------------
        // EMİSYON TÜRÜ YÜKLEME (emisyon_turleri)
        //--------------------------------------------------------
        private void LoadEmisyonTurleri()
        {
            checkedListBoxEmisyonTuru.Items.Clear();

            string sql = "SELECT emisyon_turu_id, emisyon_adi FROM emisyon_turleri WHERE aktif = 1 ORDER BY emisyon_turu_id ASC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxEmisyonTuru.Items.Add(
                            new ComboItem(
                                dr["emisyon_adi"].ToString(),
                                Convert.ToInt32(dr["emisyon_turu_id"])
                            )
                        );
                    }
                }
            }
        }

        //--------------------------------------------------------
        // KAYDET
        //--------------------------------------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (checkedListBoxScopeTuru.CheckedItems.Count == 0)
            {
                MessageBox.Show("Scope türü seçin!");
                return;
            }

            if (checkedListBoxEmisyonTuru.CheckedItems.Count == 0)
            {
                MessageBox.Show("Emisyon türü seçin!");
                return;
            }

            if (!decimal.TryParse(txtEmisyonMiktari.Text, out decimal miktar))
            {
                MessageBox.Show("Geçerli emisyon miktarı girin!");
                return;
            }

            DateTime olcumTarihi = dateTimePickerOlcumTarihi.Value;
            string aciklama = richTextBoxEkBilgiler.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // SEÇİLEN EMİSYON TÜRÜ BURADA ALINIR
                    ComboItem emisyonItem = (ComboItem)checkedListBoxEmisyonTuru.CheckedItems[0];
                    int emisyonTuruId = emisyonItem.Id;

                    foreach (ComboItem scopeItem in checkedListBoxScopeTuru.CheckedItems)
                    {
                        int scopeId = scopeItem.Id;

                        string sql = @"
INSERT INTO emisyonlar
(kullanici_id, emisyon_turu_id, scope_id, toplam_emisyon, olcum_tarihi, aciklama, durum)
VALUES
(@kullanici, @emisyonTur, @scope, @miktar, @tarih, @aciklama, 'beklemede')";

                        using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@kullanici", Session.KullaniciID);
                            cmd.Parameters.AddWithValue("@emisyonTur", emisyonTuruId);
                            cmd.Parameters.AddWithValue("@scope", scopeId);
                            cmd.Parameters.AddWithValue("@miktar", miktar);
                            cmd.Parameters.AddWithValue("@tarih", olcumTarihi.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@aciklama", aciklama);

                            cmd.ExecuteNonQuery();


                           
                        }
                    }

                    // Adminde onay için bildirim oluştur (admin kullanıcısına)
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
    (@admin, 'emisyon', 'Yeni Emisyon Verisi',
     CONCAT('Kullanıcı ID: ', @uid, ' yeni emisyon verisi ekledi. Miktar: ', @miktar, ' kg CO₂e'),
     'admin/onaykuyrugu', 0);";

                        using (MySqlCommand cmd = new MySqlCommand(bildirimQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@admin", adminId);
                            cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);
                            cmd.Parameters.AddWithValue("@miktar", miktar);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Emisyon verisi başarıyla kaydedildi!");
                    LoadGecmisKayitlar();
                    btnVazgec_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        //--------------------------------------------------------
        // GEÇMİŞ EMİSYON KAYITLARI
        //--------------------------------------------------------
        private void LoadGecmisKayitlar()
        {
            string sql = @"
SELECT 
    e.emisyon_id,
    t.emisyon_adi AS emisyon_turu,
    s.scope_adi AS scope,
    e.toplam_emisyon,
    e.olcum_tarihi,
    e.aciklama,
    e.durum
FROM emisyonlar e
INNER JOIN emisyon_turleri t ON t.emisyon_turu_id = e.emisyon_turu_id
INNER JOIN scope_turleri s ON s.scope_id = e.scope_id
WHERE e.kullanici_id = @id and durum = 'onaylandi'
ORDER BY e.olcum_tarihi DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Session.KullaniciID);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dGVKarbon.DataSource = dt;
                    }
                }
            }
        }

        //--------------------------------------------------------
        private void btnVazgec_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBoxScopeTuru.Items.Count; i++)
                checkedListBoxScopeTuru.SetItemChecked(i, false);

            for (int i = 0; i < checkedListBoxEmisyonTuru.Items.Count; i++)
                checkedListBoxEmisyonTuru.SetItemChecked(i, false);

            txtEmisyonMiktari.Clear();
            richTextBoxEkBilgiler.Clear();
            dateTimePickerOlcumTarihi.Value = DateTime.Now;
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciEmisyonlar emisyonlar = new KullaniciEmisyonlar();
            emisyonlar.Show();
            this.Hide();
        }

        private void btnHakkimizda_Click(object sender, EventArgs e)
        {
            Hakkimizda h = new Hakkimizda();
            h.Show();
            this.Hide();
        }

        private void pBYardim_Click(object sender, EventArgs e)
        {
            KullaniciDestek kullaniciDestek = new KullaniciDestek();
            kullaniciDestek.Show();
            this.Hide();
        }

        private void checkedListBoxEmisyonTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            // İstersen burada da ekstra işlem yapabilirsin
        }

        private void txtEmisyonMiktari_KeyPress(object sender, KeyPressEventArgs e)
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
