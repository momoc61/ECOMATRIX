namespace ECOMATRIX
{
    partial class KullaniciAtikVerileri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullaniciAtikVerileri));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnHakkimizda = new System.Windows.Forms.Button();
            this.pBYardim = new System.Windows.Forms.PictureBox();
            this.btnYeniAtik = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.dGWAtik = new System.Windows.Forms.DataGridView();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            this.atikTuru = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.aylikAtikTrendi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dTPBitis = new System.Windows.Forms.DateTimePicker();
            this.dTPBaslangic = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.atikTuru)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aylikAtikTrendi)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHakkimizda
            // 
            this.btnHakkimizda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(123)))), ((int)(((byte)(139)))));
            this.btnHakkimizda.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakkimizda.ForeColor = System.Drawing.Color.White;
            this.btnHakkimizda.Location = new System.Drawing.Point(855, 651);
            this.btnHakkimizda.Name = "btnHakkimizda";
            this.btnHakkimizda.Size = new System.Drawing.Size(211, 44);
            this.btnHakkimizda.TabIndex = 95;
            this.btnHakkimizda.Text = "HAKKIMIZDA";
            this.btnHakkimizda.UseVisualStyleBackColor = false;
            this.btnHakkimizda.Click += new System.EventHandler(this.btnHakkimizda_Click);
            // 
            // pBYardim
            // 
            this.pBYardim.Image = ((System.Drawing.Image)(resources.GetObject("pBYardim.Image")));
            this.pBYardim.Location = new System.Drawing.Point(1006, 585);
            this.pBYardim.Name = "pBYardim";
            this.pBYardim.Size = new System.Drawing.Size(60, 60);
            this.pBYardim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBYardim.TabIndex = 94;
            this.pBYardim.TabStop = false;
            this.pBYardim.Click += new System.EventHandler(this.pBYardim_Click);
            // 
            // btnYeniAtik
            // 
            this.btnYeniAtik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnYeniAtik.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnYeniAtik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniAtik.ForeColor = System.Drawing.Color.White;
            this.btnYeniAtik.Location = new System.Drawing.Point(686, 54);
            this.btnYeniAtik.Margin = new System.Windows.Forms.Padding(0);
            this.btnYeniAtik.Name = "btnYeniAtik";
            this.btnYeniAtik.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnYeniAtik.Size = new System.Drawing.Size(302, 36);
            this.btnYeniAtik.TabIndex = 93;
            this.btnYeniAtik.Text = "+YENİ ATIK KAYDI";
            this.btnYeniAtik.UseVisualStyleBackColor = false;
            this.btnYeniAtik.Click += new System.EventHandler(this.btnAtik_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label1.Location = new System.Drawing.Point(17, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(295, 32);
            this.label1.TabIndex = 89;
            this.label1.Text = "ATIK YÖNETİM MODÜLÜ";
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(12, 650);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(164, 41);
            this.btnGeriDon.TabIndex = 98;
            this.btnGeriDon.Text = "GERİ DÖN";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // dGWAtik
            // 
            this.dGWAtik.BackgroundColor = System.Drawing.Color.White;
            this.dGWAtik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGWAtik.Location = new System.Drawing.Point(99, 379);
            this.dGWAtik.Name = "dGWAtik";
            this.dGWAtik.RowHeadersWidth = 51;
            this.dGWAtik.Size = new System.Drawing.Size(889, 200);
            this.dGWAtik.TabIndex = 97;
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(1006, 25);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 96;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click);
            // 
            // atikTuru
            // 
            chartArea1.Name = "ChartArea1";
            this.atikTuru.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.atikTuru.Legends.Add(legend1);
            this.atikTuru.Location = new System.Drawing.Point(99, 106);
            this.atikTuru.Name = "atikTuru";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.atikTuru.Series.Add(series1);
            this.atikTuru.Size = new System.Drawing.Size(445, 249);
            this.atikTuru.TabIndex = 99;
            this.atikTuru.Text = "chart1";
            // 
            // aylikAtikTrendi
            // 
            chartArea2.Name = "ChartArea1";
            this.aylikAtikTrendi.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.aylikAtikTrendi.Legends.Add(legend2);
            this.aylikAtikTrendi.Location = new System.Drawing.Point(564, 106);
            this.aylikAtikTrendi.Name = "aylikAtikTrendi";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.aylikAtikTrendi.Series.Add(series2);
            this.aylikAtikTrendi.Size = new System.Drawing.Size(424, 249);
            this.aylikAtikTrendi.TabIndex = 100;
            this.aylikAtikTrendi.Text = "chart1";
            // 
            // dTPBitis
            // 
            this.dTPBitis.Location = new System.Drawing.Point(344, 78);
            this.dTPBitis.Name = "dTPBitis";
            this.dTPBitis.Size = new System.Drawing.Size(200, 22);
            this.dTPBitis.TabIndex = 104;
            // 
            // dTPBaslangic
            // 
            this.dTPBaslangic.Location = new System.Drawing.Point(99, 78);
            this.dTPBaslangic.Name = "dTPBaslangic";
            this.dTPBaslangic.Size = new System.Drawing.Size(200, 22);
            this.dTPBaslangic.TabIndex = 103;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label12.Location = new System.Drawing.Point(340, 52);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 23);
            this.label12.TabIndex = 102;
            this.label12.Text = "Dönem Bitişi";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label11.Location = new System.Drawing.Point(95, 47);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(146, 23);
            this.label11.TabIndex = 101;
            this.label11.Text = "Dönem Başlangıcı";
            // 
            // KullaniciAtikVerileri
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.dTPBitis);
            this.Controls.Add(this.dTPBaslangic);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.aylikAtikTrendi);
            this.Controls.Add(this.atikTuru);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.dGWAtik);
            this.Controls.Add(this.pBBildirimler);
            this.Controls.Add(this.btnHakkimizda);
            this.Controls.Add(this.pBYardim);
            this.Controls.Add(this.btnYeniAtik);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "KullaniciAtikVerileri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KullaniciAtikVerileri";
            this.Load += new System.EventHandler(this.KullaniciAtikVerileri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.atikTuru)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aylikAtikTrendi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnHakkimizda;
        private System.Windows.Forms.PictureBox pBYardim;
        private System.Windows.Forms.Button btnYeniAtik;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.DataGridView dGWAtik;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.DataVisualization.Charting.Chart atikTuru;
        private System.Windows.Forms.DataVisualization.Charting.Chart aylikAtikTrendi;
        private System.Windows.Forms.DateTimePicker dTPBitis;
        private System.Windows.Forms.DateTimePicker dTPBaslangic;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
    }
}