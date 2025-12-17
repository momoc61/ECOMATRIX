using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX.Design
{
    public static class BildirimStylingService
    {
        private static readonly Color BackgroundColor = Color.FromArgb(200, 230, 201);
        private static readonly Color CardColor = Color.White;
        private static readonly Color LabelColor = Color.FromArgb(30, 30, 30);

        public static void ApplyBildirimTheme(Form form)
        {
            form.BackColor = BackgroundColor;
            form.Font = new Font("Segoe UI", 10F);

            foreach (Control c in form.Controls)
            {
                ApplyControlTheme(c);
            }
        }

        private static void ApplyControlTheme(Control c)
        {
            if (c is Label lbl)
            {
                lbl.ForeColor = LabelColor;
                lbl.Font = new Font("Segoe UI Semibold", lbl.Font.Size, FontStyle.Bold);
            }
            else if (c is Panel pnl)
            {
                pnl.BackColor = BackgroundColor;
            }
            else if (c is Button btn)
            {
                btn.BackColor = Color.FromArgb(33, 150, 243);
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (c is FlowLayoutPanel flp)
            {
                flp.BackColor = BackgroundColor;
            }
            else if (c is TextBox tb)
            {
                tb.BackColor = CardColor;
                tb.ForeColor = LabelColor;
            }

            // Alt kontrolleri de uygula
            if (c.HasChildren)
            {
                foreach (Control child in c.Controls)
                    ApplyControlTheme(child);
            }
        }
    }
}
