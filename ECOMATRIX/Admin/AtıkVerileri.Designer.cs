namespace ECOMATRIX
{
    partial class AtıkVerileri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AtıkVerileri));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dGWAtik = new System.Windows.Forms.DataGridView();
            this.pBBildirimler = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGeriDon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // dGWAtik
            // 
            this.dGWAtik.BackgroundColor = System.Drawing.Color.White;
            this.dGWAtik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGWAtik.Location = new System.Drawing.Point(183, 313);
            this.dGWAtik.Name = "dGWAtik";
            this.dGWAtik.RowHeadersWidth = 51;
            this.dGWAtik.Size = new System.Drawing.Size(889, 378);
            this.dGWAtik.TabIndex = 19;
            // 
            // pBBildirimler
            // 
            this.pBBildirimler.Image = ((System.Drawing.Image)(resources.GetObject("pBBildirimler.Image")));
            this.pBBildirimler.Location = new System.Drawing.Point(997, 19);
            this.pBBildirimler.Name = "pBBildirimler";
            this.pBBildirimler.Size = new System.Drawing.Size(75, 75);
            this.pBBildirimler.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBBildirimler.TabIndex = 18;
            this.pBBildirimler.TabStop = false;
            this.pBBildirimler.Click += new System.EventHandler(this.pBBildirimler_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(233, 25);
            this.label1.TabIndex = 16;
            this.label1.Text = "ATIK YÖNETİM MODÜLÜ";
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(481, 19);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(365, 225);
            this.chart1.TabIndex = 22;
            this.chart1.Text = "chart1";
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDon.Location = new System.Drawing.Point(12, 650);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(164, 41);
            this.btnGeriDon.TabIndex = 88;
            this.btnGeriDon.Text = "GERİ DÖN";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // AtıkVerileri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 711);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.dGWAtik);
            this.Controls.Add(this.pBBildirimler);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AtıkVerileri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AtıkVerileri";
            this.Load += new System.EventHandler(this.AtıkVerileri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGWAtik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBBildirimler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dGWAtik;
        private System.Windows.Forms.PictureBox pBBildirimler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnGeriDon;
    }
}