using ECOMATRIX.Design;
using MySql.Data.MySqlClient;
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
    public partial class LogKayitlari : Form
    {
        public LogKayitlari()
        {
            InitializeComponent();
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

        private void LogKayitlari_Load(object sender, EventArgs e)
        {
            FormStylingService.ApplyTheme(this);
            string connectionString = "server=localhost;database=sdgg;user=root;password=;";
            string query = "SELECT * FROM kullanici_loglar ORDER BY log_id DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dGVLog.DataSource = dt;
            }
        }
    }
}
