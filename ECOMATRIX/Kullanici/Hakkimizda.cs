using ECOMATRIX.Design;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class Hakkimizda : Form
    {
        public Hakkimizda()
        {
            InitializeComponent();
            ApplyHakkimizdaTypography();
        }

        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

        private void pBYardim_Click(object sender, EventArgs e)
        {
            KullaniciDestek kullaniciDestek  = new KullaniciDestek();
            kullaniciDestek.Show();
            this.Hide();
        }

        private void Hakkimizda_Load(object sender, EventArgs e)
        {
            ApplyHakkimizdaTypography();
            FormStylingService.ApplyTheme(this);
            
            // Label'ların AutoSize'ını false yap ve boyutlarını sabitle
            EnsureLabelsWithinBounds();
            
            // Form konumunu ekranın ortasına ayarla
            this.StartPosition = FormStartPosition.CenterScreen;
            this.CenterToScreen();
            // Butonları responsive yap (form yüklendikten sonra)
            FormStylingService.MakeButtonsResponsive(this);
        }
        
        private void EnsureLabelsWithinBounds()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;
            
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    // AutoSize'ı false yap
                    lbl.AutoSize = false;
                    
                    // Label'ın form sınırları içinde kalmasını sağla
                    int maxX = lbl.Location.X + lbl.Width;
                    int maxY = lbl.Location.Y + lbl.Height;
                    
                    // Eğer label form genişliğini aşıyorsa, genişliğini küçült
                    if (maxX > formWidth - 10) // 10 pixel margin
                    {
                        lbl.Width = formWidth - lbl.Location.X - 10;
                    }
                    
                    // Eğer label form yüksekliğini aşıyorsa, yüksekliğini küçült
                    if (maxY > formHeight - 10) // 10 pixel margin
                    {
                        lbl.Height = formHeight - lbl.Location.Y - 10;
                    }
                }
            }
        }
        private void ApplyHakkimizdaTypography()
        {
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular);
                         
                    
                }
                else if (c.HasChildren)
                {
                    ApplyTypographyToChildren(c);
                }
            }
        }

        private void ApplyTypographyToChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                   
                   
                }

                if (c.HasChildren)
                    ApplyTypographyToChildren(c);
            }
        }
    }
}
