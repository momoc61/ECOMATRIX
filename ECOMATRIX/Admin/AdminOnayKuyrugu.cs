using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ECOMATRIX.Admin
{
    public partial class AdminOnayKuyrugu : Form
    {
        private string connectionString = "server=localhost;database=sdgg;user=root;password=;";
        private DataTable pendingData;

        public AdminOnayKuyrugu()
        {
            InitializeComponent();
        }

        private void AdminOnayKuyrugu_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            cmbVeriTuru.SelectedIndex = 0;
            LoadPendingData();
        }

        private void LoadPendingData()
        {
            try
            {
                string veriTuru = cmbVeriTuru.SelectedItem?.ToString() ?? "Tümü";
                pendingData = new DataTable();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";

                    // ======================================================
                    // 1) TÜMÜ  (Atık + Tüketim + Emisyon + Makine)
                    //    → Tüm string alanlar CONVERT(... USING utf8mb4)
                    // ======================================================
                    if (veriTuru == "Tümü")
                    {
                        query = @"
                        SELECT 
                            CONVERT('Atık' USING utf8mb4) AS veri_turu,
                            a.atik_id AS kayit_id,
                            a.kullanici_id,
                            CONVERT(at.atik_turu_adi USING utf8mb4) AS detay_bilgi,
                            IFNULL(ad.toplam_atik,0) AS miktar,
                            CONVERT(a.birim USING utf8mb4) AS birim,
                            a.toplama_tarihi AS kayit_tarihi,
                            CONVERT(a.aciklama USING utf8mb4) AS aciklama,
                            a.durum
                        FROM atik_yonetimi a
                        LEFT JOIN atik_detay ad ON ad.atik_id = a.atik_id
                        INNER JOIN atik_turleri at ON at.atik_turu_id = a.atik_turu_id
                        WHERE a.durum = 'beklemede'

                        UNION ALL

                        SELECT
                            CONVERT('Tüketim' USING utf8mb4) AS veri_turu,
                            t.tuketim_id AS kayit_id,
                            t.kullanici_id,
                            CONVERT(CONCAT(
                                'Elektrik: ', IFNULL(t.elektrik,0),
                                ' | Su: ', IFNULL(t.su,0),
                                ' | Doğalgaz: ', IFNULL(t.dogalgaz,0)
                            ) USING utf8mb4) AS detay_bilgi,
                            (IFNULL(t.elektrik,0) + IFNULL(t.su,0) + IFNULL(t.dogalgaz,0)) AS miktar,
                            CONVERT('kWh/m³' USING utf8mb4) AS birim,
                            t.kayit_tarihi AS kayit_tarihi,
                            CONVERT(t.aciklama USING utf8mb4) AS aciklama,
                            t.durum
                        FROM tuketim t
                        WHERE t.durum = 'beklemede'

                        UNION ALL

                        SELECT
                            CONVERT('Emisyon' USING utf8mb4) AS veri_turu,
                            e.emisyon_id AS kayit_id,
                            e.kullanici_id,
                            CONVERT(CONCAT(s.scope_adi, ' - ', et.emisyon_adi) USING utf8mb4) AS detay_bilgi,
                            e.toplam_emisyon AS miktar,
                            CONVERT(et.birim USING utf8mb4) AS birim,
                            e.olcum_tarihi AS kayit_tarihi,
                            CONVERT(e.aciklama USING utf8mb4) AS aciklama,
                            e.durum
                        FROM emisyonlar e
                        INNER JOIN emisyon_turleri et ON et.emisyon_turu_id = e.emisyon_turu_id
                        INNER JOIN scope_turleri s ON s.scope_id = e.scope_id
                        WHERE e.durum = 'beklemede'

                        UNION ALL

                        SELECT
                            CONVERT('Makine' USING utf8mb4) AS veri_turu,
                            mv.veri_id AS kayit_id,
                            mv.kullanici_id,
                            CONVERT(CONCAT(
                                'Makine ID: ', mv.makine_id,
                                ' | Elektrik: ', mv.elektrik_tuketimi,
                                ' | Su: ', mv.su_tuketimi,
                                ' | Üretim: ', mv.uretilen_adet
                            ) USING utf8mb4) AS detay_bilgi,
                            (IFNULL(mv.elektrik_tuketimi,0) + IFNULL(mv.su_tuketimi,0)) AS miktar,
                            CONVERT('kWh/m³' USING utf8mb4) AS birim,
                            mv.kayit_tarihi AS kayit_tarihi,
                            CONVERT('' USING utf8mb4) AS aciklama,
                            mv.durum
                        FROM makine_verileri mv
                        WHERE mv.durum = 'beklemede'

                        ORDER BY kayit_tarihi DESC";
                    }
                    // ============================================
                    // 2) SADECE ATIK VERİLERİ
                    // ============================================
                    else if (veriTuru == "Atık Verileri")
                    {
                        query = @"
                        SELECT
                            CONVERT('Atık' USING utf8mb4) AS veri_turu,
                            a.atik_id AS kayit_id,
                            a.kullanici_id,
                            CONVERT(at.atik_turu_adi USING utf8mb4) AS detay_bilgi,
                            IFNULL(ad.toplam_atik,0) AS miktar,
                            CONVERT(a.birim USING utf8mb4) AS birim,
                            a.toplama_tarihi AS kayit_tarihi,
                            CONVERT(a.aciklama USING utf8mb4) AS aciklama,
                            a.durum
                        FROM atik_yonetimi a
                        LEFT JOIN atik_detay ad ON ad.atik_id = a.atik_id
                        INNER JOIN atik_turleri at ON at.atik_turu_id = a.atik_turu_id
                        WHERE a.durum='beklemede'
                        ORDER BY a.toplama_tarihi DESC";
                    }
                    // ============================================
                    // 3) SADECE TÜKETİM VERİLERİ
                    // ============================================
                    else if (veriTuru == "Tüketim Verileri")
                    {
                        query = @"
                        SELECT
                            CONVERT('Tüketim' USING utf8mb4) AS veri_turu,
                            tuketim_id AS kayit_id,
                            kullanici_id,
                            CONVERT(CONCAT(
                                'Elektrik: ', IFNULL(elektrik,0),
                                ' | Su: ', IFNULL(su,0),
                                ' | Doğalgaz: ', IFNULL(dogalgaz,0)
                            ) USING utf8mb4) AS detay_bilgi,
                            (IFNULL(elektrik,0)+IFNULL(su,0)+IFNULL(dogalgaz,0)) AS miktar,
                            CONVERT('kWh/m³' USING utf8mb4) AS birim,
                            kayit_tarihi AS kayit_tarihi,
                            CONVERT(aciklama USING utf8mb4) AS aciklama,
                            durum
                        FROM tuketim
                        WHERE durum='beklemede'
                        ORDER BY kayit_tarihi DESC";
                    }
                    // ============================================
                    // 4) SADECE EMİSYON VERİLERİ
                    // ============================================
                    else if (veriTuru == "Emisyon Verileri")
                    {
                        query = @"
                        SELECT
                            CONVERT('Emisyon' USING utf8mb4) AS veri_turu,
                            e.emisyon_id AS kayit_id,
                            e.kullanici_id,
                            CONVERT(CONCAT(s.scope_adi,' - ', et.emisyon_adi) USING utf8mb4) AS detay_bilgi,
                            e.toplam_emisyon AS miktar,
                            CONVERT(et.birim USING utf8mb4) AS birim,
                            e.olcum_tarihi AS kayit_tarihi,
                            CONVERT(e.aciklama USING utf8mb4) AS aciklama,
                            e.durum
                        FROM emisyonlar e
                        INNER JOIN emisyon_turleri et ON et.emisyon_turu_id = e.emisyon_turu_id
                        INNER JOIN scope_turleri s ON s.scope_id = e.scope_id
                        WHERE e.durum='beklemede'
                        ORDER BY e.olcum_tarihi DESC";
                    }
                    // ============================================
                    // 5) SADECE MAKİNE VERİLERİ
                    // ============================================
                    else if (veriTuru == "Makine Verileri")
                    {
                        query = @"
                        SELECT
                            CONVERT('Makine' USING utf8mb4) AS veri_turu,
                            veri_id AS kayit_id,
                            kullanici_id,
                            CONVERT(CONCAT(
                                'Makine ID: ', makine_id,
                                ' | Elektrik: ', elektrik_tuketimi,
                                ' | Su: ', su_tuketimi,
                                ' | Üretim: ', uretilen_adet
                            ) USING utf8mb4) AS detay_bilgi,
                            (IFNULL(elektrik_tuketimi,0)+IFNULL(su_tuketimi,0)) AS miktar,
                            CONVERT('kWh/m³' USING utf8mb4) AS birim,
                            kayit_tarihi AS kayit_tarihi,
                            CONVERT('' USING utf8mb4) AS aciklama,
                            durum
                        FROM makine_verileri
                        WHERE durum='beklemede'
                        ORDER BY kayit_tarihi DESC";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(pendingData);
                    }
                }

                dgvPending.DataSource = pendingData;
                ConfigureDataGridView();
                lblToplamKayit.Text = $"Toplam Kayıt: {pendingData.Rows.Count}";
                txtDetay.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yükleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ============================================================
        //  GRID KOLONLARINI HAZIRLAMA
        // ============================================================
        private void ConfigureDataGridView()
        {
            // Önce eski buton kolonlarını kaldır
            if (dgvPending.Columns.Contains("Onayla"))
                dgvPending.Columns.Remove("Onayla");

            if (dgvPending.Columns.Contains("Reddet"))
                dgvPending.Columns.Remove("Reddet");

            // Kolon başlıklarını düzenle
            if (dgvPending.Columns.Contains("veri_turu"))
                dgvPending.Columns["veri_turu"].HeaderText = "Veri Türü";

            if (dgvPending.Columns.Contains("kayit_id"))
                dgvPending.Columns["kayit_id"].HeaderText = "Kayıt ID";

            if (dgvPending.Columns.Contains("kullanici_id"))
                dgvPending.Columns["kullanici_id"].HeaderText = "Kullanıcı ID";

            if (dgvPending.Columns.Contains("detay_bilgi"))
                dgvPending.Columns["detay_bilgi"].HeaderText = "Detay Bilgi";

            if (dgvPending.Columns.Contains("miktar"))
                dgvPending.Columns["miktar"].HeaderText = "Miktar";

            if (dgvPending.Columns.Contains("birim"))
                dgvPending.Columns["birim"].HeaderText = "Birim";

            if (dgvPending.Columns.Contains("kayit_tarihi"))
                dgvPending.Columns["kayit_tarihi"].HeaderText = "Kayıt Tarihi";

            if (dgvPending.Columns.Contains("aciklama"))
                dgvPending.Columns["aciklama"].HeaderText = "Açıklama";

            if (dgvPending.Columns.Contains("durum"))
                dgvPending.Columns["durum"].Visible = false;

            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ONAYLA butonu
            DataGridViewButtonColumn ok = new DataGridViewButtonColumn();
            ok.Name = "Onayla";
            ok.HeaderText = "Onay";
            ok.Text = "Onayla";
            ok.UseColumnTextForButtonValue = true;
            ok.Width = 80;
            dgvPending.Columns.Add(ok);

            // REDDET butonu
            DataGridViewButtonColumn reject = new DataGridViewButtonColumn();
            reject.Name = "Reddet";
            reject.HeaderText = "Red";
            reject.Text = "Reddet";
            reject.UseColumnTextForButtonValue = true;
            reject.Width = 80;
            dgvPending.Columns.Add(reject);
        }

        // ============================================================
        //  SATIRDAKİ BUTONLARA TIKLAMA
        // ============================================================
        private void dgvPending_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string col = dgvPending.Columns[e.ColumnIndex].Name;

            if (col == "Onayla")
                OnaylaKayit(e.RowIndex);

            else if (col == "Reddet")
                ReddetKayit(e.RowIndex);
        }

        // ============================================================
        //  KAYIT ONAYLAMA
        // ============================================================
        private void OnaylaKayit(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= pendingData.Rows.Count) return;

            DataRow row = pendingData.Rows[rowIndex];
            string veriTuru = row["veri_turu"].ToString();
            int kayitId = Convert.ToInt32(row["kayit_id"]);
            int kullaniciId = Convert.ToInt32(row["kullanici_id"]);

            DialogResult dr = MessageBox.Show(
                "Bu kaydı onaylamak istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string updateQuery = "";

                    if (veriTuru == "Atık")
                        updateQuery = "UPDATE atik_yonetimi SET durum='onaylandi' WHERE atik_id=@id";

                    else if (veriTuru == "Tüketim")
                        updateQuery = "UPDATE tuketim SET durum='onaylandi' WHERE tuketim_id=@id";

                    else if (veriTuru == "Emisyon")
                        updateQuery = "UPDATE emisyonlar SET durum='onaylandi' WHERE emisyon_id=@id";

                    else if (veriTuru == "Makine")
                        updateQuery = "UPDATE makine_verileri SET durum='onaylandi' WHERE veri_id=@id";

                    // Kayıt onaylama
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", kayitId);
                        cmd.ExecuteNonQuery();
                    }

                    // Bildirim mesajı
                    string detay = row["detay_bilgi"].ToString();
                    string mesaj =
                        $"Girdiğiniz {veriTuru.ToLower()} verisi onaylanmıştır.\nDetay: {detay}";

                    string tur =
                        veriTuru == "Atık" ? "atik" :
                        veriTuru == "Tüketim" ? "tuketim" :
                        veriTuru == "Emisyon" ? "emisyon" :
                        "makine";

                    string link =
                        veriTuru == "Atık" ? "kullanici/atik" :
                        veriTuru == "Tüketim" ? "kullanici/tuketim" :
                        veriTuru == "Emisyon" ? "kullanici/emisyon" :
                        "kullanici/makine";

                    // Bildirim ekle
                    string bildirimQuery = @"
                    INSERT INTO bildirimler (kullanici_id, baslik, mesaj, okundu, bildirim_turu, link)
                    VALUES (@kid, 'Kayıt Onaylandı', @mesaj, 0, @tur, @link)";

                    using (MySqlCommand cmd = new MySqlCommand(bildirimQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@kid", kullaniciId);
                        cmd.Parameters.AddWithValue("@mesaj", mesaj);
                        cmd.Parameters.AddWithValue("@tur", tur);
                        cmd.Parameters.AddWithValue("@link", link);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kayıt başarıyla onaylandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPendingData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Onaylama hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ============================================================
        //  KAYIT REDDETME
        // ============================================================
        private void ReddetKayit(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= pendingData.Rows.Count) return;

            DataRow row = pendingData.Rows[rowIndex];
            string veriTuru = row["veri_turu"].ToString();
            int kayitId = Convert.ToInt32(row["kayit_id"]);
            int kullaniciId = Convert.ToInt32(row["kullanici_id"]);

            // RED NEDENİ FORMU AÇ
            using (FormRedNedeni frm = new FormRedNedeni())
            {
                if (frm.ShowDialog() != DialogResult.OK)
                    return;

                string redNedeni = frm.RedNedeni;

                if (string.IsNullOrWhiteSpace(redNedeni))
                {
                    MessageBox.Show("Lütfen red nedeni giriniz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    "Bu kaydı reddetmek istediğinize emin misiniz?",
                    "Onay Gerekiyor",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr != DialogResult.Yes)
                    return;

                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();

                        // -------------------------------
                        //  SİLİNECEK TABLO TESPİTİ
                        // -------------------------------
                        if (veriTuru == "Atık")
                        {
                            // Önce detay tablosu
                            using (MySqlCommand cmd = new MySqlCommand(
                                "DELETE FROM atik_detay WHERE atik_id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", kayitId);
                                cmd.ExecuteNonQuery();
                            }

                            // Sonra ana tablo
                            using (MySqlCommand cmd = new MySqlCommand(
                                "DELETE FROM atik_yonetimi WHERE atik_id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", kayitId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (veriTuru == "Tüketim")
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                                "DELETE FROM tuketim WHERE tuketim_id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", kayitId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (veriTuru == "Emisyon")
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                                "DELETE FROM emisyonlar WHERE emisyon_id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", kayitId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (veriTuru == "Makine")
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                                "DELETE FROM makine_verileri WHERE veri_id=@id", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", kayitId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // ---------------------------------------
                        //  RED BİLDİRİMİ OLUŞTUR
                        // ---------------------------------------
                        string detay = row["detay_bilgi"].ToString();
                        string mesaj =
                            $"{veriTuru} veriniz reddedilmiştir.\n" +
                            $"Detay: {detay}\n" +
                            $"Red Nedeni: {redNedeni}";

                        string tur =
                            veriTuru == "Atık" ? "atik" :
                            veriTuru == "Tüketim" ? "tuketim" :
                            veriTuru == "Emisyon" ? "emisyon" :
                            "makine";

                        string link =
                            veriTuru == "Atık" ? "kullanici/atik" :
                            veriTuru == "Tüketim" ? "kullanici/tuketim" :
                            veriTuru == "Emisyon" ? "kullanici/emisyon" :
                            "kullanici/makine";

                        // Bildirimi kaydet
                        string bildirimQuery = @"
                        INSERT INTO bildirimler (kullanici_id, baslik, mesaj, okundu, bildirim_turu, link)
                        VALUES (@kid, 'Kayıt Reddedildi', @mesaj, 0, @tur, @link)";

                        using (MySqlCommand cmd = new MySqlCommand(bildirimQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@kid", kullaniciId);
                            cmd.Parameters.AddWithValue("@mesaj", mesaj);
                            cmd.Parameters.AddWithValue("@tur", tur);
                            cmd.Parameters.AddWithValue("@link", link);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Kayıt reddedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Reddetme hatası: " + ex.Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ============================================================
        //  TABLODA SATIR SEÇİLDİĞİNDE DETAY GÖSTER
        // ============================================================
        private void dgvPending_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
                return;

            ShowDetails(dgvPending.SelectedRows[0]);
        }

        // ============================================================
        //  DETAY GÖSTERME ALANI
        // ============================================================
        private void ShowDetails(DataGridViewRow row)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("══════════════════════════════════");
            sb.AppendLine("           KAYIT DETAYI           ");
            sb.AppendLine("══════════════════════════════════");
            sb.AppendLine();

            sb.AppendLine($"Veri Türü : {row.Cells["veri_turu"].Value}");
            sb.AppendLine($"Kayıt ID  : {row.Cells["kayit_id"].Value}");
            sb.AppendLine($"Kullanıcı : {row.Cells["kullanici_id"].Value}");
            sb.AppendLine($"Detay     : {row.Cells["detay_bilgi"].Value}");
            sb.AppendLine($"Miktar    : {row.Cells["miktar"].Value} {row.Cells["birim"].Value}");
            sb.AppendLine($"Tarih     : {row.Cells["kayit_tarihi"].Value}");

            if (row.Cells["aciklama"].Value != DBNull.Value &&
                !string.IsNullOrWhiteSpace(row.Cells["aciklama"].Value.ToString()))
            {
                sb.AppendLine($"Açıklama  : {row.Cells["aciklama"].Value}");
            }

            sb.AppendLine();
            sb.AppendLine("══════════════════════════════════");

            txtDetay.Text = sb.ToString();
        }
        // ============================================================
        //  VERİ TÜRÜ DEĞİŞTİĞİNDE YENİDEN YÜKLE
        // ============================================================
        private void cmbVeriTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPendingData();
        }

        // ============================================================
        //  YENİLE BUTONU
        // ============================================================
        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadPendingData();
        }

        // ============================================================
        //  GERİ DÖN BUTONU
        // ============================================================
        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }
    }

    // ============================================================
    //  RED NEDENİNİ GİRMEK İÇİN POPUP FORM
    // ============================================================
    public class FormRedNedeni : Form
    {
        public string RedNedeni { get; private set; }

        private Label lbl;
        private TextBox txt;
        private Button btnOk;
        private Button btnCancel;

        public FormRedNedeni()
        {
            this.Text = "Red Nedeni";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(420, 260);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lbl = new Label();
            lbl.Text = "Red Nedeni:";
            lbl.Location = new Point(20, 20);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            txt = new TextBox();
            txt.Multiline = true;
            txt.Location = new Point(20, 50);
            txt.Size = new Size(360, 120);
            txt.Font = new Font("Segoe UI", 10);

            btnOk = new Button();
            btnOk.Text = "Tamam";
            btnOk.BackColor = Color.FromArgb(244, 67, 54);
            btnOk.ForeColor = Color.White;
            btnOk.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnOk.Location = new Point(200, 180);
            btnOk.Size = new Size(80, 30);
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button();
            btnCancel.Text = "İptal";
            btnCancel.BackColor = Color.Gray;
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.Location = new Point(300, 180);
            btnCancel.Size = new Size(80, 30);
            btnCancel.Click += BtnCancel_Click;

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            RedNedeni = txt.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
