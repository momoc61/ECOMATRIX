namespace ECOMATRIX.Admin
{
    partial class AdminOnayKuyrugu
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
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.cmbVeriTuru = new System.Windows.Forms.ComboBox();
            this.lblVeriTuru = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.groupBoxDetay = new System.Windows.Forms.GroupBox();
            this.txtDetay = new System.Windows.Forms.TextBox();
            this.lblToplamKayit = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.groupBoxDetay.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Location = new System.Drawing.Point(3, 110);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersWidth = 51;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(817, 450);
            this.dgvPending.TabIndex = 0;
            this.dgvPending.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellClick);
            this.dgvPending.SelectionChanged += new System.EventHandler(this.dgvPending_SelectionChanged);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(321, 41);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "Admin Onay Kuyruğu";
            // 
            // cmbVeriTuru
            // 
            this.cmbVeriTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeriTuru.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbVeriTuru.FormattingEnabled = true;
            this.cmbVeriTuru.Items.AddRange(new object[] {
            "Tümü",
            "Atık Verileri",
            "Tüketim Verileri",
            "Emisyon Verileri"});
            this.cmbVeriTuru.Location = new System.Drawing.Point(120, 75);
            this.cmbVeriTuru.Name = "cmbVeriTuru";
            this.cmbVeriTuru.Size = new System.Drawing.Size(200, 31);
            this.cmbVeriTuru.TabIndex = 2;
            this.cmbVeriTuru.SelectedIndexChanged += new System.EventHandler(this.cmbVeriTuru_SelectedIndexChanged);
            // 
            // lblVeriTuru
            // 
            this.lblVeriTuru.AutoSize = true;
            this.lblVeriTuru.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVeriTuru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblVeriTuru.Location = new System.Drawing.Point(20, 78);
            this.lblVeriTuru.Name = "lblVeriTuru";
            this.lblVeriTuru.Size = new System.Drawing.Size(83, 23);
            this.lblVeriTuru.TabIndex = 3;
            this.lblVeriTuru.Text = "Veri Türü:";
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(340, 72);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(120, 35);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(27, 625);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(120, 35);
            this.btnGeriDon.TabIndex = 5;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // groupBoxDetay
            // 
            this.groupBoxDetay.Controls.Add(this.txtDetay);
            this.groupBoxDetay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBoxDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.groupBoxDetay.Location = new System.Drawing.Point(826, 110);
            this.groupBoxDetay.Name = "groupBoxDetay";
            this.groupBoxDetay.Size = new System.Drawing.Size(246, 450);
            this.groupBoxDetay.TabIndex = 6;
            this.groupBoxDetay.TabStop = false;
            this.groupBoxDetay.Text = "Detay Bilgileri";
            // 
            // txtDetay
            // 
            this.txtDetay.BackColor = System.Drawing.Color.White;
            this.txtDetay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDetay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDetay.Location = new System.Drawing.Point(10, 30);
            this.txtDetay.Multiline = true;
            this.txtDetay.Name = "txtDetay";
            this.txtDetay.ReadOnly = true;
            this.txtDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetay.Size = new System.Drawing.Size(220, 410);
            this.txtDetay.TabIndex = 0;
            // 
            // lblToplamKayit
            // 
            this.lblToplamKayit.AutoSize = true;
            this.lblToplamKayit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKayit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblToplamKayit.Location = new System.Drawing.Point(20, 580);
            this.lblToplamKayit.Name = "lblToplamKayit";
            this.lblToplamKayit.Size = new System.Drawing.Size(125, 23);
            this.lblToplamKayit.TabIndex = 7;
            this.lblToplamKayit.Text = "Toplam Kayıt: 0";
            // 
            // AdminOnayKuyrugu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.lblToplamKayit);
            this.Controls.Add(this.groupBoxDetay);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.lblVeriTuru);
            this.Controls.Add(this.cmbVeriTuru);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.dgvPending);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminOnayKuyrugu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Onay Kuyruğu";
            this.Load += new System.EventHandler(this.AdminOnayKuyrugu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.groupBoxDetay.ResumeLayout(false);
            this.groupBoxDetay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.ComboBox cmbVeriTuru;
        private System.Windows.Forms.Label lblVeriTuru;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.GroupBox groupBoxDetay;
        private System.Windows.Forms.TextBox txtDetay;
        private System.Windows.Forms.Label lblToplamKayit;
    }
}