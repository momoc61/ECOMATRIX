using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ECOMATRIX.Design
{
    public static class FormStylingService
    {
        // 🎨 YEŞİL TEMA RENK PALETİ — SON SÜRÜM
        private static readonly Color BackgroundColor = Color.FromArgb(200, 230, 201); // Açık pastel yeşil (soft)
        private static readonly Color Primary = Color.FromArgb(56, 142, 60);           // #388E3C koyu yeşil (önemli butonlar)
        private static readonly Color Secondary = Color.FromArgb(102, 187, 106);       // #66BB6A açık-orta yeşil (genel butonlar)
        private static readonly Color Danger = Color.FromArgb(198, 40, 40);            // #C62828 kırmızı
        private static readonly Color LabelColor = Color.FromArgb(30, 30, 30);         // Siyah yazı

        // 📌 Tema uygulama fonksiyonu
        public static void ApplyTheme(Form form)
        {
            form.BackColor = BackgroundColor;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            
            // Form konumunu ekranın ortasına ayarla
            form.StartPosition = FormStartPosition.CenterScreen;
            
            // Responsive tasarım için ekran boyutuna göre form boyutunu ayarla
            Screen primaryScreen = Screen.PrimaryScreen;
            int screenWidth = primaryScreen.WorkingArea.Width;
            int screenHeight = primaryScreen.WorkingArea.Height;
            
            // AutoScroll'u kaldır - her şey görünür olmalı
            form.AutoScroll = false;
            
            // Form'un en alt kontrolünün Y konumunu bul
            int maxY = 0;
            foreach (Control c in form.Controls)
            {
                int controlBottom = c.Location.Y + c.Height;
                if (controlBottom > maxY)
                    maxY = controlBottom;
            }
            
            // Form yüksekliğini en alt kontrole göre ayarla (padding ekle)
            int requiredHeight = maxY + 20; // 20 pixel padding
            
            // Form boyutunu ekran boyutuna göre ayarla
            int maxWidth = (int)(screenWidth * 0.98);
            int maxHeight = (int)(screenHeight * 0.98);
            
            // Form genişliğini ayarla
            if (form.Width > maxWidth)
                form.Width = maxWidth;
            
            // Form yüksekliğini ayarla - önce içeriğe göre, sonra ekrana göre
            if (requiredHeight > form.Height)
                form.Height = Math.Min(requiredHeight, maxHeight);
            else if (form.Height > maxHeight)
                form.Height = maxHeight;
            
            // Minimum boyut ayarla
            if (form.MinimumSize.Width == 0 && form.MinimumSize.Height == 0)
                form.MinimumSize = new Size(800, 600);
            
            // Form konumunu ayarla
            form.Location = new Point(
                (screenWidth - form.Width) / 2,
                (screenHeight - form.Height) / 2
            );
            
            // AutoScaleMode'u None yap (DPI/ölçekleme sorunlarını önlemek için)
            // Tüm formlar Designer'da None olarak ayarlanmış, burada da garanti ediyoruz
            form.AutoScaleMode = AutoScaleMode.None;

            foreach (Control c in form.Controls)
                ApplyControlTheme(c);
            
            // Butonları responsive yap
            MakeButtonsResponsive(form);
        }
        

        // 📌 Kontrol tipi stili
        private static void ApplyControlTheme(Control c)
        {
            // LABEL
            if (c is Label lbl)
            {
                if(lbl.Name== "lblGirilenAtik"||lbl.Name== "lbl_atik"||lbl.Name== "lbl_GirilenEmisyon"||lbl.Name== "lbl_emisyon"||lbl.Name== "lblGirilenlTuketim"||lbl.Name== "lbl_tuketim")
                    {
                    lbl.ForeColor=Color.White;
                    lbl.Font = new Font("Segoe UI Semibold", lbl.Font.Size, FontStyle.Bold);
                    }
                else
                {
                    lbl.ForeColor = LabelColor;
                    lbl.Font = new Font("Segoe UI Semibold", lbl.Font.Size, FontStyle.Bold);
                    // AutoSize'ı değiştirme - Designer'da ayarlanmış değeri koru
                    // lbl.AutoSize = true; // Kaldırıldı - manuel kontrol için
                }

            }

            // BUTON (Raporlama özel butonları hariç)
            else if (c is Button btn &&
                     btn.Name != "btnAtik" &&
                     btn.Name != "btnEmisyon" &&
                     btn.Name != "btnTuketim")
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);

                string t = btn.Text.ToLower();

                if (t.Contains("onay") || t.Contains("filtre") || t.Contains("giriş") || t.Contains("kaydet"))
                    btn.BackColor = Primary;

                else if (t.Contains("çıkış") || t.Contains("redd") || t.Contains("sil") || t.Contains("temiz") || t.Contains("vazgeç"))
                    btn.BackColor = Danger;

                else
                    btn.BackColor = Secondary;

                btn.ForeColor = Color.White;
            }

            // TEXTBOX
            else if (c is TextBox tb)
            {
                tb.BackColor = Color.White;
                tb.ForeColor = Color.Black;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            // RICHTEXTBOX
            else if (c is RichTextBox rtb)
            {
                rtb.BackColor = Color.White;
                rtb.ForeColor = Color.Black;
                rtb.BorderStyle = BorderStyle.FixedSingle;
            }

            // COMBOBOX
            else if (c is ComboBox cmb)
            {
                cmb.BackColor = Color.White;
                cmb.ForeColor = Color.Black;
            }

            // CHECKEDLISTBOX
            else if (c is CheckedListBox clb)
            {
                clb.BackColor = Color.White;
                clb.ForeColor = Color.Black;
                clb.BorderStyle = BorderStyle.FixedSingle;
            }

            // DATEPICKER
            else if (c is DateTimePicker dtp)
            {
                dtp.Font = new Font("Segoe UI", 10F);
                dtp.CalendarMonthBackground = Color.White;
            }

            // DATAGRIDVIEW
            else if (c is DataGridView dgv)
            {
                dgv.BackgroundColor = Color.White;
                dgv.DefaultCellStyle.BackColor = Color.White;
                dgv.DefaultCellStyle.ForeColor = Color.Black;

                dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);

                dgv.EnableHeadersVisualStyles = false;
            }

            // CHART
            else if (c is Chart chart)
            {
                chart.BackColor = Color.White;

                foreach (var area in chart.ChartAreas)
                    area.BackColor = Color.White;

                foreach (var legend in chart.Legends)
                    legend.BackColor = Color.White;

                foreach (var series in chart.Series)
                    series.Color = Primary;
            }

            // PANEL / GROUPBOX içindekiler
            if (c.HasChildren)
            {
                foreach (Control child in c.Controls)
                    ApplyControlTheme(child);
            }
        }
        
        // 📌 Buton Anchor ayarları
        private static void ApplyButtonAnchors(Control c, Form form)
        {
            if (c is Button btn)
            {
                // Alt kısımda olan butonları sabitle
                string btnName = btn.Name.ToLower();
                string btnText = btn.Text.ToLower();
                
                // Geri Dön, Kaydet, Vazgeç gibi butonlar alt kısımda
                if (btnName.Contains("geridon") || btnName.Contains("geridön") || 
                    btnName.Contains("kaydet") || btnName.Contains("vazgec") || 
                    btnName.Contains("vazgeç") || btnName.Contains("iptal") ||
                    btnText.Contains("geri") || btnText.Contains("kaydet") || 
                    btnText.Contains("vazgeç") || btnText.Contains("iptal"))
                {
                    // Buton formun alt kısmındaysa (Y > 500 veya form yüksekliğinin %70'inden fazla) Anchor ekle
                    int threshold = Math.Max(500, (int)(form.ClientSize.Height * 0.7));
                    if (btn.Location.Y > threshold)
                    {
                        btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                    }
                }
                
                // Sağ üst köşedeki butonlar (Bildirimler, Yardım vb.)
                if (btnName.Contains("bildirim") || btnName.Contains("yardim") || 
                    btnName.Contains("yardım") || btnName.Contains("hakkimizda"))
                {
                    int threshold = Math.Max(700, (int)(form.ClientSize.Width * 0.7));
                    if (btn.Location.X > threshold)
                    {
                        btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                }
            }
            
            // Alt kontrolleri de kontrol et
            if (c.HasChildren)
            {
                foreach (Control child in c.Controls)
                    ApplyButtonAnchors(child, form);
            }
        }
        
        // 📌 Responsive tasarım için butonları sabitle
        public static void MakeButtonsResponsive(Form form)
        {
            foreach (Control c in form.Controls)
                ApplyButtonAnchors(c, form);
        }
    }
}
