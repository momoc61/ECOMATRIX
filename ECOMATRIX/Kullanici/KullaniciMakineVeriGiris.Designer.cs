namespace ECOMATRIX
{
    partial class KullaniciMakineVeriGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullaniciMakineVeriGiris));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHarcananElektrik = new System.Windows.Forms.TextBox();
            this.txtSuVerileri = new System.Windows.Forms.TextBox();
            this.txtUretilenUrun = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnVazgec = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.dGVMakineVerileri = new System.Windows.Forms.DataGridView();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            this.btnHakkimizda = new System.Windows.Forms.Button();
            this.pBYardim = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVMakineVerileri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label1.Location = new System.Drawing.Point(18, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 32);
            this.label1.TabIndex = 108;
            this.label1.Text = "MAKİNE VERİ GİRİŞİ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label2.Location = new System.Drawing.Point(62, 90);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 23);
            this.label2.TabIndex = 109;
            this.label2.Text = "Harcanan Elektrik (kWh)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label3.Location = new System.Drawing.Point(62, 170);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 23);
            this.label3.TabIndex = 110;
            this.label3.Text = "Su Verileri (m³)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label4.Location = new System.Drawing.Point(62, 250);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(162, 23);
            this.label4.TabIndex = 111;
            this.label4.Text = "Üretilen Ürün (adet)";
            // 
            // txtHarcananElektrik
            // 
            this.txtHarcananElektrik.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHarcananElektrik.Location = new System.Drawing.Point(12, 118);
            this.txtHarcananElektrik.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHarcananElektrik.Name = "txtHarcananElektrik";
            this.txtHarcananElektrik.Size = new System.Drawing.Size(276, 37);
            this.txtHarcananElektrik.TabIndex = 114;
            this.txtHarcananElektrik.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHarcananElektrik_KeyPress);
            // 
            // txtSuVerileri
            // 
            this.txtSuVerileri.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSuVerileri.Location = new System.Drawing.Point(12, 198);
            this.txtSuVerileri.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSuVerileri.Name = "txtSuVerileri";
            this.txtSuVerileri.Size = new System.Drawing.Size(276, 37);
            this.txtSuVerileri.TabIndex = 115;
            this.txtSuVerileri.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSuVerileri_KeyPress);
            // 
            // txtUretilenUrun
            // 
            this.txtUretilenUrun.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUretilenUrun.Location = new System.Drawing.Point(12, 278);
            this.txtUretilenUrun.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUretilenUrun.Name = "txtUretilenUrun";
            this.txtUretilenUrun.Size = new System.Drawing.Size(276, 37);
            this.txtUretilenUrun.TabIndex = 116;
            this.txtUretilenUrun.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUretilenUrun_KeyPress);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(8, 340);
            this.btnKaydet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(132, 63);
            this.btnKaydet.TabIndex = 119;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnVazgec
            // 
            this.btnVazgec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnVazgec.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVazgec.ForeColor = System.Drawing.Color.White;
            this.btnVazgec.Location = new System.Drawing.Point(156, 340);
            this.btnVazgec.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new System.Drawing.Size(132, 63);
            this.btnVazgec.TabIndex = 120;
            this.btnVazgec.Text = "VAZGEÇ";
            this.btnVazgec.UseVisualStyleBackColor = false;
            this.btnVazgec.Click += new System.EventHandler(this.btnVazgec_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(12, 681);
            this.btnGeriDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(164, 41);
            this.btnGeriDon.TabIndex = 133;
            this.btnGeriDon.Text = "GERİ DÖN";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // dGVMakineVerileri
            // 
            this.dGVMakineVerileri.BackgroundColor = System.Drawing.Color.White;
            this.dGVMakineVerileri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVMakineVerileri.Location = new System.Drawing.Point(324, 90);
            this.dGVMakineVerileri.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dGVMakineVerileri.Name = "dGVMakineVerileri";
            this.dGVMakineVerileri.RowHeadersWidth = 51;
            this.dGVMakineVerileri.Size = new System.Drawing.Size(752, 549);
            this.dGVMakineVerileri.TabIndex = 131;
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(1001, 5);
            this.pBBildirimler.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 132;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click);
            // 
            // btnHakkimizda
            // 
            this.btnHakkimizda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(123)))), ((int)(((byte)(139)))));
            this.btnHakkimizda.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakkimizda.ForeColor = System.Drawing.Color.White;
            this.btnHakkimizda.Location = new System.Drawing.Point(783, 681);
            this.btnHakkimizda.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHakkimizda.Name = "btnHakkimizda";
            this.btnHakkimizda.Size = new System.Drawing.Size(211, 44);
            this.btnHakkimizda.TabIndex = 130;
            this.btnHakkimizda.Text = "HAKKIMIZDA";
            this.btnHakkimizda.UseVisualStyleBackColor = false;
            this.btnHakkimizda.Click += new System.EventHandler(this.btnHakkimizda_Click);
            // 
            // pBYardim
            // 
            this.pBYardim.Image = ((System.Drawing.Image)(resources.GetObject("pBYardim.Image")));
            this.pBYardim.Location = new System.Drawing.Point(1016, 665);
            this.pBYardim.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pBYardim.Name = "pBYardim";
            this.pBYardim.Size = new System.Drawing.Size(60, 60);
            this.pBYardim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBYardim.TabIndex = 129;
            this.pBYardim.TabStop = false;
            this.pBYardim.Click += new System.EventHandler(this.pBYardim_Click);
            // 
            // KullaniciMakineVeriGiris
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.txtUretilenUrun);
            this.Controls.Add(this.txtSuVerileri);
            this.Controls.Add(this.txtHarcananElektrik);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.pBBildirimler);
            this.Controls.Add(this.dGVMakineVerileri);
            this.Controls.Add(this.btnHakkimizda);
            this.Controls.Add(this.pBYardim);
            this.Controls.Add(this.btnVazgec);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "KullaniciMakineVeriGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "          ";
            this.Load += new System.EventHandler(this.KullaniciMakineVeriGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVMakineVerileri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBYardim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHarcananElektrik;
        private System.Windows.Forms.TextBox txtSuVerileri;
        private System.Windows.Forms.TextBox txtUretilenUrun;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnVazgec;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.DataGridView dGVMakineVerileri;
        private System.Windows.Forms.Button btnHakkimizda;
        private System.Windows.Forms.PictureBox pBYardim;
    }
}

