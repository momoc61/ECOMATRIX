namespace ECOMATRIX
{
    partial class AdminRaporlama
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminRaporlama));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTuketim = new System.Windows.Forms.Button();
            this.btnEmisyon = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAtik = new System.Windows.Forms.Button();
            this.cBRaporTipi = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dTPBitis = new System.Windows.Forms.DateTimePicker();
            this.dTPBaslangic = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtRaporAdi = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnTuketim);
            this.panel1.Controls.Add(this.btnEmisyon);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnAtik);
            this.panel1.Controls.Add(this.cBRaporTipi);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(53, 151);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1007, 173);
            this.panel1.TabIndex = 0;
            // 
            // btnTuketim
            // 
            this.btnTuketim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnTuketim.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTuketim.ForeColor = System.Drawing.Color.White;
            this.btnTuketim.Location = new System.Drawing.Point(589, 127);
            this.btnTuketim.Name = "btnTuketim";
            this.btnTuketim.Size = new System.Drawing.Size(401, 33);
            this.btnTuketim.TabIndex = 26;
            this.btnTuketim.Text = "Tüketim Görselleştirme";
            this.btnTuketim.UseVisualStyleBackColor = false;
            this.btnTuketim.Click += new System.EventHandler(this.btnTuketim_Click_1);
            // 
            // btnEmisyon
            // 
            this.btnEmisyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(110)))), ((int)(((byte)(243)))));
            this.btnEmisyon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmisyon.ForeColor = System.Drawing.Color.White;
            this.btnEmisyon.Location = new System.Drawing.Point(589, 88);
            this.btnEmisyon.Name = "btnEmisyon";
            this.btnEmisyon.Size = new System.Drawing.Size(401, 33);
            this.btnEmisyon.TabIndex = 25;
            this.btnEmisyon.Text = "Emisyon Takibi";
            this.btnEmisyon.UseVisualStyleBackColor = false;
            this.btnEmisyon.Click += new System.EventHandler(this.btnEmisyon_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label4.Location = new System.Drawing.Point(585, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 23);
            this.label4.TabIndex = 24;
            this.label4.Text = "İlişki Modülü";
            // 
            // btnAtik
            // 
            this.btnAtik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnAtik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAtik.ForeColor = System.Drawing.Color.White;
            this.btnAtik.Location = new System.Drawing.Point(589, 49);
            this.btnAtik.Name = "btnAtik";
            this.btnAtik.Size = new System.Drawing.Size(401, 33);
            this.btnAtik.TabIndex = 23;
            this.btnAtik.Text = "Atık Yönetimi";
            this.btnAtik.UseVisualStyleBackColor = false;
            this.btnAtik.Click += new System.EventHandler(this.btnAtik_Click_1);
            // 
            // cBRaporTipi
            // 
            this.cBRaporTipi.FormattingEnabled = true;
            this.cBRaporTipi.Location = new System.Drawing.Point(8, 66);
            this.cBRaporTipi.Name = "cBRaporTipi";
            this.cBRaporTipi.Size = new System.Drawing.Size(272, 24);
            this.cBRaporTipi.TabIndex = 22;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label3.Location = new System.Drawing.Point(3, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 23);
            this.label3.TabIndex = 21;
            this.label3.Text = "Rapor Tipi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label2.Location = new System.Drawing.Point(3, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(263, 32);
            this.label2.TabIndex = 20;
            this.label2.Text = "Rapor Tipi ve Modülü";
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(985, 37);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 20;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 32);
            this.label1.TabIndex = 19;
            this.label1.Text = "Rapor Oluştur";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dTPBitis);
            this.panel2.Controls.Add(this.dTPBaslangic);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtRaporAdi);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(53, 351);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1007, 94);
            this.panel2.TabIndex = 21;
            // 
            // dTPBitis
            // 
            this.dTPBitis.Location = new System.Drawing.Point(718, 53);
            this.dTPBitis.Name = "dTPBitis";
            this.dTPBitis.Size = new System.Drawing.Size(200, 22);
            this.dTPBitis.TabIndex = 27;
            // 
            // dTPBaslangic
            // 
            this.dTPBaslangic.Location = new System.Drawing.Point(470, 53);
            this.dTPBaslangic.Name = "dTPBaslangic";
            this.dTPBaslangic.Size = new System.Drawing.Size(200, 22);
            this.dTPBaslangic.TabIndex = 26;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label12.Location = new System.Drawing.Point(715, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 23);
            this.label12.TabIndex = 25;
            this.label12.Text = "Dönem Bitişi";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label11.Location = new System.Drawing.Point(467, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(146, 23);
            this.label11.TabIndex = 24;
            this.label11.Text = "Dönem Başlangıcı";
            // 
            // txtRaporAdi
            // 
            this.txtRaporAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtRaporAdi.Location = new System.Drawing.Point(7, 48);
            this.txtRaporAdi.Name = "txtRaporAdi";
            this.txtRaporAdi.Size = new System.Drawing.Size(293, 34);
            this.txtRaporAdi.TabIndex = 23;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label10.Location = new System.Drawing.Point(5, 25);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 23);
            this.label10.TabIndex = 22;
            this.label10.Text = "Rapor Adı:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label5.Location = new System.Drawing.Point(3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(178, 32);
            this.label5.TabIndex = 21;
            this.label5.Text = "Rapor Bilgileri";
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(280, 513);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(173, 64);
            this.btnKaydet.TabIndex = 24;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(110)))), ((int)(((byte)(243)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(471, 513);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(173, 64);
            this.btnGeriDon.TabIndex = 25;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // AdminRaporlama
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pBBildirimler);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminRaporlama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminRaporlama";
            this.Load += new System.EventHandler(this.AdminRaporlama_Load_1);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cBRaporTipi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAtik;
        private System.Windows.Forms.Button btnTuketim;
        private System.Windows.Forms.Button btnEmisyon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DateTimePicker dTPBitis;
        private System.Windows.Forms.DateTimePicker dTPBaslangic;
        private System.Windows.Forms.TextBox txtRaporAdi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
    }
}