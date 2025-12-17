using ECOMATRIX.Design;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DrawFont = System.Drawing.Font;
using PdfFont = iTextSharp.text.Font;
using PdfImage = iTextSharp.text.Image;

namespace ECOMATRIX
{
    public partial class AdminRaporlama : Form
    {
        private string secilenModul = "";
        private Button aktifButon = null;


        public AdminRaporlama()
        {
            InitializeComponent();

            // --- ÖZEL RAPORLAMA BUTON RENKLERİ ---
            Color atikRenk = Color.FromArgb(229, 115, 115);
            Color emisyonRenk = Color.FromArgb(33, 110, 243);
            Color tuketimRenk = Color.FromArgb(230, 126, 34);
            Color aktifRenk = Color.FromArgb(40, 167, 69); // YEŞİL
            Color hoverRenk = Color.FromArgb(255, 230, 120);

            // hangi buton aktif tutulacak
            Button aktifButon = null;

            // --- ATIK YÖNETİMİ ---
            btnAtik.BackColor = atikRenk;
            btnAtik.MouseEnter += (s, e) => { if (aktifButon != btnAtik) btnAtik.BackColor = hoverRenk; };
            btnAtik.MouseLeave += (s, e) => { if (aktifButon != btnAtik) btnAtik.BackColor = atikRenk; };
            btnAtik.Click += (s, e) =>
            {
                aktifButon = btnAtik;
                btnAtik.BackColor = aktifRenk;

                btnEmisyon.BackColor = emisyonRenk;
                btnTuketim.BackColor = tuketimRenk;
            };

            // --- EMİSYON TAKİBİ ---
            btnEmisyon.BackColor = emisyonRenk;
            btnEmisyon.MouseEnter += (s, e) => { if (aktifButon != btnEmisyon) btnEmisyon.BackColor = hoverRenk; };
            btnEmisyon.MouseLeave += (s, e) => { if (aktifButon != btnEmisyon) btnEmisyon.BackColor = emisyonRenk; };
            btnEmisyon.Click += (s, e) =>
            {
                aktifButon = btnEmisyon;
                btnEmisyon.BackColor = aktifRenk;

                btnAtik.BackColor = atikRenk;
                btnTuketim.BackColor = tuketimRenk;
            };

            // --- TÜKETİM GÖRSELLEŞTİRME ---
            btnTuketim.BackColor = tuketimRenk;
            btnTuketim.MouseEnter += (s, e) => { if (aktifButon != btnTuketim) btnTuketim.BackColor = hoverRenk; };
            btnTuketim.MouseLeave += (s, e) => { if (aktifButon != btnTuketim) btnTuketim.BackColor = tuketimRenk; };
            btnTuketim.Click += (s, e) =>
            {
                aktifButon = btnTuketim;
                btnTuketim.BackColor = aktifRenk;

                btnAtik.BackColor = atikRenk;
                btnEmisyon.BackColor = emisyonRenk;
            };


            // Form yüklenince rapor türlerini doldur
            this.Load += AdminRaporlama_Load;
        }

        private void AdminRaporlama_Load(object sender, EventArgs e)
        {
            RaporTurleriniYukle();

            // Varsayılan olarak Atık modülü seçili gelsin
            BtnAtik_Click(null, EventArgs.Empty);
            FormStylingService.ApplyTheme(this);
        }

        private void RaporTurleriniYukle()
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT rapor_turu_id, tur_adi FROM rapor_turleri WHERE aktif = 1 ORDER BY tur_adi";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    cBRaporTipi.Items.Clear();

