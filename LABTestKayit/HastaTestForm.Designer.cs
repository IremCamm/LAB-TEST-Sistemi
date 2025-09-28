namespace LABTestKayit
{
    partial class HastaTestForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HastaTestForm));
            this.lblHastaAdi = new System.Windows.Forms.Label();
            this.cbTestler = new System.Windows.Forms.ComboBox();
            this.dgvTestler = new System.Windows.Forms.DataGridView();
            this.btnTestEkle = new System.Windows.Forms.Button();
            this.btnSonucGir = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHastaAdi
            // 
            this.lblHastaAdi.AutoSize = true;
            this.lblHastaAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHastaAdi.Location = new System.Drawing.Point(729, 235);
            this.lblHastaAdi.Name = "lblHastaAdi";
            this.lblHastaAdi.Size = new System.Drawing.Size(53, 20);
            this.lblHastaAdi.TabIndex = 0;
            this.lblHastaAdi.Text = "label1";
            // 
            // cbTestler
            // 
            this.cbTestler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbTestler.FormattingEnabled = true;
            this.cbTestler.Location = new System.Drawing.Point(563, 320);
            this.cbTestler.Name = "cbTestler";
            this.cbTestler.Size = new System.Drawing.Size(121, 28);
            this.cbTestler.TabIndex = 1;
            // 
            // dgvTestler
            // 
            this.dgvTestler.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvTestler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTestler.Location = new System.Drawing.Point(6, 88);
            this.dgvTestler.Name = "dgvTestler";
            this.dgvTestler.RowHeadersWidth = 51;
            this.dgvTestler.RowTemplate.Height = 24;
            this.dgvTestler.Size = new System.Drawing.Size(446, 557);
            this.dgvTestler.TabIndex = 14;
            // 
            // btnTestEkle
            // 
            this.btnTestEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTestEkle.Location = new System.Drawing.Point(563, 369);
            this.btnTestEkle.Name = "btnTestEkle";
            this.btnTestEkle.Size = new System.Drawing.Size(109, 40);
            this.btnTestEkle.TabIndex = 15;
            this.btnTestEkle.Text = "Test Ekle";
            this.btnTestEkle.UseVisualStyleBackColor = true;
            this.btnTestEkle.Click += new System.EventHandler(this.btnTestEkle_Click);
            // 
            // btnSonucGir
            // 
            this.btnSonucGir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSonucGir.Location = new System.Drawing.Point(810, 373);
            this.btnSonucGir.Name = "btnSonucGir";
            this.btnSonucGir.Size = new System.Drawing.Size(109, 40);
            this.btnSonucGir.TabIndex = 16;
            this.btnSonucGir.Text = "Sonuç Gir";
            this.btnSonucGir.UseVisualStyleBackColor = true;
            this.btnSonucGir.Click += new System.EventHandler(this.btnSonucGir_Click);
            // 
            // txtSonuc
            // 
            this.txtSonuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSonuc.Location = new System.Drawing.Point(810, 321);
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(100, 27);
            this.txtSonuc.TabIndex = 18;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(793, 88);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(86, 87);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(480, 328);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "Testler:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(729, 324);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Sonuç:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(574, 235);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Hasta Ad-Soyad:";
            // 
            // HastaTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 677);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.btnSonucGir);
            this.Controls.Add(this.btnTestEkle);
            this.Controls.Add(this.dgvTestler);
            this.Controls.Add(this.cbTestler);
            this.Controls.Add(this.lblHastaAdi);
            this.Name = "HastaTestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HastaTestForm";
            this.Load += new System.EventHandler(this.HastaTestForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHastaAdi;
        private System.Windows.Forms.ComboBox cbTestler;
        private System.Windows.Forms.DataGridView dgvTestler;
        private System.Windows.Forms.Button btnTestEkle;
        private System.Windows.Forms.Button btnSonucGir;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}