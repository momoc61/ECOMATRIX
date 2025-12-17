using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ECOMATRIX
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connStr = "Server=localhost;Database=sdg;Uid=root;Pwd=;";
            using (var conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT * FROM emisyonlar WHERE id = 1";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Her sütunu direkt alıyoruz
                            string mesaj =
                                "ID: " + dr["id"].ToString() + "\n" +
                                "Kullanici ID: " + dr["Kullanici_id"].ToString() + "\n" +
                                "Scope Türü: " + dr["scope_turu"].ToString() + "\n" +
                                "Emisyon Türü: " + dr["emisyon_turu"].ToString() + "\n" +
                                "Toplam Emisyon: " + dr["toplam_emisyon"].ToString() + "\n" +
                                "Ölçüm Tarihi: " + dr["olcum_tarihi"].ToString() + "\n" +
                                "Açıklama: " + dr["aciklama"].ToString() + "\n" +
                                "Durum: " + dr["durum"].ToString() + "\n" +
                                "Oluşturma Tarihi: " + dr["olusturma_tarihi"].ToString() + "\n" +
                                "Güncelleme Tarihi: " + dr["guncelleme_tarihi"].ToString();

                            MessageBox.Show(mesaj, "ID = 1 Kaydı");
                        }
                        else
                        {
                            MessageBox.Show("ID = 1 olan kayıt bulunamadı.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

    }
    }

