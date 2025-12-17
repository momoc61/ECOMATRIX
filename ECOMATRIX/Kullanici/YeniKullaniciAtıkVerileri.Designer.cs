namespace ECOMATRIX
{
    partial class YeniKullaniciAtıkVerileri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YeniKullaniciAtıkVerileri));
            this.label3 = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnVazgec = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.dGWAtik = new System.Windows.Forms.DataGridView();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            this.btnHakkimizda = new System.Windows.Forms.Button();
            this.pBYardim = new System.Windows.Forms.PictureBox();
            this.checkedListBoxAtik = new System.Windows.Forms.CheckedListBox();
            this.checkedListBoxBertaraf = new System.Windows.Forms.CheckedListBox();
            this.checkedListBoxBirim = new System.Windows.Forms.CheckedListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTehlikeliAtik = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTehlikesizAtik = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtGeriDonusturulenAtik = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtGeriDonusumOrani = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label3.Location = new System.Drawing.Point(77, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 17);
            this.label3.TabIndex = 43;
            this.label3.Text = "Miktar";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMiktar.Location = new System.Drawing.Point(12, 138);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(186, 31);
            this.txtMiktar.TabIndex = 42;
            this.txtMiktar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMiktar_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label2.Location = new System.Drawing.Point(63, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 17);
            this.label2.TabIndex = 41;
            this.label2.Text = "Atık Türü";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(22, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 21);
            this.label1.TabIndex = 97;
            this.label1.Text = "ATIK YÖNETİM VERİLERİ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label5.Location = new System.Drawing.Point(51, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 17);
            this.label5.TabIndex = 104;
            this.label5.Text = "Bertaraf Yöntemi";
            // 
            // btnVazgec
            // 
            this.btnVazgec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnVazgec.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVazgec.ForeColor = System.Drawing.Color.White;
            this.btnVazgec.Location = new System.Drawing.Point(144, 520);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new System.Drawing.Size(126, 41);
            this.btnVazgec.TabIndex = 109;
            this.btnVazgec.Text = "VAZGEÇ";
            this.btnVazgec.UseVisualStyleBackColor = false;
            this.btnVazgec.Click += new System.EventHandler(this.btnVazgec_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(9, 520);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(129, 41);
            this.btnKaydet.TabIndex = 108;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(12, 648);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(164, 41);
            this.btnGeriDon.TabIndex = 114;
            this.btnGeriDon.Text = "GERİ DÖN";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // dGWAtik
            // 
            this.dGWAtik.BackgroundColor = System.Drawing.Color.White;
            this.dGWAtik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGWAtik.Location = new System.Drawing.Point(276, 143);
            this.dGWAtik.Name = "dGWAtik";
            this.dGWAtik.RowHeadersWidth = 51;
            this.dGWAtik.Size = new System.Drawing.Size(796, 379);
            this.dGWAtik.TabIndex = 113;
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(997, 15);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 112;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click);
            // 
            // btnHakkimizda
            // 
            this.btnHakkimizda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(123)))), ((int)(((byte)(139)))));
            this.btnHakkimizda.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakkimizda.ForeColor = System.Drawing.Color.White;
            this.btnHakkimizda.Location = new System.Drawing.Point(855, 648);
            this.btnHakkimizda.Name = "btnHakkimizda";
            this.btnHakkimizda.Size = new System.Drawing.Size(211, 44);
            this.btnHakkimizda.TabIndex = 111;
            this.btnHakkimizda.Text = "HAKKIMIZDA";
            this.btnHakkimizda.UseVisualStyleBackColor = false;
            // 
            // pBYardim
            // 
            this.pBYardim.Image = ((System.Drawing.Image)(resources.GetObject("pBYardim.Image")));
            this.pBYardim.Location = new System.Drawing.Point(998, 560);
            this.pBYardim.Name = "pBYardim";
            this.pBYardim.Size = new System.Drawing.Size(60, 60);
            this.pBYardim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBYardim.TabIndex = 110;
            this.pBYardim.TabStop = false;
            // 
            // checkedListBoxAtik
            // 
            this.checkedListBoxAtik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.checkedListBoxAtik.FormattingEnabled = true;
            this.checkedListBoxAtik.Location = new System.Drawing.Point(12, 73);
            this.checkedListBoxAtik.Margin = new System.Windows.Forms.Padding(2);
            this.checkedListBoxAtik.Name = "checkedListBoxAtik";
            this.checkedListBoxAtik.Size = new System.Drawing.Size(186, 46);
            this.checkedListBoxAtik.TabIndex = 115;
            // 
            // checkedListBoxBertaraf
            // 
            this.checkedListBoxBertaraf.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkedListBoxBertaraf.FormattingEnabled = true;
            this.checkedListBoxBertaraf.Location = new System.Drawing.Point(12, 200);
            this.checkedListBoxBertaraf.Name = "checkedListBoxBertaraf";
            this.checkedListBoxBertaraf.Size = new System.Drawing.Size(186, 46);
            this.checkedListBoxBertaraf.TabIndex = 116;
            // 
            // checkedListBoxBirim
            // 
            this.checkedListBoxBirim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkedListBoxBirim.FormattingEnabled = true;
            this.checkedListBoxBirim.Location = new System.Drawing.Point(12, 268);
            this.checkedListBoxBirim.Name = "checkedListBoxBirim";
            this.checkedListBoxBirim.Size = new System.Drawing.Size(186, 46);
            this.checkedListBoxBirim.TabIndex = 118;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label6.Location = new System.Drawing.Point(51, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 17);
            this.label6.TabIndex = 117;
            this.label6.Text = "Birim";
            // 
            // txtTehlikeliAtik
            // 
            this.txtTehlikeliAtik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTehlikeliAtik.Location = new System.Drawing.Point(12, 333);
            this.txtTehlikeliAtik.Name = "txtTehlikeliAtik";
            this.txtTehlikeliAtik.Size = new System.Drawing.Size(186, 26);
            this.txtTehlikeliAtik.TabIndex = 120;
            this.txtTehlikeliAtik.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTehlikeliAtik_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label7.Location = new System.Drawing.Point(51, 314);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 17);
            this.label7.TabIndex = 119;
            this.label7.Text = "Tehlikeli Atık";
            // 
            // txtTehlikesizAtik
            // 
            this.txtTehlikesizAtik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTehlikesizAtik.Location = new System.Drawing.Point(12, 382);
            this.txtTehlikesizAtik.Name = "txtTehlikesizAtik";
            this.txtTehlikesizAtik.Size = new System.Drawing.Size(186, 26);
            this.txtTehlikesizAtik.TabIndex = 122;
            this.txtTehlikesizAtik.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTehlikesizAtik_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label8.Location = new System.Drawing.Point(51, 362);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 17);
            this.label8.TabIndex = 121;
            this.label8.Text = "Tehlikesiz Atık";
            // 
            // txtGeriDonusturulenAtik
            // 
            this.txtGeriDonusturulenAtik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGeriDonusturulenAtik.Location = new System.Drawing.Point(12, 431);
            this.txtGeriDonusturulenAtik.Name = "txtGeriDonusturulenAtik";
            this.txtGeriDonusturulenAtik.Size = new System.Drawing.Size(186, 26);
            this.txtGeriDonusturulenAtik.TabIndex = 124;
            this.txtGeriDonusturulenAtik.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGeriDonusturulenAtik_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label9.Location = new System.Drawing.Point(9, 411);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(138, 17);
            this.label9.TabIndex = 123;
            this.label9.Text = "Geri Dönüştürülen Atık";
            // 
            // txtGeriDonusumOrani
            // 
            this.txtGeriDonusumOrani.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGeriDonusumOrani.Location = new System.Drawing.Point(12, 479);
            this.txtGeriDonusumOrani.Name = "txtGeriDonusumOrani";
            this.txtGeriDonusumOrani.Size = new System.Drawing.Size(186, 26);
            this.txtGeriDonusumOrani.TabIndex = 126;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label10.Location = new System.Drawing.Point(51, 460);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(142, 17);
            this.label10.TabIndex = 125;
            this.label10.Text = "Geri Dönüşüm Oranı %";
            // 
            // YeniKullaniciAtıkVerileri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.checkedListBoxAtik);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.dGWAtik);
            this.Controls.Add(this.pBBildirimler);
            this.Controls.Add(this.btnHakkimizda);
            this.Controls.Add(this.pBYardim);
            this.Controls.Add(this.btnVazgec);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtGeriDonusumOrani);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtGeriDonusturulenAtik);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtTehlikesizAtik);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtTehlikeliAtik);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.checkedListBoxBirim);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.checkedListBoxBertaraf);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtMiktar);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "YeniKullaniciAtıkVerileri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YeniKullaniciAtıkVerileri";
            this.Load += new System.EventHandler(this.YeniKullaniciAtıkVerileri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnVazgec;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.DataGridView dGWAtik;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.Button btnHakkimizda;
        private System.Windows.Forms.PictureBox pBYardim;
        private System.Windows.Forms.CheckedListBox checkedListBoxAtik;
        private System.Windows.Forms.CheckedListBox checkedListBoxBertaraf;
        private System.Windows.Forms.CheckedListBox checkedListBoxBirim;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTehlikeliAtik;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTehlikesizAtik;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtGeriDonusturulenAtik;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtGeriDonusumOrani;
        private System.Windows.Forms.Label label10;
    }
}