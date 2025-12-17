using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniMakineZimmetleme : Form
    {
        string connStr = "server=localhost;database=sdgg;user=root;password=;";

        public YeniMakineZimmetleme()
        {
            InitializeComponent();
        }

       

        // 🔹 Çalışanları ComboBox'a yükle
        private void CalisanlariYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT kullanici_id, kullanici_adi FROM kullanicilar WHERE rol='kullanici' OR rol='personel'";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cBCalisanAdi.DataSource = dt;
                    cBCalisanAdi.DisplayMember = "kullanici_adi";
                    cBCalisanAdi.ValueMember = "kullanici_id";
                    cBCalisanAdi.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Çalışan listesi yüklenemedi: " + ex.Message);
            }
        }

        // 🔹 Makineleri ComboBox'a yükle
        private void MakineleriYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT makine_id, makine_adi FROM makineler WHERE aktif = 1";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cBMakineAdi.DataSource = dt;
                    cBMakineAdi.DisplayMember = "makine_adi";
                    cBMakineAdi.ValueMember = "makine_id";
                    cBMakineAdi.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Makine listesi yüklenemedi: " + ex.Message);
            }
        }

        // 🔹 Yeni zimmet kaydı oluştur
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cBCalisanAdi.SelectedIndex == -1 || cBMakineAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen hem çalışan hem de makine seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // Önce aynı makine zaten aktif zimmetli mi kontrol et
                    string checkQuery = "SELECT COUNT(*) FROM makine_zimmetleri WHERE makine_id=@makine_id AND aktif=1";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@makine_id", cBMakineAdi.SelectedValue);
                    int aktifZimmet = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (aktifZimmet > 0)
                    {
                        MessageBox.Show("Bu makine zaten bir çalışana zimmetli!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Yeni zimmet ekle
                    string insertQuery = @"
                        INSERT INTO makine_zimmetleri (makine_id, kullanici_id, zimmet_tarihi, aktif)
                        VALUES (@makine_id, @kullanici_id, NOW(), 1)";
                    MySqlCommand cmd = new MySqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@makine_id", cBMakineAdi.SelectedValue);
                    cmd.Parameters.AddWithValue("@kullanici_id", cBCalisanAdi.SelectedValue);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Zimmet başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    AktifZimmetleriYukle();
                    cBCalisanAdi.SelectedIndex = -1;
                    cBMakineAdi.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zimmet kaydı sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Alt tabloya mevcut aktif zimmetleri yükle
        private void AktifZimmetleriYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            z.zimmet_id AS 'Zimmet No',
                            k.kullanici_adi AS 'Çalışan Adı',
                            m.makine_adi AS 'Makine Adı',
                            DATE(z.zimmet_tarihi) AS 'Tarih',
                            TIME(z.zimmet_tarihi) AS 'Saat'
                        FROM makine_zimmetleri z
                        LEFT JOIN kullanicilar k ON k.kullanici_id = z.kullanici_id
                        LEFT JOIN makineler m ON m.makine_id = z.makine_id
                        WHERE z.aktif = 1
                        ORDER BY z.zimmet_tarihi DESC";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dGVZimmet.DataSource = dt;
                    dGVZimmet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zimmet listesi yüklenemedi: " + ex.Message);
            }
        }

        // 🔹 Vazgeç → seçimleri temizle
        private void btnVazgec_Click(object sender, EventArgs e)
        {
            cBCalisanAdi.SelectedIndex = -1;
            cBMakineAdi.SelectedIndex = -1;
        }

        // 🔹 Geri dön
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            MakineZimmetleme mz = new MakineZimmetleme();
            mz.Show();
            this.Hide();
        }

        // 🔹 Bildirim ikonuna tıklama
        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void YeniMakineZimmetleme_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            CalisanlariYukle();
            MakineleriYukle();
            AktifZimmetleriYukle();


        }
    }
}
