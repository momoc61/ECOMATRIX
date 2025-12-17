using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECOMATRIX.Admin
{
    /// <summary>
    /// Yeşil Skor Kartı Formu
    /// Şirketin çevresel performansını ölçen ve görselleştiren form
    /// PHP'deki GreenScoreCalculatorV2 mantığına göre çalışır
    /// </summary>
    public partial class YesilSkorKarti : Form
    {
        // Veritabanı bağlantı string'i - MySQL veritabanına bağlanmak için kullanılır
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        /// <summary>
        /// Atık türlerine göre emisyon faktörleri (EF)
        /// Her atık türü için kg CO2e/kg atık değeri
        /// Bu değerler PHP'deki GreenScoreCalculatorV2 sınıfından alınmıştır
        /// </summary>
        private Dictionary<string, decimal> efAtik = new Dictionary<string, decimal>
        {
            { "Karma evsel/bertaraf", 0.50m },  // Karma atık için emisyon faktörü
            { "Geri dönüştürülen", 0.05m },    // Geri dönüştürülen atık için düşük emisyon
            { "Kâğıt/karton", 0.10m },         // Kağıt ve karton atıkları için
            { "Plastik", 1.80m },               // Plastik atıklar için yüksek emisyon
            { "Cam", 0.02m },                   // Cam atıklar için düşük emisyon
            { "Metal", 0.02m },                 // Metal atıklar için düşük emisyon
            { "Organik (kompost)", 0.05m },     // Organik atık kompost için
            { "E-waste", 0.20m },               // Elektronik atık için
            { "Tehlikeli", 2.00m }              // Tehlikeli atık için en yüksek emisyon
        };

        /// <summary>
        /// Tüketim türlerine göre emisyon faktörleri
        /// Elektrik, su ve doğalgaz tüketiminden kaynaklanan CO2 emisyonlarını hesaplamak için
        /// </summary>
        private Dictionary<string, decimal> efTuketim = new Dictionary<string, decimal>
        {
            { "elektrik", 0.42m },  // kg CO2/kWh - Elektrik tüketimi için emisyon faktörü
            { "dogalgaz", 2.02m },  // kg CO2/m³ - Doğalgaz tüketimi için emisyon faktörü
            { "su", 0.34m }         // kg CO2/m³ - Su tüketimi için emisyon faktörü
        };

        /// <summary>
        /// Form constructor - Form açıldığında çalışır
        /// </summary>
        public YesilSkorKarti()
        {
            InitializeComponent(); // Form tasarımını yükle7
            FormStylingService.ApplyTheme(this);

            // Kullanıcı listesini combo box'a yükle
            LoadKullanicilar();
            
            // Tarih aralığını varsayılan olarak son 1 ay olarak ayarla
            dTPBaslangic.Value = DateTime.Now.AddMonths(-1); // Başlangıç: 1 ay önce
            dTPBitis.Value = DateTime.Now;                   // Bitiş: Bugün
            
            // Sayfa açıldığında otomatik hesaplama yap
            Hesapla();
        }

        /// <summary>
        /// Kullanıcı listesini veritabanından çekip combo box'a yükler
        /// Sadece 'kullanici' rolündeki kullanıcılar listelenir (admin hariç)
        /// </summary>
        private void LoadKullanicilar()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Kullanıcı listesini çek - sadece normal kullanıcılar (admin değil)
                    string query = "SELECT kullanici_id, kullanici_adi FROM kullanicilar WHERE rol = 'kullanici' OR rol IS NULL ORDER BY kullanici_adi";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // İlk seçenek olarak "Tümü" ekle
                            cBKullanici.Items.Add("Tümü");
                            // Her kullanıcıyı "İsim (ID)" formatında ekle
                            while (dr.Read())
                            {
                                cBKullanici.Items.Add($"{dr["kullanici_adi"]} ({dr["kullanici_id"]})");
                            }
                        }
                    }
                }
                // Varsayılan olarak "Tümü" seçili olsun
                cBKullanici.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcılar yüklenirken hata: " + ex.Message);
            }
        }

        /// <summary>
        /// Ana hesaplama fonksiyonu
        /// Tüm kategoriler için verileri hesaplar ve UI'ı günceller
        /// </summary>
        private void Hesapla()
        {
            try
            {
                // Tarih aralığını form'dan al (sadece tarih kısmı, saat bilgisi yok)
                DateTime baslangic = dTPBaslangic.Value.Date;
                DateTime bitis = dTPBitis.Value.Date;
                
                // Seçili kullanıcı ID'sini al (eğer "Tümü" seçiliyse null)
                int? kullaniciId = null;

                // Eğer "Tümü" dışında bir kullanıcı seçildiyse
                if (cBKullanici.SelectedIndex > 0)
                {
                    string selected = cBKullanici.SelectedItem.ToString();
                    // Combo box'taki format: "İsim (ID)" - ID'yi parantez içinden çıkar
                    int start = selected.LastIndexOf('(') + 1;
                    int end = selected.LastIndexOf(')');
                    if (start > 0 && end > start)
                    {
                        kullaniciId = int.Parse(selected.Substring(start, end - start));
                    }
                }

                // Çalışan sayısını veritabanından al (yoğunluk hesaplamaları için gerekli)
                int calisanSayisi = GetCalisanSayisi();

                // ============================================
                // 1. TÜM KATEGORİLER İÇİN VERİLERİ HESAPLA
                // ============================================
                
                // Atık yönetimi verilerini hesapla (toplam atık, emisyon, geri dönüşüm oranı)
                var atikVeriler = HesaplaAtikYonetimi(baslangic, bitis, kullaniciId);
                
                // Emisyon verilerini hesapla (Scope 1, 2, 3 ve toplam emisyon)
                var emisyonVeriler = HesaplaEmisyon(baslangic, bitis, kullaniciId);
                
                // Tüketim verilerini hesapla (elektrik, su, doğalgaz ve emisyonları)
                var tuketimVeriler = HesaplaTuketim(baslangic, bitis, kullaniciId);
                
                // Tedarikçi lojistik verilerini hesapla (tedarikçi emisyonları)
                var tedarikciVeriler = HesaplaTedarikci(baslangic, bitis, kullaniciId);

                // ============================================
                // 2. TOPLAM KARBON AYAK İZİNİ HESAPLA
                // ============================================
                // Tüm kategorilerden gelen emisyonları topla
                decimal toplamCO2e = emisyonVeriler["toplam_emisyon_kg"] +
                                    tuketimVeriler["toplam_emisyon_kg"] +
                                    atikVeriler["toplam_emisyon_kg"] +
                                    tedarikciVeriler["toplam_emisyon_kg"];

                // Çalışan başına karbon ayak izi hesapla (genel durum için kullanılır)
                decimal calisanBasinaCO2e = calisanSayisi > 0 ? toplamCO2e / calisanSayisi : toplamCO2e;

                // ============================================
                // 3. DURUM ANALİZİ YAP (İyi/Orta/Kötü)
                // ============================================
                
                // Genel durum: Çalışan başına toplam CO2e'ye göre
                string genelDurum = GetGenelDurum(calisanBasinaCO2e);
                
                // Atık durumu: Geri dönüşüm oranına göre
                string atikDurum = GetAtikDurum(atikVeriler["geri_donusum_orani"]);
                
                // Emisyon durumu: Çalışan başına emisyon yoğunluğuna göre
                string emisyonDurum = GetEmisyonDurum(emisyonVeriler["emisyon_per_calisan"]);
                
                // Tüketim durumu: Enerji, su, doğalgaz yoğunluklarına göre (Orta Denge Kuralı)
                string tuketimDurum = GetTuketimDurum(tuketimVeriler);
                
                // Tedarikçi durumu: Tedarikçi emisyon yoğunluğuna göre
                string tedarikciDurum = GetTedarikciDurum(tedarikciVeriler["tedarikci_emisyon_yogunlugu"]);
                
                // Su durumu ayrı hesapla (progress bar için)
                // Su yoğunluğu = Toplam su tüketimi / Çalışan sayısı
                decimal suYogunlugu = calisanSayisi > 0 ? tuketimVeriler["su_m3"] / calisanSayisi : tuketimVeriler["su_m3"];
                string suDurum = GetSuDurum(suYogunlugu);
                
                // Enerji durumu ayrı hesapla (progress bar için)
                // Enerji yoğunluğu = Toplam elektrik tüketimi / Çalışan sayısı
                decimal enerjiYogunlugu = calisanSayisi > 0 ? tuketimVeriler["elektrik_kwh"] / calisanSayisi : tuketimVeriler["elektrik_kwh"];
                string enerjiDurum = GetEnerjiDurum(enerjiYogunlugu);

                // ============================================
                // 4. KULLANICI ARAYÜZÜNÜ GÜNCELLE
                // ============================================
                
                // Toplam karbon ayak izini göster (ana panel)
                lblToplamYesilSkor.Text = toplamCO2e.ToString("N2") + " kg CO₂e";
                
                // Genel durum açıklamasını göster (kısa ve uzun)
                lblSkorAciklamaKisa.Text = genelDurum.ToUpper(); // "İYİ", "ORTA", "KÖTÜ"
                lblUzunAciklama.Text = GetDurumAciklama(genelDurum); // "İyi Seviyede", vb.

                // Progress bar'ları gerçek verilere göre doldur
                int karbonProgress = GetEmisyonProgressBar(emisyonVeriler["emisyon_per_calisan"]);      // Karbon (Emisyon) skoru
                int enerjiProgress = GetEnerjiProgressBar(enerjiYogunlugu);        // Enerji skoru
                int suProgress = GetSuProgressBar(suYogunlugu);                 // Su skoru
                int atikProgress = GetAtikProgressBar(atikVeriler["geri_donusum_orani"]);             // Atık skoru
                int tedarikciProgress = GetTedarikciProgressBar(tedarikciVeriler["tedarikci_emisyon_yogunlugu"]);  // Tedarikçi skoru
                
                proBKarbon.Value = karbonProgress;
                proBEnerji.Value = enerjiProgress;
                proBSu.Value = suProgress;
                proBAtik.Value = atikProgress;
                proBTedarikci.Value = tedarikciProgress;

                // Label'lara progress bar yüzdesi, durum ve rakamsal emisyon değerlerini ekle
                // Format: "Yüzde: %X | İYİ/ORTA/KÖTÜ | YYY.YY kg CO₂e"
                label10.Text = $"Yüzde: %{karbonProgress} | {emisyonDurum.ToUpper()} | {emisyonVeriler["toplam_emisyon_kg"]:N2} kg CO₂e";
                label13.Text = $"Yüzde: %{enerjiProgress} | {enerjiDurum.ToUpper()} | {tuketimVeriler["elektrik_emisyon_kg"]:N2} kg CO₂e";
                label15.Text = $"Yüzde: %{suProgress} | {suDurum.ToUpper()} | {tuketimVeriler["su_emisyon_kg"]:N2} kg CO₂e";
                label17.Text = $"Yüzde: %{atikProgress} | {atikDurum.ToUpper()} | {atikVeriler["toplam_emisyon_kg"]:N2} kg CO₂e";
                label19.Text = $"Yüzde: %{tedarikciProgress} | {tedarikciDurum.ToUpper()} | {tedarikciVeriler["toplam_emisyon_kg"]:N2} kg CO₂e";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesaplama hatası: " + ex.Message);
            }
        }

        /// <summary>
        /// Veritabanından toplam çalışan sayısını alır
        /// Admin kullanıcılar hariç, tüm kullanıcılar çalışan olarak sayılır
        /// Yoğunluk hesaplamaları için kullanılır (çalışan başına emisyon, tüketim vb.)
        /// </summary>
        /// <returns>Çalışan sayısı (minimum 1 - sıfıra bölme hatasını önlemek için)</returns>
        private int GetCalisanSayisi()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Admin olmayan tüm kullanıcıları say
                    string query = "SELECT COUNT(*) as count FROM kullanicilar WHERE rol != 'admin' OR rol IS NULL";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        // En az 1 döndür (sıfıra bölme hatasını önlemek için)
                        return Math.Max(1, Convert.ToInt32(result));
                    }
                }
            }
            catch
            {
                // Hata durumunda varsayılan olarak 1 döndür
                return 1;
            }
        }

        /// <summary>
        /// Atık Yönetimi verilerini hesaplar
        /// - Toplam atık miktarı (kg)
        /// - Atık kaynaklı toplam emisyon (kg CO2e)
        /// - Geri dönüştürülen atık miktarı (kg)
        /// - Geri dönüşüm oranı (%)
        /// </summary>
        /// <param name="baslangic">Hesaplama başlangıç tarihi</param>
        /// <param name="bitis">Hesaplama bitiş tarihi</param>
        /// <param name="kullaniciId">Filtreleme için kullanıcı ID (null ise tüm kullanıcılar)</param>
        /// <returns>Atık verilerini içeren dictionary</returns>
        private Dictionary<string, decimal> HesaplaAtikYonetimi(DateTime baslangic, DateTime bitis, int? kullaniciId)
        {
            // Sonuç dictionary'sini başlat - tüm değerler 0 ile başlar
            Dictionary<string, decimal> sonuc = new Dictionary<string, decimal>
            {
                { "toplam_atik_kg", 0 },           // Toplam atık miktarı (kg)
                { "toplam_emisyon_kg", 0 },       // Atık kaynaklı toplam emisyon (kg CO2e)
                { "geri_donusturulen_kg", 0 },    // Geri dönüştürülen atık miktarı (kg)
                { "geri_donusum_orani", 0 }       // Geri dönüşüm oranı (%)
            };

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // WHERE koşulu: Sadece onaylanmış kayıtlar ve tarih aralığı içindeki kayıtlar
                    string whereClause = "WHERE a.durum = 'onaylandi' AND a.toplama_tarihi >= @baslangic AND a.toplama_tarihi <= @bitis";
                    // Eğer belirli bir kullanıcı seçildiyse, filtreleme ekle
                    if (kullaniciId.HasValue)
                    {
                        whereClause += " AND a.kullanici_id = @kullanici_id";
                    }

                    // Atık yönetimi ve atık detay tablolarını JOIN ile birleştir
                    // atik_detay tablosunda toplam_atik, geri_donusturulen gibi detay bilgiler var
                    string query = $@"
                        SELECT at.atik_turu_adi, COALESCE(ad.toplam_atik, 0) AS detay_toplam_atik,
                               ad.geri_donusturulen, ad.tehlikeli_atik
                        FROM atik_yonetimi a
                        LEFT JOIN atik_detay ad ON a.atik_id = ad.atik_id
                        INNER JOIN atik_turleri at ON a.atik_turu_id= at.atik_turu_id
                        {whereClause}";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // SQL parametrelerini güvenli şekilde ekle (SQL injection önleme)
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.ToString("yyyy-MM-dd"));
                        if (kullaniciId.HasValue)
                            cmd.Parameters.AddWithValue("@kullanici_id", kullaniciId.Value);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Her atık kaydını işle
                            while (dr.Read())
                            {
                                // DBNull kontrolü yap - veritabanından NULL gelebilir
                                decimal miktar = (dr["detay_toplam_atik"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["detay_toplam_atik"]);
                                string atikTuru = (dr["atik_turu_adi"] == DBNull.Value) ? "" : dr["atik_turu_adi"].ToString();
                                
                                // Atık türüne göre emisyon faktörünü al
                                decimal ef = GetAtikEF(atikTuru);

                                // Toplam atık miktarını topla
                                sonuc["toplam_atik_kg"] += miktar;
                                
                                // Emisyon hesapla: Miktar × Emisyon Faktörü
                                sonuc["toplam_emisyon_kg"] += miktar * ef;
                                
                                // Geri dönüştürülen atık miktarını topla
                                decimal geriDonusturulen = (dr["geri_donusturulen"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["geri_donusturulen"]);
                                sonuc["geri_donusturulen_kg"] += geriDonusturulen;
                            }
                        }
                    }
                }

                // Geri dönüşüm oranını hesapla: (Geri dönüştürülen / Toplam atık) × 100
                if (sonuc["toplam_atik_kg"] > 0)
                {
                    sonuc["geri_donusum_orani"] = (sonuc["geri_donusturulen_kg"] / sonuc["toplam_atik_kg"]) * 100;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atık hesaplama hatası: " + ex.Message);
            }

            return sonuc;
        }

        /// <summary>
        /// Emisyon verilerini hesaplar
        /// - Scope 1, 2, 3 emisyonları (kg CO2e)
        /// - Toplam emisyon (kg CO2e)
        /// - Çalışan başına emisyon yoğunluğu (kg CO2e/çalışan)
        /// </summary>
        /// <param name="baslangic">Hesaplama başlangıç tarihi</param>
        /// <param name="bitis">Hesaplama bitiş tarihi</param>
        /// <param name="kullaniciId">Filtreleme için kullanıcı ID (null ise tüm kullanıcılar)</param>
        /// <returns>Emisyon verilerini içeren dictionary</returns>
        private Dictionary<string, decimal> HesaplaEmisyon(DateTime baslangic, DateTime bitis, int? kullaniciId)
        {
            // Sonuç dictionary'sini başlat
            Dictionary<string, decimal> sonuc = new Dictionary<string, decimal>
            {
                { "toplam_emisyon_kg", 0 },       // Tüm scope'ların toplamı (kg CO2e)
                { "scope1_kg", 0 },              // Scope 1 emisyonları (doğrudan emisyonlar)
                { "scope2_kg", 0 },              // Scope 2 emisyonları (dolaylı - enerji)
                { "scope3_kg", 0 },              // Scope 3 emisyonları (diğer dolaylı)
                { "emisyon_per_calisan", 0 }     // Çalışan başına emisyon yoğunluğu
            };

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // WHERE koşulu: Sadece onaylanmış kayıtlar ve tarih aralığı içindeki kayıtlar
                    string whereClause = "WHERE e.durum = 'onaylandi' AND e.olcum_tarihi >= @baslangic AND e.olcum_tarihi <= @bitis";
                    if (kullaniciId.HasValue)
                    {
                        whereClause += " AND e.kullanici_id = @kullanici_id";
                    }

                    // Emisyon kayıtlarını çek - scope türü, miktar ve birim bilgisi
                    string query = $@"
                        SELECT s.scope_adi, e.toplam_emisyon, et.birim
                        FROM emisyonlar e INNER JOIN emisyon_turleri et ON e.emisyon_turu_id = et.emisyon_turu_id INNER JOIN scope_turleri s ON e.scope_id=s.scope_id
                        {whereClause}";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.ToString("yyyy-MM-dd"));
                        if (kullaniciId.HasValue)
                            cmd.Parameters.AddWithValue("@kullanici_id", kullaniciId.Value);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                // NULL kontrolü - eğer emisyon değeri yoksa bu kaydı atla
                                if (dr["toplam_emisyon"] == DBNull.Value) continue;
                                
                                decimal miktar = Convert.ToDecimal(dr["toplam_emisyon"]);
                                string birim = (dr["birim"] == DBNull.Value) ? "kg co2e" : dr["birim"].ToString();
                                string scope = (dr["scope_adi"] == DBNull.Value) ? "" : dr["scope_adi"].ToString();

                                // Birim dönüşümü: Eğer birim "ton" içeriyorsa kg'a çevir
                                // 1 ton CO2e = 1000 kg CO2e
                                if (birim.ToLower().Contains("ton"))
                                    miktar *= 1000;

                                // Toplam emisyona ekle
                                sonuc["toplam_emisyon_kg"] += miktar;

                                // Scope türüne göre ilgili scope'a ekle
                                if (scope == "Scope 1")
                                    sonuc["scope1_kg"] += miktar;  // Doğrudan emisyonlar (yakıt yanması vb.)
                                else if (scope == "Scope 2")
                                    sonuc["scope2_kg"] += miktar;  // Dolaylı emisyonlar (elektrik tüketimi)
                                else if (scope == "Scope 3")
                                    sonuc["scope3_kg"] += miktar;  // Diğer dolaylı emisyonlar (ulaşım, tedarikçi vb.)
                            }
                        }
                    }
                }

                // Çalışan başına emisyon yoğunluğunu hesapla
                // Bu değer durum analizi için kullanılır (İyi: ≤1500, Orta: 1501-3000, Kötü: >3000)
                int calisanSayisi = GetCalisanSayisi();
                sonuc["emisyon_per_calisan"] = calisanSayisi > 0 ? sonuc["toplam_emisyon_kg"] / calisanSayisi : sonuc["toplam_emisyon_kg"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Emisyon hesaplama hatası: " + ex.Message);
            }

            return sonuc;
        }

        /// <summary>
        /// Tüketim verilerini hesaplar
        /// - Elektrik, su, doğalgaz tüketim miktarları
        /// - Her tüketim türü için emisyon hesaplaması (Tüketim × Emisyon Faktörü)
        /// - Toplam tüketim kaynaklı emisyon
        /// </summary>
        /// <param name="baslangic">Hesaplama başlangıç tarihi</param>
        /// <param name="bitis">Hesaplama bitiş tarihi</param>
        /// <param name="kullaniciId">Filtreleme için kullanıcı ID (null ise tüm kullanıcılar)</param>
        /// <returns>Tüketim verilerini içeren dictionary</returns>
        private Dictionary<string, decimal> HesaplaTuketim(DateTime baslangic, DateTime bitis, int? kullaniciId)
        {
            // Sonuç dictionary'sini başlat
            Dictionary<string, decimal> sonuc = new Dictionary<string, decimal>
            {
                { "elektrik_kwh", 0 },            // Toplam elektrik tüketimi (kWh)
                { "su_m3", 0 },                   // Toplam su tüketimi (m³)
                { "dogalgaz_m3", 0 },             // Toplam doğalgaz tüketimi (m³)
                { "elektrik_emisyon_kg", 0 },     // Elektrik kaynaklı emisyon (kg CO2e)
                { "su_emisyon_kg", 0 },           // Su kaynaklı emisyon (kg CO2e)
                { "dogalgaz_emisyon_kg", 0 },     // Doğalgaz kaynaklı emisyon (kg CO2e)
                { "toplam_emisyon_kg", 0 }        // Tüm tüketim kaynaklı toplam emisyon
            };

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // WHERE koşulu: Sadece onaylanmış kayıtlar ve tarih aralığı içindeki kayıtlar
                    string whereClause = "WHERE durum = 'onaylandi' AND kayit_tarihi >= @baslangic AND kayit_tarihi <= @bitis";
                    if (kullaniciId.HasValue)
                    {
                        whereClause += " AND kullanici_id = @kullanici_id";
                    }

                    // Tüketim tablosundan toplam tüketimleri çek (SUM ile topla)
                    string query = $@"
                        SELECT SUM(elektrik) as toplam_elektrik, SUM(su) as toplam_su, SUM(dogalgaz) as toplam_dogalgaz
                        FROM tuketim
                        {whereClause}";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.ToString("yyyy-MM-dd"));
                        if (kullaniciId.HasValue)
                            cmd.Parameters.AddWithValue("@kullanici_id", kullaniciId.Value);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // DBNull kontrolü yap - veritabanından NULL gelebilir
                                sonuc["elektrik_kwh"] = (dr["toplam_elektrik"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["toplam_elektrik"]);
                                sonuc["su_m3"] = (dr["toplam_su"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["toplam_su"]);
                                sonuc["dogalgaz_m3"] = (dr["toplam_dogalgaz"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["toplam_dogalgaz"]);

                                // Emisyon hesaplamaları: Tüketim × Emisyon Faktörü
                                // Elektrik: kWh × 0.42 kg CO2/kWh
                                sonuc["elektrik_emisyon_kg"] = sonuc["elektrik_kwh"] * efTuketim["elektrik"];
                                
                                // Su: m³ × 0.34 kg CO2/m³
                                sonuc["su_emisyon_kg"] = sonuc["su_m3"] * efTuketim["su"];
                                
                                // Doğalgaz: m³ × 2.02 kg CO2/m³
                                sonuc["dogalgaz_emisyon_kg"] = sonuc["dogalgaz_m3"] * efTuketim["dogalgaz"];

                                // Toplam tüketim kaynaklı emisyonu hesapla
                                sonuc["toplam_emisyon_kg"] = sonuc["elektrik_emisyon_kg"] + sonuc["su_emisyon_kg"] + sonuc["dogalgaz_emisyon_kg"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tüketim hesaplama hatası: " + ex.Message);
            }

            return sonuc;
        }

        /// <summary>
        /// Tedarikçi lojistik emisyonlarını hesaplar
        /// - Tedarikçi lojistik kaynaklı toplam emisyon (kg CO2e)
        /// - Benzersiz tedarikçi sayısı
        /// - Çalışan başına tedarikçi emisyon yoğunluğu
        /// 
        /// Emisyon hesaplama mantığı:
        /// - Eğer direkt emisyon değeri varsa onu kullan
        /// - Yoksa formül: (Mesafe km / 100) × (Tüketim L/100km) × (Emisyon Faktörü)
        /// </summary>
        /// <param name="baslangic">Hesaplama başlangıç tarihi</param>
        /// <param name="bitis">Hesaplama bitiş tarihi</param>
        /// <param name="kullaniciId">Filtreleme için kullanıcı ID (not: Tedarikçi tablosunda kurum_id yok, tüm tedarikçiler alınır)</param>
        /// <returns>Tedarikçi verilerini içeren dictionary</returns>
        private Dictionary<string, decimal> HesaplaTedarikci(DateTime baslangic, DateTime bitis, int? kullaniciId)
        {
            // Sonuç dictionary'sini başlat
            Dictionary<string, decimal> sonuc = new Dictionary<string, decimal>
            {
                { "toplam_emisyon_kg", 0 },              // Tedarikçi lojistik kaynaklı toplam emisyon
                { "tedarikci_sayisi", 0 },                // Benzersiz tedarikçi sayısı
                { "tedarikci_emisyon_yogunlugu", 0 }      // Çalışan başına tedarikçi emisyon yoğunluğu
            };

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // NOT: Tedarikçi tablosunda kurum_id kolonu yok, bu yüzden tüm tedarikçiler alınır
                    // Sadece tarih aralığına göre filtreleme yapılır
                    string whereClause = "WHERE t.olcum_tarihi >= @baslangic AND t.olcum_tarihi <= @bitis";

                    // Tedarikçi ve yakıt türleri tablolarını JOIN ile birleştir
                    // yakittürleri tablosundan emisyon faktörü alınır
                    string query = $@"
                        SELECT t.emisyon, t.mesafe, t.tuketim, yt.emisyon_faktoru, t.tedarikci_kayit_id
                        FROM tedarikciler t
                        LEFT JOIN yakittürleri yt ON t.yakit_turu_id = yt.yakit_turu_id
                        {whereClause}";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", bitis.ToString("yyyy-MM-dd"));

                        // Benzersiz tedarikçi ID'lerini tutmak için HashSet kullan
                        HashSet<int> tedarikciIdleri = new HashSet<int>();
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                // DBNull kontrolü yap
                                decimal emisyon = (dr["emisyon"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["emisyon"]);
                                decimal mesafe = (dr["mesafe"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["mesafe"]); // km
                                decimal tuketim = (dr["tuketim"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["tuketim"]); // L/100km
                                decimal ef = (dr["emisyon_faktoru"] == DBNull.Value) ? 0 : Convert.ToDecimal(dr["emisyon_faktoru"]); // kg CO2e/L

                                // Eğer direkt emisyon değeri yoksa veya 0 ise, formülle hesapla
                                // Formül: (Mesafe km / 100) × (Tüketim L/100km) × (Emisyon Faktörü kg CO2e/L)
                                if (emisyon <= 0 && mesafe > 0 && tuketim > 0 && ef > 0)
                                {
                                    emisyon = (mesafe / 100) * tuketim * ef;
                                }

                                // Toplam emisyona ekle
                                sonuc["toplam_emisyon_kg"] += emisyon;
                                
                                // Tedarikçi sayısını hesapla (benzersiz tedarikçi ID'leri)
                                if (dr["tedarikci_kayit_id"] != DBNull.Value)
                                {
                                    int tedarikciId = Convert.ToInt32(dr["tedarikci_kayit_id"]);
                                    // HashSet'e ekle (otomatik olarak tekrar edenleri engeller)
                                    if (!tedarikciIdleri.Contains(tedarikciId))
                                    {
                                        tedarikciIdleri.Add(tedarikciId);
                                    }
                                }
                            }
                        }
                        
                        // Benzersiz tedarikçi sayısını kaydet
                        sonuc["tedarikci_sayisi"] = tedarikciIdleri.Count;
                    }
                }

                // Çalışan başına tedarikçi emisyon yoğunluğunu hesapla
                // Bu değer durum analizi için kullanılır (İyi: ≤500, Orta: 501-1000, Kötü: >1000)
                int calisanSayisi = GetCalisanSayisi();
                sonuc["tedarikci_emisyon_yogunlugu"] = calisanSayisi > 0 ? sonuc["toplam_emisyon_kg"] / calisanSayisi : sonuc["toplam_emisyon_kg"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tedarikçi hesaplama hatası: " + ex.Message);
            }

            return sonuc;
        }

        /// <summary>
        /// Atık türüne göre emisyon faktörünü (EF) döndürür
        /// Atık türü string'inde anahtar kelimeleri arar ve uygun EF değerini bulur
        /// </summary>
        /// <param name="atikTuru">Atık türü string'i (örn: "Plastik", "Geri dönüştürülen", vb.)</param>
        /// <returns>Atık türüne göre emisyon faktörü (kg CO2e/kg atık)</returns>
        private decimal GetAtikEF(string atikTuru)
        {
            string tur = atikTuru.ToLower(); // Küçük harfe çevir (case-insensitive arama için)
            
            // Atık türüne göre emisyon faktörünü belirle
            // Önce özel durumları kontrol et, sonra genel kategoriye bak
            
            if (tur.Contains("geri") || tur.Contains("dönüş")) 
                return efAtik["Geri dönüştürülen"];  // Geri dönüştürülen atık - en düşük emisyon
            if (tur.Contains("kağıt") || tur.Contains("karton")) 
                return efAtik["Kâğıt/karton"];        // Kağıt/karton atıkları
            if (tur.Contains("plastik")) 
                return efAtik["Plastik"];             // Plastik - yüksek emisyon
            if (tur.Contains("cam")) 
                return efAtik["Cam"];                 // Cam atıkları - düşük emisyon
            if (tur.Contains("metal")) 
                return efAtik["Metal"];               // Metal atıkları - düşük emisyon
            if (tur.Contains("organik") || tur.Contains("kompost")) 
                return efAtik["Organik (kompost)"];   // Organik atık/kompost
            if (tur.Contains("e-waste") || tur.Contains("elektronik")) 
                return efAtik["E-waste"];             // Elektronik atık
            if (tur.Contains("tehlikeli")) 
                return efAtik["Tehlikeli"];           // Tehlikeli atık - en yüksek emisyon
            
            // Hiçbiri eşleşmezse varsayılan olarak karma evsel/bertaraf döndür
            return efAtik["Karma evsel/bertaraf"];
        }

        /// <summary>
        /// Genel durumu çalışan başına toplam CO2e'ye göre belirler
        /// Kriterler:
        /// - İYİ: ≤ 2.000 kg CO₂e/çalışan
        /// - ORTA: 2.001 - 5.000 kg CO₂e/çalışan
        /// - KÖTÜ: > 5.000 kg CO₂e/çalışan
        /// </summary>
        /// <param name="calisanBasinaCO2e">Çalışan başına toplam karbon ayak izi (kg CO2e/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetGenelDurum(decimal calisanBasinaCO2e)
        {
            if (calisanBasinaCO2e <= 2000) return "iyi";   // İyi seviye
            if (calisanBasinaCO2e <= 5000) return "orta";   // Orta seviye
            return "kötü";                                   // Kötü seviye
        }

        /// <summary>
        /// Atık yönetimi durumunu geri dönüşüm oranına göre belirler
        /// Kriterler:
        /// - İYİ: Geri dönüşüm oranı ≥ %80
        /// - ORTA: Geri dönüşüm oranı %50 - %79.99
        /// - KÖTÜ: Geri dönüşüm oranı < %50
        /// </summary>
        /// <param name="geriDonusumOrani">Geri dönüşüm oranı (%)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetAtikDurum(decimal geriDonusumOrani)
        {
            if (geriDonusumOrani >= 80) return "iyi";   // Yüksek geri dönüşüm oranı
            if (geriDonusumOrani >= 50) return "orta";   // Orta seviye geri dönüşüm
            return "kötü";                               // Düşük geri dönüşüm oranı
        }

        /// <summary>
        /// Emisyon durumunu çalışan başına emisyon yoğunluğuna göre belirler
        /// Kriterler:
        /// - İYİ: Emisyon yoğunluğu ≤ 1.500 kg CO₂e/çalışan
        /// - ORTA: Emisyon yoğunluğu 1.501 - 3.000 kg CO₂e/çalışan
        /// - KÖTÜ: Emisyon yoğunluğu > 3.000 kg CO₂e/çalışan
        /// </summary>
        /// <param name="emisyonPerCalisan">Çalışan başına emisyon yoğunluğu (kg CO2e/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetEmisyonDurum(decimal emisyonPerCalisan)
        {
            if (emisyonPerCalisan <= 1500) return "iyi";   // Düşük emisyon yoğunluğu
            if (emisyonPerCalisan <= 3000) return "orta";  // Orta seviye emisyon yoğunluğu
            return "kötü";                                  // Yüksek emisyon yoğunluğu
        }

        /// <summary>
        /// Tüketim durumunu VEYA mantığına göre belirler
        /// Enerji, su ve doğalgaz yoğunluklarını ayrı ayrı değerlendirir ve genel durumu çıkarır
        /// 
        /// Kriterler:
        /// - İYİ: Enerji yoğunluğu < 3.000 kWh/çalışan, Su yoğunluğu < 30 m³/çalışan, Doğalgaz yoğunluğu < 500 m³/çalışan
        /// - ORTA: Enerji yoğunluğu 3.000 - 5.000 kWh/çalışan VEYA Su yoğunluğu 30 - 50 m³/çalışan VEYA Doğalgaz yoğunluğu 500 - 1.000 m³/çalışan
        /// - KÖTÜ: Enerji yoğunluğu > 5.000 kWh/çalışan VEYA Su yoğunluğu > 50 m³/çalışan VEYA Doğalgaz yoğunluğu > 1.000 m³/çalışan
        /// 
        /// VEYA Mantığı:
        /// - Herhangi bir kriter KÖTÜ ise -> GENEL KÖTÜ
        /// - Herhangi bir kriter ORTA ise (ve hiç KÖTÜ yok) -> GENEL ORTA
        /// - Tüm kriterler İYİ ise -> GENEL İYİ
        /// </summary>
        /// <param name="tuketim">Tüketim verilerini içeren dictionary</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetTuketimDurum(Dictionary<string, decimal> tuketim)
        {
            int calisanSayisi = GetCalisanSayisi();
            
            // Çalışan başına yoğunlukları hesapla
            decimal enerjiYogunlugu = calisanSayisi > 0 ? tuketim["elektrik_kwh"] / calisanSayisi : tuketim["elektrik_kwh"];
            decimal suYogunlugu = calisanSayisi > 0 ? tuketim["su_m3"] / calisanSayisi : tuketim["su_m3"];
            decimal dogalgazYogunlugu = calisanSayisi > 0 ? tuketim["dogalgaz_m3"] / calisanSayisi : tuketim["dogalgaz_m3"];

            // Her kriter için durum belirle
            string enerjiDurum = GetEnerjiDurum(enerjiYogunlugu);
            string suDurum = GetSuDurum(suYogunlugu);
            string dogalgazDurum = GetDogalgazDurum(dogalgazYogunlugu);

            // VEYA mantığı: Herhangi bir kriter KÖTÜ ise -> KÖTÜ
            if (enerjiDurum == "kötü" || suDurum == "kötü" || dogalgazDurum == "kötü")
                return "kötü";

            // Herhangi bir kriter ORTA ise (ve hiç KÖTÜ yok) -> ORTA
            if (enerjiDurum == "orta" || suDurum == "orta" || dogalgazDurum == "orta")
                return "orta";

            // Tüm kriterler İYİ ise -> İYİ
            return "iyi";
        }

        /// <summary>
        /// Tedarikçi durumunu tedarikçi emisyon yoğunluğuna göre belirler
        /// Kriterler:
        /// - İYİ: Tedarikçi emisyon yoğunluğu ≤ 500 kg CO₂e/çalışan
        /// - ORTA: Tedarikçi emisyon yoğunluğu 501 - 1000 kg CO₂e/çalışan
        /// - KÖTÜ: Tedarikçi emisyon yoğunluğu > 1000 kg CO₂e/çalışan
        /// </summary>
        /// <param name="tedarikciEmisyonYogunlugu">Tedarikçi emisyon yoğunluğu (kg CO2e/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetTedarikciDurum(decimal tedarikciEmisyonYogunlugu)
        {
            if (tedarikciEmisyonYogunlugu <= 500) return "iyi";   // Düşük tedarikçi emisyon yoğunluğu
            if (tedarikciEmisyonYogunlugu <= 1000) return "orta";  // Orta seviye tedarikçi emisyon yoğunluğu
            return "kötü";                                          // Yüksek tedarikçi emisyon yoğunluğu
        }

        /// <summary>
        /// Durum string'ini kullanıcı dostu açıklamaya çevirir
        /// </summary>
        /// <param name="durum">Durum string'i ("iyi", "orta", "kötü")</param>
        /// <returns>Kullanıcı dostu açıklama ("İyi Seviyede", "Orta Seviyede", "Kötü Seviyede")</returns>
        private string GetDurumAciklama(string durum)
        {
            switch (durum.ToLower())
            {
                case "iyi": return "İyi Seviyede";
                case "orta": return "Orta Seviyede";
                case "kötü": return "Kötü Seviyede";
                default: return "Bilinmiyor";
            }
        }

        /// <summary>
        /// Durum string'ini progress bar değerine çevirir
        /// Progress bar'lar 0-100 arası değer alır
        /// </summary>
        /// <param name="durum">Durum string'i ("iyi", "orta", "kötü")</param>
        /// <returns>Progress bar değeri (İyi=100, Orta=50, Kötü=0)</returns>
        private int GetDurumSkoru(string durum)
        {
            switch (durum.ToLower())
            {
                case "iyi": return 100;   // İyi durum = %100 dolu progress bar
                case "orta": return 50;    // Orta durum = %50 dolu progress bar
                case "kötü": return 0;     // Kötü durum = %0 dolu progress bar
                default: return 0;
            }
        }

        /// <summary>
        /// Atık progress bar değerini geri dönüşüm oranına göre hesaplar
        /// Geri dönüşüm oranı %0-100 arası olduğu için direkt kullanılır
        /// </summary>
        /// <param name="geriDonusumOrani">Geri dönüşüm oranı (%)</param>
        /// <returns>Progress bar değeri (0-100)</returns>
        private int GetAtikProgressBar(decimal geriDonusumOrani)
        {
            // Geri dönüşüm oranı zaten %0-100 arası, direkt kullan
            int deger = (int)Math.Round(geriDonusumOrani);
            // 0-100 arası sınırla
            return Math.Max(0, Math.Min(100, deger));
        }

        /// <summary>
        /// Emisyon progress bar değerini emisyon yoğunluğuna göre hesaplar
        /// İyi: ≤1500, Orta: 1501-3000, Kötü: >3000
        /// Progress bar: İyi seviyede = 100%, Orta seviyede = 50%, Kötü seviyede = 0%
        /// Aralarında lineer interpolasyon yapılır
        /// </summary>
        /// <param name="emisyonPerCalisan">Çalışan başına emisyon yoğunluğu (kg CO₂e/çalışan)</param>
        /// <returns>Progress bar değeri (0-100)</returns>
        private int GetEmisyonProgressBar(decimal emisyonPerCalisan)
        {
            decimal iyiSinir = 1500;   // İyi üst sınırı
            decimal ortaSinir = 3000;   // Orta üst sınırı (Kötü başlangıcı)
            
            if (emisyonPerCalisan <= iyiSinir)
            {
                // İyi aralığı: 0-1500 → 100-75% (lineer)
                decimal yuzde = 100 - (emisyonPerCalisan / iyiSinir) * 25;
                return Math.Max(75, Math.Min(100, (int)Math.Round(yuzde)));
            }
            else if (emisyonPerCalisan <= ortaSinir)
            {
                // Orta aralığı: 1501-3000 → 75-25% (lineer)
                decimal aralik = ortaSinir - iyiSinir;
                decimal fark = emisyonPerCalisan - iyiSinir;
                decimal yuzde = 75 - (fark / aralik) * 50;
                return Math.Max(25, Math.Min(75, (int)Math.Round(yuzde)));
            }
            else
            {
                // Kötü aralığı: >3000 → 25-0% (lineer, maksimum 6000'e kadar)
                decimal maksimum = 6000; // Kötü için maksimum referans değer
                if (emisyonPerCalisan >= maksimum) return 0;
                decimal aralik = maksimum - ortaSinir;
                decimal fark = emisyonPerCalisan - ortaSinir;
                decimal yuzde = 25 - (fark / aralik) * 25;
                return Math.Max(0, Math.Min(25, (int)Math.Round(yuzde)));
            }
        }

        /// <summary>
        /// Enerji progress bar değerini enerji yoğunluğuna göre hesaplar
        /// İyi: <3000, Orta: 3000-5000, Kötü: >5000
        /// Progress bar: İyi seviyede = 100%, Orta seviyede = 50%, Kötü seviyede = 0%
        /// Aralarında lineer interpolasyon yapılır
        /// </summary>
        /// <param name="enerjiYogunlugu">Enerji yoğunluğu (kWh/çalışan)</param>
        /// <returns>Progress bar değeri (0-100)</returns>
        private int GetEnerjiProgressBar(decimal enerjiYogunlugu)
        {
            decimal iyiSinir = 3000;   // İyi üst sınırı
            decimal ortaSinir = 5000;   // Orta üst sınırı (Kötü başlangıcı)
            
            if (enerjiYogunlugu < iyiSinir)
            {
                // İyi aralığı: 0-3000 → 100-75% (lineer)
                decimal yuzde = 100 - (enerjiYogunlugu / iyiSinir) * 25;
                return Math.Max(75, Math.Min(100, (int)Math.Round(yuzde)));
            }
            else if (enerjiYogunlugu <= ortaSinir)
            {
                // Orta aralığı: 3000-5000 → 75-25% (lineer)
                decimal aralik = ortaSinir - iyiSinir;
                decimal fark = enerjiYogunlugu - iyiSinir;
                decimal yuzde = 75 - (fark / aralik) * 50;
                return Math.Max(25, Math.Min(75, (int)Math.Round(yuzde)));
            }
            else
            {
                // Kötü aralığı: >5000 → 25-0% (lineer, maksimum 100000'e kadar)
                decimal maksimum = 100000; // Kötü için maksimum referans değer
                if (enerjiYogunlugu >= maksimum) return 0;
                decimal aralik = maksimum - ortaSinir;
                decimal fark = enerjiYogunlugu - ortaSinir;
                decimal yuzde = 25 - (fark / aralik) * 25;
                return Math.Max(0, Math.Min(25, (int)Math.Round(yuzde)));
            }
        }

        /// <summary>
        /// Su progress bar değerini su yoğunluğuna göre hesaplar
        /// İyi: <30, Orta: 30-50, Kötü: >50
        /// Progress bar: İyi seviyede = 100%, Orta seviyede = 50%, Kötü seviyede = 0%
        /// Aralarında lineer interpolasyon yapılır
        /// </summary>
        /// <param name="suYogunlugu">Su yoğunluğu (m³/çalışan)</param>
        /// <returns>Progress bar değeri (0-100)</returns>
        private int GetSuProgressBar(decimal suYogunlugu)
        {
            decimal iyiSinir = 30;   // İyi üst sınırı
            decimal ortaSinir = 50;   // Orta üst sınırı (Kötü başlangıcı)
            
            if (suYogunlugu < iyiSinir)
            {
                // İyi aralığı: 0-30 → 100-75% (lineer)
                decimal yuzde = 100 - (suYogunlugu / iyiSinir) * 25;
                return Math.Max(75, Math.Min(100, (int)Math.Round(yuzde)));
            }
            else if (suYogunlugu <= ortaSinir)
            {
                // Orta aralığı: 30-50 → 75-25% (lineer)
                decimal aralik = ortaSinir - iyiSinir;
                decimal fark = suYogunlugu - iyiSinir;
                decimal yuzde = 75 - (fark / aralik) * 50;
                return Math.Max(25, Math.Min(75, (int)Math.Round(yuzde)));
            }
            else
            {
                // Kötü aralığı: >50 → 25-0% (lineer, maksimum 10000'e kadar)
                decimal maksimum = 10000; // Kötü için maksimum referans değer
                if (suYogunlugu >= maksimum) return 0;
                decimal aralik = maksimum - ortaSinir;
                decimal fark = suYogunlugu - ortaSinir;
                decimal yuzde = 25 - (fark / aralik) * 25;
                return Math.Max(0, Math.Min(25, (int)Math.Round(yuzde)));
            }
        }

        /// <summary>
        /// Tedarikçi progress bar değerini tedarikçi emisyon yoğunluğuna göre hesaplar
        /// İyi: ≤500, Orta: 501-1000, Kötü: >1000
        /// Progress bar: İyi seviyede = 100%, Orta seviyede = 50%, Kötü seviyede = 0%
        /// Aralarında lineer interpolasyon yapılır
        /// </summary>
        /// <param name="tedarikciEmisyonYogunlugu">Tedarikçi emisyon yoğunluğu (kg CO₂e/çalışan)</param>
        /// <returns>Progress bar değeri (0-100)</returns>
        private int GetTedarikciProgressBar(decimal tedarikciEmisyonYogunlugu)
        {
            decimal iyiSinir = 500;   // İyi üst sınırı
            decimal ortaSinir = 1000;   // Orta üst sınırı (Kötü başlangıcı)
            
            if (tedarikciEmisyonYogunlugu <= iyiSinir)
            {
                // İyi aralığı: 0-500 → 100-75% (lineer)
                decimal yuzde = 100 - (tedarikciEmisyonYogunlugu / iyiSinir) * 25;
                return Math.Max(75, Math.Min(100, (int)Math.Round(yuzde)));
            }
            else if (tedarikciEmisyonYogunlugu <= ortaSinir)
            {
                // Orta aralığı: 501-1000 → 75-25% (lineer)
                decimal aralik = ortaSinir - iyiSinir;
                decimal fark = tedarikciEmisyonYogunlugu - iyiSinir;
                decimal yuzde = 75 - (fark / aralik) * 50;
                return Math.Max(25, Math.Min(75, (int)Math.Round(yuzde)));
            }
            else
            {
                // Kötü aralığı: >1000 → 25-0% (lineer, maksimum 5000'e kadar)
                decimal maksimum = 5000; // Kötü için maksimum referans değer
                if (tedarikciEmisyonYogunlugu >= maksimum) return 0;
                decimal aralik = maksimum - ortaSinir;
                decimal fark = tedarikciEmisyonYogunlugu - ortaSinir;
                decimal yuzde = 25 - (fark / aralik) * 25;
                return Math.Max(0, Math.Min(25, (int)Math.Round(yuzde)));
            }
        }

        /// <summary>
        /// Su durumunu su yoğunluğuna göre belirler
        /// Kriterler:
        /// - İYİ: Su yoğunluğu < 30 m³/çalışan
        /// - ORTA: Su yoğunluğu 30 - 50 m³/çalışan
        /// - KÖTÜ: Su yoğunluğu > 50 m³/çalışan
        /// </summary>
        /// <param name="suYogunlugu">Su yoğunluğu (m³/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetSuDurum(decimal suYogunlugu)
        {
            if (suYogunlugu < 30) return "iyi";      // Düşük su yoğunluğu
            if (suYogunlugu <= 50) return "orta";    // Orta seviye su yoğunluğu
            return "kötü";                            // Yüksek su yoğunluğu
        }

        /// <summary>
        /// Enerji durumunu enerji yoğunluğuna göre belirler
        /// Kriterler:
        /// - İYİ: Enerji yoğunluğu < 3.000 kWh/çalışan
        /// - ORTA: Enerji yoğunluğu 3.000 - 5.000 kWh/çalışan
        /// - KÖTÜ: Enerji yoğunluğu > 5.000 kWh/çalışan
        /// </summary>
        /// <param name="enerjiYogunlugu">Enerji yoğunluğu (kWh/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetEnerjiDurum(decimal enerjiYogunlugu)
        {
            if (enerjiYogunlugu < 3000) return "iyi";    // Düşük enerji yoğunluğu
            if (enerjiYogunlugu <= 5000) return "orta";   // Orta seviye enerji yoğunluğu
            return "kötü";                                 // Yüksek enerji yoğunluğu
        }

        /// <summary>
        /// Doğalgaz durumunu doğalgaz yoğunluğuna göre belirler
        /// Kriterler:
        /// - İYİ: Doğalgaz yoğunluğu < 500 m³/çalışan
        /// - ORTA: Doğalgaz yoğunluğu 500 - 1.000 m³/çalışan
        /// - KÖTÜ: Doğalgaz yoğunluğu > 1.000 m³/çalışan
        /// </summary>
        /// <param name="dogalgazYogunlugu">Doğalgaz yoğunluğu (m³/çalışan)</param>
        /// <returns>Durum string'i: "iyi", "orta" veya "kötü"</returns>
        private string GetDogalgazDurum(decimal dogalgazYogunlugu)
        {
            if (dogalgazYogunlugu < 500) return "iyi";      // Düşük doğalgaz yoğunluğu
            if (dogalgazYogunlugu <= 1000) return "orta";   // Orta seviye doğalgaz yoğunluğu
            return "kötü";                                   // Yüksek doğalgaz yoğunluğu
        }

        /// <summary>
        /// Filtrele butonu tıklandığında çalışır
        /// Seçilen tarih aralığı ve kullanıcıya göre yeniden hesaplama yapar
        /// </summary>
        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            Hesapla(); // Ana hesaplama fonksiyonunu çağır
        }

        /// <summary>
        /// Bildirimler ikonu tıklandığında çalışır
        /// Bildirimler formunu açar ve mevcut formu gizler
        /// </summary>
        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();      // Bildirimler formunu göster
            this.Hide();   // Mevcut formu gizle
        }

        /// <summary>
        /// Geri Dön butonu tıklandığında çalışır
        /// Admin Dashboard formuna geri döner
        /// </summary>
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();      // Admin Dashboard formunu göster
            this.Hide();    // Mevcut formu gizle
        }

        private void YesilSkorKarti_Load(object sender, EventArgs e)
        {
             
        }
    }
}
