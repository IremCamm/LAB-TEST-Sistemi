namespace LABTestKayit
{
    partial class PatientDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PatientDashboardForm));
            this.dgvTestGecmisi = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestGecmisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTestGecmisi
            // 
            this.dgvTestGecmisi.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvTestGecmisi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTestGecmisi.Location = new System.Drawing.Point(6, 78);
            this.dgvTestGecmisi.Name = "dgvTestGecmisi";
            this.dgvTestGecmisi.RowHeadersWidth = 51;
            this.dgvTestGecmisi.RowTemplate.Height = 24;
            this.dgvTestGecmisi.Size = new System.Drawing.Size(758, 556);
            this.dgvTestGecmisi.TabIndex = 15;
            this.dgvTestGecmisi.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTestGecmisi_CellFormatting);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(813, 120);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // PatientDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 754);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dgvTestGecmisi);
            this.Name = "PatientDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PatientDashboardForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PatientDashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.PatientDashboardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestGecmisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTestGecmisi;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}