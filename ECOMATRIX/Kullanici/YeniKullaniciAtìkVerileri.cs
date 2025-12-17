using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniKullaniciAtıkVerileri : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";


        public YeniKullaniciAtıkVerileri()
        {
            InitializeComponent();
        }

        //---------------------------------------------------
        // Geri Dönüşüm Oranı
        //---------------------------------------------------
        private void HesaplaGeriDonusumOrani()
        {
            if (!decimal.TryParse(txtMiktar.Text, out decimal toplam) || toplam <= 0)
            {
                txtGeriDonusumOrani.Text = "";
                return;
            }

            decimal t1 = decimal.TryParse(txtTehlikeliAtik.Text, out decimal a) ? a : 0;
            decimal t2 = decimal.TryParse(txtTehlikesizAtik.Text, out decimal b) ? b : 0;
            decimal t3 = decimal.TryParse(txtGeriDonusturulenAtik.Text, out decimal c) ? c : 0;

            if (t1 + t2 + t3 != toplam)
            {
                txtGeriDonusumOrani.Text = "";
                return;
            }

            txtGeriDonusumOrani.Text = ((t3 / toplam) * 100).ToString("0.##");
        }

        private void DegisimOldu(object sender, EventArgs e)
        {
            HesaplaGeriDonusumOrani();
        }

        //---------------------------------------------------
        // FORM LOAD
        //---------------------------------------------------
        private void YeniKullaniciAtıkVerileri_Load(object sender, EventArgs e)
        {
            txtMiktar.TextChanged += DegisimOldu;
            txtTehlikeliAtik.TextChanged += DegisimOldu;
            txtTehlikesizAtik.TextChanged += DegisimOldu;
            txtGeriDonusturulenAtik.TextChanged += DegisimOldu;

            AtikTurleriniYukle();
            BertarafYontemleriYukle();
            BirimTurleriniYukle();

            LoadGecmisKayitlar();
            
        }

        //---------------------------------------------------
        // ATIK TÜRLERİ (atik_turleri)
        //---------------------------------------------------
        private void AtikTurleriniYukle()
        {
            checkedListBoxAtik.Items.Clear();

            string sql = "SELECT atik_turu_id, atik_turu_adi FROM atik_turleri WHERE aktif = 1 amd durum = 'onaylandi' ORDER BY atik_turu_adi ASC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxAtik.Items.Add(
                            new ComboItem(
                                dr["atik_turu_adi"].ToString(),
                                Convert.ToInt32(dr["atik_turu_id"])
                            )
                        );
                    }
                }
            }
        }

        //---------------------------------------------------
        // BERTARAF YÖNTEMLERİ (bertaraf_yontemleri)
        //---------------------------------------------------
        private void BertarafYontemleriYukle()
        {
            checkedListBoxBertaraf.Items.Clear();

            string sql = "SELECT bertaraf_id, bertaraf_adi FROM bertaraf_yontemleri WHERE aktif = 1 ORDER BY bertaraf_adi ASC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxBertaraf.Items.Add(
                            new ComboItem(
                                dr["bertaraf_adi"].ToString(),
                                Convert.ToInt32(dr["bertaraf_id"])
                            )
                        );
                    }
                }
            }

            // Çoklu seçim açık kalsın, ama veritabanına bir ana bertaraf_id gidecek
        }

        //---------------------------------------------------
        // BİRİMLER (SABİT LİSTE – tablo yok)
        //---------------------------------------------------
        private void BirimTurleriniYukle()
        {
            checkedListBoxBirim.Items.Clear();

            checkedListBoxBirim.Items.Add(new ComboItem("kg", 1));
            checkedListBoxBirim.Items.Add(new ComboItem("ton", 2));
            checkedListBoxBirim.Items.Add(new ComboItem("m3", 3));
            checkedListBoxBirim.Items.Add(new ComboItem("adet", 4));

            checkedListBoxBirim.SelectionMode = SelectionMode.One;
        }

        //---------------------------------------------------
        // KAYDET
        //---------------------------------------------------
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (checkedListBoxAtik.SelectedItem == null)
            {
                MessageBox.Show("Atık türü seçin!");
                return;
            }

            if (checkedListBoxBirim.SelectedItem == null)
            {
                MessageBox.Show("Birim seçin!");
                return;
            }

            if (checkedListBoxBertaraf.CheckedItems.Count == 0)
            {
                MessageBox.Show("En az bir bertaraf yöntemi seçin!");
                return;
            }

            if (!decimal.TryParse(txtMiktar.Text, out decimal toplam))
            {
                MessageBox.Show("Miktar geçersiz!");
                return;
            }

            int atikTuruId = ((ComboItem)checkedListBoxAtik.SelectedItem).Id;
            string birimAdi = ((ComboItem)checkedListBoxBirim.SelectedItem).Name;

            decimal t1 = decimal.TryParse(txtTehlikeliAtik.Text, out decimal a) ? a : 0;
            decimal t2 = decimal.TryParse(txtTehlikesizAtik.Text, out decimal b) ? b : 0;
            decimal t3 = decimal.TryParse(txtGeriDonusturulenAtik.Text, out decimal c) ? c : 0;

            if (t1 + t2 + t3 != toplam)
            {
                MessageBox.Show("Alt toplam miktar ile eşleşmiyor!");
                return;
            }

            decimal oran = (t3 / toplam) * 100;

            // Bertaraf: FK için tek id, metin için hepsi
            ComboItem anaBertaraf = (ComboItem)checkedListBoxBertaraf.CheckedItems[0];
            int bertarafId = anaBertaraf.Id;

            // Tüm seçilen bertaraf isimlerini metin olarak kaydedelim
            string bertarafMetni = "";
            for (int i = 0; i < checkedListBoxBertaraf.CheckedItems.Count; i++)
            {
                ComboItem ci = (ComboItem)checkedListBoxBertaraf.CheckedItems[i];
                if (bertarafMetni.Length > 0) bertarafMetni += ", ";
                bertarafMetni += ci.Name;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1️⃣ atik_yonetimi kaydı
                    string q1 = @"
INSERT INTO atik_yonetimi
(kullanici_id, atik_turu_id, atik_turu, birim, toplama_tarihi, durum)
VALUES
(@uid, @tur_id, @tur_adi, @birim, CURDATE(), 'beklemede');
SELECT LAST_INSERT_ID();";

                    int atikId;

                    using (MySqlCommand cmd = new MySqlCommand(q1, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);
                        cmd.Parameters.AddWithValue("@tur_id", atikTuruId);
                        cmd.Parameters.AddWithValue("@tur_adi", ((ComboItem)checkedListBoxAtik.SelectedItem).Name);
                        cmd.Parameters.AddWithValue("@birim", birimAdi);

                        atikId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2️⃣ atik_detay kaydı  (FK: bertaraf_id zorunlu)
                    string q2 = @"
INSERT INTO atik_detay
(atik_id, bertaraf_id, tehlikeli_atik, tehlikesiz_atik, geri_donusturulen, toplam_atik, geri_donusum_orani, bertaraf_isleme_yontemi)
VALUES
(@aid, @bertid, @t1, @t2, @t3, @toplam, @oran, @bertmetin);";

                    using (MySqlCommand cmd = new MySqlCommand(q2, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", atikId);
                        cmd.Parameters.AddWithValue("@bertid", bertarafId);
                        cmd.Parameters.AddWithValue("@t1", t1);
                        cmd.Parameters.AddWithValue("@t2", t2);
                        cmd.Parameters.AddWithValue("@t3", t3);
                        cmd.Parameters.AddWithValue("@toplam", toplam);
                        cmd.Parameters.AddWithValue("@oran", oran);
                        cmd.Parameters.AddWithValue("@bertmetin", bertarafMetni);

                        cmd.ExecuteNonQuery();
                    }

                    // 3️⃣ Adminde onay için bildirim oluştur (admin kullanıcısına)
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
    (@admin, 'atik', 'Yeni Atık Verisi',
     CONCAT('Kullanıcı ID: ', @uid, ' yeni atık verisi ekledi. Atık Türü: ', @tur_adi, ', Miktar: ', @toplam, ' ', @birim),
     'admin/onaykuyrugu', 0);";

                        using (MySqlCommand cmd = new MySqlCommand(bildirimQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@admin", adminId);
                            cmd.Parameters.AddWithValue("@uid", Session.KullaniciID);
                            cmd.Parameters.AddWithValue("@tur_adi", ((ComboItem)checkedListBoxAtik.SelectedItem).Name);
                            cmd.Parameters.AddWithValue("@toplam", toplam);
                            cmd.Parameters.AddWithValue("@birim", birimAdi);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Atık kaydı başarıyla yapıldı!");
                LoadGecmisKayitlar();
                btnVazgec_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        //---------------------------------------------------
        // GEÇMİŞ KAYITLAR
        //---------------------------------------------------
        private void LoadGecmisKayitlar()
        {
            string sql = @"
SELECT 
    a.atik_id,
    t.atik_turu_adi AS atik_turu,
    ad.toplam_atik AS miktar,
    a.birim,
    a.toplama_tarihi,
    ad.geri_donusum_orani,
    a.durum
FROM atik_yonetimi a
INNER JOIN atik_turleri t   ON t.atik_turu_id = a.atik_turu_id
INNER JOIN atik_detay   ad  ON ad.atik_id      = a.atik_id
WHERE a.kullanici_id = @id
ORDER BY a.toplama_tarihi DESC";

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
                        dGWAtik.DataSource = dt;
                    }
                }
            }
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            checkedListBoxAtik.ClearSelected();
            checkedListBoxBertaraf.ClearSelected();
            checkedListBoxBirim.ClearSelected();

            txtMiktar.Clear();
            txtTehlikeliAtik.Clear();
            txtTehlikesizAtik.Clear();
            txtGeriDonusturulenAtik.Clear();
            txtGeriDonusumOrani.Clear();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard k = new KullaniciDashboard();
            k.Show();
            this.Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb =new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }
    }

   
    }

