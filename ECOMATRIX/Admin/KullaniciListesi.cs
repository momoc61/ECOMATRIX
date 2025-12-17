using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciListesi : Form
    {
        public KullaniciListesi()
        {
            InitializeComponent();
        }

        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void btnYeniKullanici_Click(object sender, EventArgs e)
        {
            YeniKullaniciListesi yk = new YeniKullaniciListesi();
            yk.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void KullaniciListesi_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            VerileriYukle();

            // Düzenle butonu
            if (!dGVKullanicilar.Columns.Contains("btnDuzenle"))
            {
                DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                btnEdit.HeaderText = "Kaydet";
                btnEdit.Text = "Kaydet";
                btnEdit.Name = "btnDuzenle";
                btnEdit.UseColumnTextForButtonValue = true;
                dGVKullanicilar.Columns.Add(btnEdit);
            }

            // Sil butonu İSTEDİĞİN GİBİ KALDIRILDI ❗

            // Aktif / pasif butonu
            if (!dGVKullanicilar.Columns.Contains("btnDurum"))
            {
                DataGridViewButtonColumn btnToggle = new DataGridViewButtonColumn();
                btnToggle.HeaderText = "Aktif / Pasif";
                btnToggle.Text = "Değiştir";
                btnToggle.Name = "btnDurum";
                btnToggle.UseColumnTextForButtonValue = true;
                dGVKullanicilar.Columns.Add(btnToggle);
            }

            dGVKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dGVKullanicilar.CellContentClick += dGVKullanicilar_CellContentClick;
        }

        // TABLOYU YÜKLE
        private void VerileriYukle()
        {
            string query = "SELECT kullanici_id, kullanici_adi, email, sifre, rol, olusturma_tarihi, son_giris, durum FROM kullanicilar";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dGVKullanicilar.DataSource = dt;
            }
        }

        // TABLODAKİ HÜCRELERE BUTON TIKLANINCA
        private void dGVKullanicilar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dGVKullanicilar.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(dGVKullanicilar.Rows[e.RowIndex].Cells["kullanici_id"].Value);

            // ✔ 1. KAYDET BUTONU (Düzenle)
            if (columnName == "btnDuzenle")
            {
                KullaniciGuncelle(e.RowIndex, id);
            }

            // ✔ 2. AKTİF/PASİF BUTONU
            if (columnName == "btnDurum")
            {
                int mevcutDurum = Convert.ToInt32(dGVKullanicilar.Rows[e.RowIndex].Cells["durum"].Value);
                int yeniDurum = mevcutDurum == 1 ? 0 : 1;
                DurumDegistir(id, yeniDurum);
            }
        }

        // ✔ VERİTABANINA GÜNCELLEME (DGV DEĞİŞTİR → KAYDET → SQL)
        private void KullaniciGuncelle(int rowIndex, int id)
        {
            string kullaniciAdi = dGVKullanicilar.Rows[rowIndex].Cells["kullanici_adi"].Value.ToString();
            string email = dGVKullanicilar.Rows[rowIndex].Cells["email"].Value.ToString();
            string rol = dGVKullanicilar.Rows[rowIndex].Cells["rol"].Value.ToString();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = @"UPDATE kullanicilar 
                                 SET kullanici_adi=@adi, email=@mail, rol=@rol 
                                 WHERE kullanici_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@adi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@mail", email);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kullanıcı bilgileri güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VerileriYukle();
        }

        // ✔ AKTİF/PASİF DEĞİŞTİR
        private void DurumDegistir(int id, int yeniDurum)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "UPDATE kullanicilar SET durum=@durum WHERE kullanici_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@durum", yeniDurum);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            string durumText = yeniDurum == 1 ? "Aktif" : "Pasif";
            MessageBox.Show($"Kullanıcı artık {durumText}!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            VerileriYukle();
        }
    }
}
