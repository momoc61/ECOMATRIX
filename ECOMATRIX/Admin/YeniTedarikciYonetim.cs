using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class YeniTedarikciYonetim : Form
    {
        string connectionString = "server=localhost;database=sdgg;user=root;password=;";

        public class YakitItem
        {
            public int Id { get; set; }
            public string Ad { get; set; }
            public decimal EmisyonFaktoru { get; set; }
            public override string ToString() => Ad;
        }

        public class TedarikciItem
        {
            public int Id { get; set; }
            public string Ad { get; set; }
            public override string ToString() => Ad;
        }

        public YeniTedarikciYonetim()
        {
            InitializeComponent();
        }

        

        // ------------------------------
        // YAKIT TÜRLERİ GETİR
        // ------------------------------
        private void LoadYakitTurleri()
        {
            checkedListBoxYakit.Items.Clear();

            string sql = "SELECT yakit_turu_id, ad, emisyon_faktoru FROM yakittürleri";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxYakit.Items.Add(new YakitItem
                        {
                            Id = dr.GetInt32("yakit_turu_id"),
                            Ad = dr.GetString("ad"),
                            EmisyonFaktoru = dr.GetDecimal("emisyon_faktoru")
                        });
                    }
                }
            }

            checkedListBoxYakit.SelectionMode = SelectionMode.One;
            // CheckedListBox'ı tek seçim (single-check) moduna al
            checkedListBoxYakit.ItemCheck += CheckedListBox_SingleSelect;
        }

        // ------------------------------
        // TEDARİKÇİ FİRMALARI GETİR
        // ------------------------------
        private void LoadTedarikciFirmalar()
        {
            checkedListBoxTedarikci.Items.Clear();

            string sql = "SELECT tedarikci_id, tedarikci_ad FROM tedarikci_firmalar WHERE aktif = 1";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        checkedListBoxTedarikci.Items.Add(new TedarikciItem
                        {
                            Id = dr.GetInt32("tedarikci_id"),
                            Ad = dr.GetString("tedarikci_ad")
                        });
                    }
                }
            }

            checkedListBoxTedarikci.SelectionMode = SelectionMode.One;
            // CheckedListBox'ı tek seçim (single-check) moduna al
            checkedListBoxTedarikci.ItemCheck += CheckedListBox_SingleSelect;
        }

        // ------------------------------
        // KAYDEDİLMİŞ KAYITLARI GETİR
        // ------------------------------
        private void LoadKayitliTedarikciVerileri()
        {
            string sql = @"
                SELECT 
                    t.tedarikci_kayit_id,
                    f.tedarikci_ad,
                    y.ad AS yakit_turu,
                    t.tuketim,
                    t.mesafe,
                    t.emisyon,
                    t.olcum_tarihi,
                    t.aciklama
                FROM tedarikciler t
                INNER JOIN tedarikci_firmalar f ON f.tedarikci_id = t.tedarikci_id
                INNER JOIN yakittürleri y ON y.yakit_turu_id = t.yakit_turu_id
                ORDER BY t.tedarikci_kayit_id DESC";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var da = new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dGVTedarikciler.DataSource = dt;
                }
            }
        }

        // ------------------------------
        // CheckedListBox TEK SEÇİM (SINGLE-CHECK) ORTAK METOT
        // ------------------------------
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

        // ------------------------------
        // FORM TEMİZLE
        // ------------------------------
        private void Temizle()
        {
            txtTuketim.Clear();
            txtMesafe.Clear();
            checkedListBoxTedarikci.ClearSelected();
            checkedListBoxYakit.ClearSelected();
            // Checkbox'ları da temizle
            for (int i = 0; i < checkedListBoxTedarikci.Items.Count; i++)
                checkedListBoxTedarikci.SetItemChecked(i, false);
            for (int i = 0; i < checkedListBoxYakit.Items.Count; i++)
                checkedListBoxYakit.SetItemChecked(i, false);
            txtAciklama.Clear();
        }
        // ------------------------------
        // FORM LOAD
        // ------------------------------
        private void YeniTedarikciYonetim_Load_1(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            LoadYakitTurleri();
            LoadTedarikciFirmalar();
            LoadKayitliTedarikciVerileri();
        }


        // ------------------------------
        // KAYDET
        // ------------------------------

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            if (checkedListBoxTedarikci.CheckedItems.Count == 0)
            {
                MessageBox.Show("Lütfen tedarikçi seçin!");
                return;
            }

            if (checkedListBoxYakit.CheckedItems.Count == 0)
            {
                MessageBox.Show("Lütfen yakıt türü seçin!");
                return;
            }

            if (!decimal.TryParse(txtTuketim.Text, out decimal tuketimL100))
            {
                MessageBox.Show("Tüketim (L/100km) geçersiz!");
                return;
            }

            if (!decimal.TryParse(txtMesafe.Text, out decimal mesafeKm))
            {
                MessageBox.Show("Mesafe (km) geçersiz!");
                return;
            }



            TedarikciItem firma = (TedarikciItem)checkedListBoxTedarikci.CheckedItems[0];
            YakitItem yakit = (YakitItem)checkedListBoxYakit.CheckedItems[0];

            // Toplam litre
            decimal toplamLitre = (tuketimL100 / 100m) * mesafeKm;

            // Emisyon hesaplama
            decimal emisyon = toplamLitre * yakit.EmisyonFaktoru;

            string aciklama = txtAciklama.Text.Trim();

            string sql = @"
                INSERT INTO tedarikciler
                (tedarikci_id, yakit_turu_id, tuketim, mesafe, emisyon, olcum_tarihi, aciklama, olusturma_tarihi)
                VALUES
                (@tID, @yID, @tuketim, @mesafe, @emisyon, CURDATE(), @aciklama, NOW())";

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tID", firma.Id);
                        cmd.Parameters.AddWithValue("@yID", yakit.Id);
                        cmd.Parameters.AddWithValue("@tuketim", tuketimL100);
                        cmd.Parameters.AddWithValue("@mesafe", mesafeKm);
                        cmd.Parameters.AddWithValue("@emisyon", emisyon);
                        cmd.Parameters.AddWithValue("@aciklama", aciklama);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Tedarikçi kaydı başarıyla eklendi!");

                Temizle();
                LoadKayitliTedarikciVerileri();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }

        private void btnVazgec_Click_1(object sender, EventArgs e)
        {
            txtAciklama.Clear();
            txtMesafe.Clear();
            txtTuketim.Clear();
            checkedListBoxTedarikci.ClearSelected();
            checkedListBoxYakit.ClearSelected();
            // Checkbox'ları da temizle
            for (int i = 0; i < checkedListBoxTedarikci.Items.Count; i++)
                checkedListBoxTedarikci.SetItemChecked(i, false);
            for (int i = 0; i < checkedListBoxYakit.Items.Count; i++)
                checkedListBoxYakit.SetItemChecked(i, false);
        }

        private void btnGeriDon_Click_1(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void pBBildirimler_Click_1(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void txtTuketim_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtMesafe_KeyPress(object sender, KeyPressEventArgs e)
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
