using System.Windows.Forms;

namespace ECOMATRIX
{
    partial class YeniTedarikciYonetim
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YeniTedarikciYonetim));
            this.label1 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.checkedListBoxTedarikci = new System.Windows.Forms.CheckedListBox();
            this.checkedListBoxYakit = new System.Windows.Forms.CheckedListBox();
            this.txtTuketim = new System.Windows.Forms.TextBox();
            this.txtMesafe = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.RichTextBox();
            this.açıklama = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnVazgec = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.dGVTedarikciler = new System.Windows.Forms.DataGridView();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVTedarikciler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "TEDARİKÇİ YÖNETİMİ";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lbl1.Location = new System.Drawing.Point(50, 90);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(98, 20);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Tedarikçi Adı:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label3.Location = new System.Drawing.Point(50, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Yakıt Türü:";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lbl2.Location = new System.Drawing.Point(50, 220);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(225, 20);
            this.lbl2.TabIndex = 3;
            this.lbl2.Text = "Kilometre Başına Ortalama Yakıt:";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lbl3.Location = new System.Drawing.Point(50, 270);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(123, 20);
            this.lbl3.TabIndex = 4;
            this.lbl3.Text = "Gideceği Mesafe:";
            // 
            // checkedListBoxTedarikci
            // 
            this.checkedListBoxTedarikci.Location = new System.Drawing.Point(200, 90);
            this.checkedListBoxTedarikci.Name = "checkedListBoxTedarikci";
            this.checkedListBoxTedarikci.Size = new System.Drawing.Size(250, 34);
            this.checkedListBoxTedarikci.TabIndex = 6;
            // 
            // checkedListBoxYakit
            // 
            this.checkedListBoxYakit.Location = new System.Drawing.Point(200, 150);
            this.checkedListBoxYakit.Name = "checkedListBoxYakit";
            this.checkedListBoxYakit.Size = new System.Drawing.Size(250, 34);
            this.checkedListBoxYakit.TabIndex = 7;
            // 
            // txtTuketim
            // 
            this.txtTuketim.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTuketim.Location = new System.Drawing.Point(300, 215);
            this.txtTuketim.Name = "txtTuketim";
            this.txtTuketim.Size = new System.Drawing.Size(150, 29);
            this.txtTuketim.TabIndex = 8;
            this.txtTuketim.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTuketim_KeyPress);
            // 
            // txtMesafe
            // 
            this.txtMesafe.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMesafe.Location = new System.Drawing.Point(300, 265);
            this.txtMesafe.Name = "txtMesafe";
            this.txtMesafe.Size = new System.Drawing.Size(150, 29);
            this.txtMesafe.TabIndex = 9;
            this.txtMesafe.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMesafe_KeyPress);
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(200, 315);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(300, 70);
            this.txtAciklama.TabIndex = 10;
            this.txtAciklama.Text = "";
            // 
            // açıklama
            // 
            this.açıklama.AutoSize = true;
            this.açıklama.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.açıklama.Location = new System.Drawing.Point(50, 320);
            this.açıklama.Name = "açıklama";
            this.açıklama.Size = new System.Drawing.Size(73, 20);
            this.açıklama.TabIndex = 5;
            this.açıklama.Text = "Açıklama:";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(80, 400);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(180, 45);
            this.btnKaydet.TabIndex = 11;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click_1);
            // 
            // btnVazgec
            // 
            this.btnVazgec.Location = new System.Drawing.Point(280, 400);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new System.Drawing.Size(180, 45);
            this.btnVazgec.TabIndex = 12;
            this.btnVazgec.Text = "VAZGEÇ";
            this.btnVazgec.Click += new System.EventHandler(this.btnVazgec_Click_1);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.Location = new System.Drawing.Point(480, 400);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(180, 45);
            this.btnGeriDon.TabIndex = 13;
            this.btnGeriDon.Text = "GERİ DÖN";
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click_1);
            // 
            // dGVTedarikciler
            // 
            this.dGVTedarikciler.Location = new System.Drawing.Point(20, 470);
            this.dGVTedarikciler.Name = "dGVTedarikciler";
            this.dGVTedarikciler.Size = new System.Drawing.Size(1040, 230);
            this.dGVTedarikciler.TabIndex = 14;
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(1000, 20);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 15;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click_1);
            // 
            // YeniTedarikciYonetim
            // 
            this.ClientSize = new System.Drawing.Size(1080, 720);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.açıklama);
            this.Controls.Add(this.checkedListBoxTedarikci);
            this.Controls.Add(this.checkedListBoxYakit);
            this.Controls.Add(this.txtTuketim);
            this.Controls.Add(this.txtMesafe);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnVazgec);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.dGVTedarikciler);
            this.Controls.Add(this.pBBildirimler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "YeniTedarikciYonetim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tedarikçi Yönetimi";
            this.Load += new System.EventHandler(this.YeniTedarikciYonetim_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dGVTedarikciler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtTuketim;
        private System.Windows.Forms.TextBox txtMesafe;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.DataGridView dGVTedarikciler;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.Button btnVazgec;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.CheckedListBox checkedListBoxYakit;
        private System.Windows.Forms.CheckedListBox checkedListBoxTedarikci;
        private System.Windows.Forms.RichTextBox txtAciklama;
        private System.Windows.Forms.Label açıklama;
    }
}