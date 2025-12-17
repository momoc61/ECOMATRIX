using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class AdminMakineVerileri : Form
    {
        private const string ConnectionString = "server=localhost;database=sdgg;user=root;password=;";

        public AdminMakineVerileri()
        {
            InitializeComponent();
        }

        private void AdminMakineVerileri_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);

            dtpBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpBitis.Value = DateTime.Today;

            LoadMakineAdlari();
            LoadVeriler();
        }

        private void LoadMakineAdlari()
        {
            cbMakineAdlari.Items.Clear();
            cbMakineAdlari.Items.Add("Tümü");
            cbMakineAdlari.Items.Add("Makine Belirtilmemiş");
            cbMakineAdlari.SelectedIndex = 0;

            string query = "SELECT DISTINCT m.makine_adi FROM makine_verileri mv INNER JOIN makineler m ON mv.makine_id=m.makine_id  WHERE makine_adi IS NOT NULL AND makine_adi <> '' ORDER BY makine_adi";

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cbMakineAdlari.Items.Add(reader.GetString(0));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Makine listesi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadVeriler()
        {
            string query = @"SELECT 
                                veri_id AS 'Kayıt ID',
                                mv.kullanici_id AS 'Kullanıcı',
                                CASE 
                                    WHEN m.makine_adi IS NULL OR m.makine_adi = '' THEN 'Makine Belirtilmemiş'
                                    ELSE m.makine_adi
                                END AS 'Makine Adı',
                                mv.elektrik_tuketimi AS 'Elektrik (kWh)',
                                mv.su_tuketimi AS 'Su (m³)',
                                mv.uretilen_adet AS 'Üretilen Adet',
                                mv.kayit_tarihi AS 'Kayıt Tarihi'
                            FROM makine_verileri mv
                            INNER JOIN makineler m ON mv.makine_id=m.makine_id
                            INNER JOIN makine_zimmetleri mz ON mv.makine_id=mz.makine_id
                            WHERE kayit_tarihi BETWEEN @baslangic AND @bitis";

            bool filterMakine = cbMakineAdlari.SelectedIndex > 0;
            if (filterMakine)
            {
                if (cbMakineAdlari.SelectedItem.ToString() == "Makine Belirtilmemiş")
                {
                    query += " AND (makine_adi IS NULL OR makine_adi = '')";
                }
                else
                {
                    query += " AND makine_adi = @makineAdi";
                }
            }

            query += " ORDER BY kayit_tarihi DESC";

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@baslangic", dtpBaslangic.Value.Date);
                        cmd.Parameters.AddWithValue("@bitis", dtpBitis.Value.Date.AddDays(1).AddSeconds(-1));

                        if (filterMakine && cbMakineAdlari.SelectedItem.ToString() != "Makine Belirtilmemiş")
                        {
                            cmd.Parameters.AddWithValue("@makineAdi", cbMakineAdlari.SelectedItem.ToString());
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            // 🔥 TOPLAM CO₂ SÜTUNU EKLE
                            dt.Columns.Add("Toplam CO₂ (kg)", typeof(double));

                            foreach (DataRow row in dt.Rows)
                            {
                                double elektrik = Convert.ToDouble(row["Elektrik (kWh)"]);
                                double su = Convert.ToDouble(row["Su (m³)"]);
                                double adet = Convert.ToDouble(row["Üretilen Adet"]);

                                // 🔥 Bilimsel CO2 Hesabı
                                double toplamCO2 =
                                    (elektrik * 0.42) +        // Türkiye Elektrik CO2 faktörü
                                    (su * 0.344) +             // Su işleme CO2 faktörü
                                    (adet * 0.50);             // Üretim CO2 faktörü

                                row["Toplam CO₂ (kg)"] = Math.Round(toplamCO2, 2);
                            }

                            dGVMakineVerileri.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadVeriler();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpBitis.Value = DateTime.Today;
            cbMakineAdlari.SelectedIndex = 0;
            LoadVeriler();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboard = new AdminDashboard();
            dashboard.Show();
            Hide();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler bildirimler = new Bildirimler();
            bildirimler.Show();
            Hide();
        }
    }
}
