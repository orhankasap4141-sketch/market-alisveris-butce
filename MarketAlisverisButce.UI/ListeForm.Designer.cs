namespace MarketAlisverisButce.UI
{
    partial class ListeForm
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
            txtAd = new TextBox();
            nudAdet = new NumericUpDown();
            txtFiyat = new TextBox();
            txtKategori = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            txtArama = new TextBox();
            cmbDurum = new ComboBox();
            dgvListe = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvListe).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(53, 28);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 0;
            txtAd.TextChanged += txtAd_TextChanged;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(59, 93);
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(150, 27);
            nudAdet.TabIndex = 1;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(54, 146);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(125, 27);
            txtFiyat.TabIndex = 2;
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(58, 199);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(125, 27);
            txtKategori.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(70, 271);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 29);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(74, 330);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(94, 29);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(80, 381);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(358, 26);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(125, 27);
            txtArama.TabIndex = 7;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(379, 88);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(151, 28);
            cmbDurum.TabIndex = 8;
            cmbDurum.SelectedIndexChanged += cmbDurum_SelectedIndexChanged;
            // 
            // dgvListe
            // 
            dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListe.Location = new Point(426, 209);
            dgvListe.Name = "dgvListe";
            dgvListe.RowHeadersWidth = 51;
            dgvListe.Size = new Size(300, 188);
            dgvListe.TabIndex = 9;
            // 
            // ListeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvListe);
            Controls.Add(cmbDurum);
            Controls.Add(txtArama);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtKategori);
            Controls.Add(txtFiyat);
            Controls.Add(nudAdet);
            Controls.Add(txtAd);
            Name = "ListeForm";
            Text = "ListeForm";
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvListe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private NumericUpDown nudAdet;
        private TextBox txtFiyat;
        private TextBox txtKategori;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private TextBox txtArama;
        private ComboBox cmbDurum;
        private DataGridView dgvListe;
    }
}