                    while (reader.Read())
                    {
                        cBRaporTipi.Items.Add(reader["tur_adi"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor türleri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAtik_Click(object sender, EventArgs e)
        {
            secilenModul = "Atık Yönetimi";
            btnAtik.BackColor = Color.FromArgb(200, 100, 100);
            btnEmisyon.BackColor = Color.FromArgb(33, 110, 243);
            btnTuketim.BackColor = Color.FromArgb(230, 126, 34);
        }

        private void BtnEmisyon_Click(object sender, EventArgs e)
        {
            secilenModul = "Emisyon Takibi";
            btnAtik.BackColor = Color.FromArgb(229, 115, 115);
            btnEmisyon.BackColor = Color.FromArgb(50, 130, 250);
            btnTuketim.BackColor = Color.FromArgb(230, 126, 34);
        }

        private void BtnTuketim_Click(object sender, EventArgs e)
        {
            secilenModul = "Tüketim Görselleştirme";
            btnAtik.BackColor = Color.FromArgb(229, 115, 115);
            btnEmisyon.BackColor = Color.FromArgb(33, 110, 243);
            btnTuketim.BackColor = Color.FromArgb(250, 140, 40);
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            Bildirimler b = new Bildirimler();
            b.Show();
            this.Hide();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                OlusturPDF();
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OlusturPDF()
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
            saveDialog.FileName = txtRaporAdi.Text + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                Document document = new Document(PageSize.A4, 50, 50, 25, 25);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(saveDialog.FileName, FileMode.Create));

                document.Open();

                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, "Cp1254", BaseFont.NOT_EMBEDDED);
                PdfFont baslikFont = new PdfFont(baseFont, 18, PdfFont.BOLD);
                PdfFont altBaslikFont = new PdfFont(baseFont, 14, PdfFont.BOLD);
                PdfFont normalFont = new PdfFont(baseFont, 12, PdfFont.NORMAL);
                PdfFont kucukFont = new PdfFont(baseFont, 10, PdfFont.NORMAL);

                Paragraph baslik = new Paragraph("ECOMATRIX GENEL RAPOR (Tüm Kullanıcılar)", baslikFont);
                baslik.Alignment = Element.ALIGN_CENTER;
                baslik.SpacingAfter = 20;
                document.Add(baslik);

                if (!string.IsNullOrEmpty(txtRaporAdi.Text))
                {
                    Paragraph raporAdi = new Paragraph("Rapor Adı: " + txtRaporAdi.Text, altBaslikFont);
                    raporAdi.SpacingAfter = 10;
                    document.Add(raporAdi);
                }

                if (cBRaporTipi.SelectedItem != null)
                {
                    Paragraph raporTipi = new Paragraph("Rapor Tipi: " + cBRaporTipi.SelectedItem.ToString(), normalFont);
                    raporTipi.SpacingAfter = 10;
                    document.Add(raporTipi);
                }

                Paragraph donem = new Paragraph("Dönem: " + dTPBaslangic.Value.ToString("dd.MM.yyyy") + " - " + dTPBitis.Value.ToString("dd.MM.yyyy"), normalFont);
                donem.SpacingAfter = 10;
                document.Add(donem);

                if (!string.IsNullOrEmpty(this.secilenModul))
                {
                    Paragraph modul = new Paragraph("İlişki Modülü: " + this.secilenModul + " (Tüm Kullanıcılar)", normalFont);
                    modul.SpacingAfter = 20;
                    document.Add(modul);
                }

                document.Add(new Paragraph(" ", normalFont));
                Paragraph grafikBaslik = new Paragraph("Veri Görselleştirme (Toplam Değerler)", altBaslikFont);
                grafikBaslik.SpacingAfter = 10;
                document.Add(grafikBaslik);

                PdfImage grafikResmi = GrafikOlustur(this.secilenModul);
                if (grafikResmi != null)
                {
                    grafikResmi.ScaleToFit(500, 300);
                    grafikResmi.Alignment = Element.ALIGN_CENTER;
                    grafikResmi.SpacingAfter = 20;
                    document.Add(grafikResmi);
                }

                document.Add(new Paragraph(" ", normalFont));
                Paragraph tabloBaslik = new Paragraph("Detaylı Veri Tablosu (Tüm Kullanıcılar)", altBaslikFont);
                tabloBaslik.SpacingAfter = 10;
                document.Add(tabloBaslik);

                PdfPTable table = VeriTablosuOlustur(this.secilenModul);
                if (table != null)
                {
                    document.Add(table);
                }

                document.Add(new Paragraph(" ", normalFont));
                Paragraph tarih = new Paragraph("Oluşturulma Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), kucukFont);
                document.Add(tarih);

                document.Close();
            }
        }

        private PdfPTable VeriTablosuOlustur(string modul)
        {
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";

                    if (modul == "Atık Yönetimi")
                    {
                        query = @"SELECT a.toplama_tarihi, at.atik_turu_adi, ad.toplam_atik, a.birim, a.aciklama, a.durum
                                  FROM atik_yonetimi a 
                                  INNER JOIN atik_detay ad ON ad.atik_id = a.atik_id
                                  INNER JOIN atik_turleri at ON a.atik_turu_id=at.atik_turu_id
                                  WHERE a.durum = 'onaylandi'
                                  AND a.toplama_tarihi BETWEEN @baslangic AND @bitis";
                    }
                    else if (modul == "Emisyon Takibi")
                    {
                        query = @"SELECT e.olcum_tarihi, et.emisyon_adi, s.scope_adi, e.toplam_emisyon, et.birim, e.aciklama, e.durum
                                  FROM emisyonlar e
                                  INNER JOIN emisyon_turleri et ON e.emisyon_turu_id = et.emisyon_turu_id
                                  INNER JOIN scope_turleri s ON e.scope_id=s.scope_id
                                  WHERE durum = 'onaylandi'
                                  AND olcum_tarihi BETWEEN @baslangic AND @bitis";
                    }
                    else if (modul == "Tüketim Görselleştirme")
                    {
                        query = @"SELECT kayit_tarihi, elektrik, su, dogalgaz, aciklama, durum
                                  FROM tuketim
                                  WHERE durum = 'onaylandi'
                                  AND kayit_tarihi BETWEEN @baslangic AND @bitis";
                    }

                    if (!string.IsNullOrEmpty(query))
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@baslangic", dTPBaslangic.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", dTPBitis.Value.ToString("yyyy-MM-dd"));

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            PdfPTable table = new PdfPTable(dt.Columns.Count);
            table.WidthPercentage = 100;

            float[] widths = new float[dt.Columns.Count];
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                widths[i] = 1f;
            }
            table.SetWidths(widths);

            BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, "Cp1254", BaseFont.NOT_EMBEDDED);
            PdfFont baslikFont = new PdfFont(baseFont, 10, PdfFont.BOLD);
            PdfFont normalFont = new PdfFont(baseFont, 9, PdfFont.NORMAL);

            foreach (DataColumn column in dt.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.ColumnName, baslikFont));
                cell.BackgroundColor = new BaseColor(200, 200, 200);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Padding = 5;
                table.AddCell(cell);
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    string value = row[column].ToString();
                    PdfPCell cell = new PdfPCell(new Phrase(value, normalFont));
                    cell.Padding = 5;
                    table.AddCell(cell);
                }
            }

            return table;
        }

        private PdfImage GrafikOlustur(string modul)
        {
            // Admin raporu da tablo ile aynı veritabanını (sdgg) kullansın
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";

                    if (modul == "Atık Yönetimi")
                    {
                        query = @"SELECT at.atik_turu_adi, SUM(ad.toplam_atik) AS toplam
                                  FROM atik_yonetimi a 
                                  INNER JOIN atik_detay ad ON ad.atik_id = a.atik_id
                                  INNER JOIN atik_turleri at ON a.atik_turu_id =at.atik_turu_id
                                  WHERE a.durum = 'onaylandi'
                                  AND a.toplama_tarihi BETWEEN @baslangic AND @bitis
                                  GROUP BY at.atik_turu_adi";
                    }
                    else if (modul == "Emisyon Takibi")
                    {
                        query = @"SELECT et.emisyon_adi, SUM(e.toplam_emisyon) AS toplam
                                  FROM emisyonlar e
                                  INNER JOIN emisyon_turleri et ON e.emisyon_turu_id =et.emisyon_turu_id
                                  WHERE durum = 'onaylandi'
                                  AND olcum_tarihi BETWEEN @baslangic AND @bitis
                                  GROUP BY et.emisyon_adi";
                    }
                    else if (modul == "Tüketim Görselleştirme")
                    {
                        query = @"SELECT 
                                  SUM(elektrik) AS elektrik,
                                  SUM(su) AS su,
                                  SUM(dogalgaz) AS dogalgaz
                                  FROM tuketim
                                  WHERE durum = 'onaylandi'
                                  AND kayit_tarihi BETWEEN @baslangic AND @bitis";
                    }

                    if (!string.IsNullOrEmpty(query))
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@baslangic", dTPBaslangic.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@bitis", dTPBitis.Value.ToString("yyyy-MM-dd"));

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch
            {
                return null;
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            int width = 600;
            int height = 350;
            Bitmap bitmap = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bitmap);

            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawFont baslikFont = new DrawFont("Arial", 14, FontStyle.Bold);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            g.DrawString(modul + " Grafiği (Tüm Kullanıcılar)", baslikFont, Brushes.Black, width / 2, 10, sf);

            int chartX = 50;
            int chartY = 50;
            int chartWidth = width - 100;
            int chartHeight = height - 100;

            if (modul == "Tüketim Görselleştirme")
            {
                CizPastaGrafik(g, dt, chartX, chartY, chartWidth, chartHeight);
            }
            else
            {
                CizCubukGrafik(g, dt, modul, chartX, chartY, chartWidth, chartHeight);
            }

            g.Dispose();

            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0;

            PdfImage img = PdfImage.GetInstance(ms.ToArray());
            bitmap.Dispose();

            return img;
        }

        private void CizCubukGrafik(Graphics g, DataTable dt, string modul, int x, int y, int width, int height)
        {
            if (dt.Rows.Count == 0) return;

            Color[] renkler = {
                Color.FromArgb(33, 110, 243),
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(230, 126, 34),
                Color.FromArgb(229, 115, 115),
                Color.FromArgb(156, 39, 176),
                Color.FromArgb(0, 188, 212)
            };

            decimal maxValue = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal val = Convert.ToDecimal(row["toplam"]);
                if (val > maxValue) maxValue = val;
            }

            if (maxValue == 0) return;

            int barCount = dt.Rows.Count;
            int barWidth = Math.Max(30, (width - (barCount - 1) * 20) / barCount);
            int spacing = 20;
            int startX = x;

            // X ekseni etiketleri için küçük, yatay ve kısaltılmış font
            DrawFont labelFont = new DrawFont("Arial", 8);
            DrawFont valueFont = new DrawFont("Arial", 8);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                string label = row[0].ToString();
                decimal value = Convert.ToDecimal(row["toplam"]);

                int barHeight = (int)((double)value / (double)maxValue * height);
                int barX = startX + i * (barWidth + spacing);
                int barY = y + height - barHeight;

                Color renk = renkler[i % renkler.Length];
                g.FillRectangle(new SolidBrush(renk), barX, barY, barWidth, barHeight);
                g.DrawRectangle(Pens.Black, barX, barY, barWidth, barHeight);

                string valueStr = value.ToString("N2");
                SizeF valueSize = g.MeasureString(valueStr, valueFont);
                g.DrawString(valueStr, valueFont, Brushes.Black,
                    barX + (barWidth - valueSize.Width) / 2, barY - valueSize.Height - 5);

                // X ekseni etiketi – uzun metinleri kısalt, yatay yaz
                string shortLabel = label;
                if (shortLabel.Length > 14)
                {
                    shortLabel = shortLabel.Substring(0, 14) + "...";
                }

                SizeF labelSize = g.MeasureString(shortLabel, labelFont);

                // Çakışmayı azaltmak için tek/çift sütunlara hafif seviye farkı ver
                float baseY = y + height + (i % 2 == 0 ? 8 : 18);

                g.DrawString(shortLabel, labelFont, Brushes.Black,
                    barX + (barWidth - labelSize.Width) / 2f, baseY);
            }

            g.DrawLine(Pens.Black, x, y, x, y + height);
            g.DrawLine(Pens.Black, x, y + height, x + width, y + height);
        }

        private void CizPastaGrafik(Graphics g, DataTable dt, int x, int y, int width, int height)
        {
            if (dt.Rows.Count == 0) return;

            decimal toplam = 0;
            List<decimal> degerler = new List<decimal>();
            List<string> etiketler = new List<string>();
            List<Color> renkler = new List<Color>();

            if (dt.Columns.Contains("elektrik"))
            {
                degerler.Add(Convert.ToDecimal(dt.Rows[0]["elektrik"]));
                etiketler.Add("Elektrik (kWh)");
                renkler.Add(Color.FromArgb(230, 126, 34));
                toplam += degerler[degerler.Count - 1];
            }
            if (dt.Columns.Contains("su"))
            {
                degerler.Add(Convert.ToDecimal(dt.Rows[0]["su"]));
                etiketler.Add("Su (m³)");
                renkler.Add(Color.FromArgb(33, 150, 243));
                toplam += degerler[degerler.Count - 1];
            }
            if (dt.Columns.Contains("dogalgaz"))
            {
                degerler.Add(Convert.ToDecimal(dt.Rows[0]["dogalgaz"]));
                etiketler.Add("Doğalgaz (m³)");
                renkler.Add(Color.FromArgb(46, 125, 50));
                toplam += degerler[degerler.Count - 1];
            }

            if (toplam == 0) return;

            int centerX = x + width / 2;
            int centerY = y + height / 2;
            // Etiketleri dışarıda göstereceğimiz için yarıçapı biraz küçültelim
            int radius = Math.Min(width, height) / 2 - 40;

            float startAngle = 0;

            for (int i = 0; i < degerler.Count; i++)
            {
                float sweepAngle = (float)(degerler[i] / toplam * 360);

                // Dilim
                g.FillPie(new SolidBrush(renkler[i]),
                    centerX - radius, centerY - radius, radius * 2, radius * 2,
                    startAngle, sweepAngle);
                g.DrawPie(Pens.Black,
                    centerX - radius, centerY - radius, radius * 2, radius * 2,
                    startAngle, sweepAngle);

                // Etiketi dilimin dışına, beyaz alana ok ile taşı
                float labelAngle = startAngle + sweepAngle / 2;
                double rad = labelAngle * Math.PI / 180.0;

                // Ok başlangıcı (dilim içinde)
                float lineStartX = centerX + (float)(radius * 0.8 * Math.Cos(rad));
                float lineStartY = centerY + (float)(radius * 0.8 * Math.Sin(rad));

                // Ok dış ucu (dilim dışında)
                float outerRadius = radius + 25;
                float lineEndX = centerX + (float)(outerRadius * Math.Cos(rad));
                float lineEndY = centerY + (float)(outerRadius * Math.Sin(rad));

                // Ok sonrası yatay uzantı ve etiket konumu
                float labelOffset = 40;
                bool rightSide = Math.Cos(rad) >= 0;
                float labelX = lineEndX + (rightSide ? labelOffset : -labelOffset);
                float labelY = lineEndY;

                // Ok çizgileri
                g.DrawLine(Pens.Black, lineStartX, lineStartY, lineEndX, lineEndY);
                g.DrawLine(Pens.Black, lineEndX, lineEndY, labelX, labelY);

                DrawFont labelFont = new DrawFont("Arial", 9, FontStyle.Bold);
                string label = etiketler[i] + "  " + (degerler[i] / toplam * 100).ToString("F1") + "%";
                SizeF labelSize = g.MeasureString(label, labelFont);

                g.DrawString(label, labelFont, Brushes.Black,
                    rightSide ? labelX : labelX - labelSize.Width,
                    labelY - labelSize.Height / 2);

                startAngle += sweepAngle;
            }

            // Lejandı sağdan alıp sol taraftaki boş alana taşı
            int legendX = x;
            int legendY = y + 20;
            DrawFont legendFont = new DrawFont("Arial", 8);

            for (int i = 0; i < etiketler.Count; i++)
            {
                g.FillRectangle(new SolidBrush(renkler[i]),
                    legendX, legendY + i * 25, 15, 15);
                g.DrawRectangle(Pens.Black, legendX, legendY + i * 25, 15, 15);
                g.DrawString(etiketler[i] + ": " + degerler[i].ToString("N2"),
                    legendFont, Brushes.Black, legendX + 20, legendY + i * 25);
            }
        }



        private void btnAtik_Click_1(object sender, EventArgs e)
        {
            secilenModul = "Atık Yönetimi";
            aktifButon = btnAtik;

            btnAtik.BackColor = Color.FromArgb(40, 167, 69); // YEŞİL
            btnEmisyon.BackColor = Color.FromArgb(229, 115, 115);
            btnTuketim.BackColor = Color.FromArgb(230, 126, 34);
        }

        private void btnEmisyon_Click_1(object sender, EventArgs e)
        {
            secilenModul = "Emisyon Takibi";
            aktifButon = btnEmisyon;

            btnEmisyon.BackColor = Color.FromArgb(40, 167, 69); // YEŞİL
            btnAtik.BackColor = Color.FromArgb(229, 115, 115);
            btnTuketim.BackColor = Color.FromArgb(230, 126, 34);
        }

        private void btnTuketim_Click_1(object sender, EventArgs e)
        {
            secilenModul = "Tüketim Görselleştirme";
            aktifButon = btnTuketim;

            btnTuketim.BackColor = Color.FromArgb(40, 167, 69); // YEŞİL
            btnAtik.BackColor = Color.FromArgb(229, 115, 115);
            btnEmisyon.BackColor = Color.FromArgb(33, 110, 243);
        }

        private void AdminRaporlama_Load_1(object sender, EventArgs e)
        {

        }
    }
}