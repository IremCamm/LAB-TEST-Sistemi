namespace LABTestKayit
{
    partial class StaffPanelForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffPanelForm));
            this.btnSonucGir = new System.Windows.Forms.Button();
            this.BtnHastaEkle = new System.Windows.Forms.Button();
            this.BtnTestEkle = new System.Windows.Forms.Button();
            this.dgvTestler = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSonucGir
            // 
            this.btnSonucGir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSonucGir.Location = new System.Drawing.Point(524, 350);
            this.btnSonucGir.Name = "btnSonucGir";
            this.btnSonucGir.Size = new System.Drawing.Size(135, 45);
            this.btnSonucGir.TabIndex = 0;
            this.btnSonucGir.Text = "Sonuç Gir";
            this.btnSonucGir.UseVisualStyleBackColor = true;
            this.btnSonucGir.Click += new System.EventHandler(this.btnSonucGir_Click);
            // 
            // BtnHastaEkle
            // 
            this.BtnHastaEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnHastaEkle.Location = new System.Drawing.Point(524, 231);
            this.BtnHastaEkle.Name = "BtnHastaEkle";
            this.BtnHastaEkle.Size = new System.Drawing.Size(135, 45);
            this.BtnHastaEkle.TabIndex = 1;
            this.BtnHastaEkle.Text = "Hasta Kaydet";
            this.BtnHastaEkle.UseVisualStyleBackColor = true;
            this.BtnHastaEkle.Click += new System.EventHandler(this.BtnHastaEkle_Click);
            // 
            // BtnTestEkle
            // 
            this.BtnTestEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnTestEkle.Location = new System.Drawing.Point(524, 289);
            this.BtnTestEkle.Name = "BtnTestEkle";
            this.BtnTestEkle.Size = new System.Drawing.Size(135, 45);
            this.BtnTestEkle.TabIndex = 2;
            this.BtnTestEkle.Text = "Test Ekle";
            this.BtnTestEkle.UseVisualStyleBackColor = true;
            this.BtnTestEkle.Click += new System.EventHandler(this.BtnTestEkle_Click);
            // 
            // dgvTestler
            // 
            this.dgvTestler.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvTestler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTestler.Location = new System.Drawing.Point(6, 80);
            this.dgvTestler.Name = "dgvTestler";
            this.dgvTestler.RowHeadersWidth = 51;
            this.dgvTestler.RowTemplate.Height = 24;
            this.dgvTestler.Size = new System.Drawing.Size(430, 446);
            this.dgvTestler.TabIndex = 14;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Window;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(655, 80);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(139, 114);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // StaffPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 532);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dgvTestler);
            this.Controls.Add(this.BtnTestEkle);
            this.Controls.Add(this.BtnHastaEkle);
            this.Controls.Add(this.btnSonucGir);
            this.Name = "StaffPanelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StaffPanelForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StaffPanelForm_FormClosed);
            this.Load += new System.EventHandler(this.StaffPanelForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSonucGir;
        private System.Windows.Forms.Button BtnHastaEkle;
        private System.Windows.Forms.Button BtnTestEkle;
        private System.Windows.Forms.DataGridView dgvTestler;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}