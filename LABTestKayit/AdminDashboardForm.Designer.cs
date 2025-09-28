namespace LABTestKayit
{
    partial class AdminDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pieChart1 = new LiveCharts.WinForms.PieChart();
            this.btnStaffYonetimi = new MaterialSkin.Controls.MaterialButton();
            this.btnTestTuruYonetimi = new MaterialSkin.Controls.MaterialButton();
            this.btnTestSonuclari = new MaterialSkin.Controls.MaterialButton();
            this.btnHastaListesi = new MaterialSkin.Controls.MaterialButton();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.cartesianChart1 = new LiveCharts.Wpf.CartesianChart();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(6, 90);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(108, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pieChart1
            // 
            this.pieChart1.Location = new System.Drawing.Point(607, 104);
            this.pieChart1.Name = "pieChart1";
            this.pieChart1.Size = new System.Drawing.Size(254, 313);
            this.pieChart1.TabIndex = 5;
            this.pieChart1.Text = "pieChart1";
            // 
            // btnStaffYonetimi
            // 
            this.btnStaffYonetimi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnStaffYonetimi.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnStaffYonetimi.Depth = 0;
            this.btnStaffYonetimi.HighEmphasis = true;
            this.btnStaffYonetimi.Icon = null;
            this.btnStaffYonetimi.Location = new System.Drawing.Point(215, 206);
            this.btnStaffYonetimi.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnStaffYonetimi.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnStaffYonetimi.Name = "btnStaffYonetimi";
            this.btnStaffYonetimi.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnStaffYonetimi.Size = new System.Drawing.Size(154, 36);
            this.btnStaffYonetimi.TabIndex = 6;
            this.btnStaffYonetimi.Text = "Çalışan Yönetimi";
            this.btnStaffYonetimi.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnStaffYonetimi.UseAccentColor = false;
            this.btnStaffYonetimi.UseVisualStyleBackColor = true;
            this.btnStaffYonetimi.Click += new System.EventHandler(this.btnStaffYonetimi_Click);
            // 
            // btnTestTuruYonetimi
            // 
            this.btnTestTuruYonetimi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTestTuruYonetimi.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTestTuruYonetimi.Depth = 0;
            this.btnTestTuruYonetimi.HighEmphasis = true;
            this.btnTestTuruYonetimi.Icon = null;
            this.btnTestTuruYonetimi.Location = new System.Drawing.Point(215, 280);
            this.btnTestTuruYonetimi.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTestTuruYonetimi.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTestTuruYonetimi.Name = "btnTestTuruYonetimi";
            this.btnTestTuruYonetimi.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTestTuruYonetimi.Size = new System.Drawing.Size(169, 36);
            this.btnTestTuruYonetimi.TabIndex = 7;
            this.btnTestTuruYonetimi.Text = "Test Türü Yönetimi";
            this.btnTestTuruYonetimi.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnTestTuruYonetimi.UseAccentColor = false;
            this.btnTestTuruYonetimi.UseVisualStyleBackColor = true;
            this.btnTestTuruYonetimi.Click += new System.EventHandler(this.btnTestTuruYonetimi_Click_1);
            // 
            // btnTestSonuclari
            // 
            this.btnTestSonuclari.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTestSonuclari.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnTestSonuclari.Depth = 0;
            this.btnTestSonuclari.HighEmphasis = true;
            this.btnTestSonuclari.Icon = null;
            this.btnTestSonuclari.Location = new System.Drawing.Point(215, 416);
            this.btnTestSonuclari.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTestSonuclari.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnTestSonuclari.Name = "btnTestSonuclari";
            this.btnTestSonuclari.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnTestSonuclari.Size = new System.Drawing.Size(140, 36);
            this.btnTestSonuclari.TabIndex = 8;
            this.btnTestSonuclari.Text = "Test Sonuçları";
            this.btnTestSonuclari.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnTestSonuclari.UseAccentColor = false;
            this.btnTestSonuclari.UseVisualStyleBackColor = true;
            this.btnTestSonuclari.Click += new System.EventHandler(this.btnTestSonuclari_Click);
            // 
            // btnHastaListesi
            // 
            this.btnHastaListesi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnHastaListesi.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnHastaListesi.Depth = 0;
            this.btnHastaListesi.HighEmphasis = true;
            this.btnHastaListesi.Icon = null;
            this.btnHastaListesi.Location = new System.Drawing.Point(215, 348);
            this.btnHastaListesi.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnHastaListesi.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnHastaListesi.Name = "btnHastaListesi";
            this.btnHastaListesi.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnHastaListesi.Size = new System.Drawing.Size(124, 36);
            this.btnHastaListesi.TabIndex = 9;
            this.btnHastaListesi.Text = "Hasta Listesi";
            this.btnHastaListesi.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnHastaListesi.UseAccentColor = false;
            this.btnHastaListesi.UseVisualStyleBackColor = true;
            this.btnHastaListesi.Click += new System.EventHandler(this.btnHastaListesi_Click);
            // 
            // elementHost1
            // 
            this.elementHost1.Location = new System.Drawing.Point(618, 450);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(200, 100);
            this.elementHost1.TabIndex = 10;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = this.cartesianChart1;
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 681);
            this.Controls.Add(this.elementHost1);
            this.Controls.Add(this.btnHastaListesi);
            this.Controls.Add(this.btnTestSonuclari);
            this.Controls.Add(this.btnTestTuruYonetimi);
            this.Controls.Add(this.btnStaffYonetimi);
            this.Controls.Add(this.pieChart1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboardForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminDashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private LiveCharts.WinForms.PieChart pieChart1;
        private MaterialSkin.Controls.MaterialButton btnStaffYonetimi;
        private MaterialSkin.Controls.MaterialButton btnTestTuruYonetimi;
        private MaterialSkin.Controls.MaterialButton btnTestSonuclari;
        private MaterialSkin.Controls.MaterialButton btnHastaListesi;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private LiveCharts.Wpf.CartesianChart cartesianChart1;
    }
}