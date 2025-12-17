using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ECOMATRIX
{
    public partial class KullaniciDestek : Form
    {
        string connStr = "server=localhost;database=sdgg;user=root;password=;";

        public KullaniciDestek()
        {
            InitializeComponent();
        }

        private void KullaniciDestek_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);

            SSSleriYukle();
            Tasarim_SoruGrid();
            Tasarim_CevapGrid();
        }

        // ----------------------------------------------------------------------
        //  SSS VERİLERİ YÜKLE
        // ----------------------------------------------------------------------
        private void SSSleriYukle()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                string query = @"SELECT 
                                    sss_id AS ID,
                                    question AS Soru,
                                    category AS Kategori
                                 FROM sss_ecomatrics
                                 WHERE is_active = 1
                                 ORDER BY sss_id ASC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dGVSss.DataSource = dt;
            }
        }

        // ----------------------------------------------------------------------
        //  SOL SORU TABLOSUNU TASARLA
        // ----------------------------------------------------------------------
        private void Tasarim_SoruGrid()
        {
            var g = dGVSss;

            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 130, 80);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            g.ColumnHeadersHeight = 40;

            g.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 230, 200);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;

            g.Columns["ID"].Visible = false;

            g.Columns["Kategori"].Width = 150;
            g.Columns["Soru"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            g.CellClick += dGVSss_CellClick;
        }

        // ----------------------------------------------------------------------
        //  ÇÖZÜM TABLOSU TASARIMI
        // ----------------------------------------------------------------------
        private void Tasarim_CevapGrid()
        {
            var g = dGWCozum;

            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersVisible = false;

            g.DefaultCellStyle.Font = new Font("Segoe UI", 12);
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.DefaultCellStyle.Padding = new Padding(12);

            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            g.DefaultCellStyle.SelectionForeColor = Color.White;

            g.ReadOnly = true;
        }

        // ----------------------------------------------------------------------
        //  SORUYA TIKLAYINCA CEVABI GETİR
        // ----------------------------------------------------------------------
        private void dGVSss_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dGVSss.Rows[e.RowIndex].Cells["ID"].Value);
            CozumYukle(id);
        }

        private void CozumYukle(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string q = "SELECT answer AS 'Cevap' FROM sss_ecomatrics WHERE sss_id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dGWCozum.DataSource = dt;

                if (dGWCozum.Columns.Count > 0)
                    dGWCozum.Columns[0].Width = dGWCozum.Width - 5;
            }
        }

        // ----------------------------------------------------------------------
        //  BUTONLAR
        // ----------------------------------------------------------------------
        private void pBBildirimler_Click(object sender, EventArgs e)
        {
            KullaniciBildirimler kb = new KullaniciBildirimler();
            kb.Show();
            this.Hide();
        }

        private void btnHakkimizda_Click(object sender, EventArgs e)
        {
            Hakkimizda h = new Hakkimizda();
            h.Show();
            this.Hide();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            KullaniciDashboard kd = new KullaniciDashboard();
            kd.Show();
            this.Hide();
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Destek talebiniz alınmıştır.", "Bilgi");
        }
    }
}
