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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvListe).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(59, 76);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(173, 27);
            txtAd.TabIndex = 0;
            txtAd.TextChanged += txtAd_TextChanged;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(59, 162);
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(173, 27);
            nudAdet.TabIndex = 1;
            nudAdet.ValueChanged += nudAdet_ValueChanged;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(61, 251);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(173, 27);
            txtFiyat.TabIndex = 2;
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(61, 334);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(173, 27);
            txtKategori.TabIndex = 3;
            txtKategori.TextChanged += txtKategori_TextChanged;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(162, 421);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(171, 83);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(379, 421);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(166, 83);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(281, 550);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(171, 83);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(428, 76);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(173, 27);
            txtArama.TabIndex = 7;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(428, 162);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(173, 28);
            cmbDurum.TabIndex = 8;
            cmbDurum.SelectedIndexChanged += cmbDurum_SelectedIndexChanged;
            // 
            // dgvListe
            // 
            dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListe.Location = new Point(863, 53);
            dgvListe.Name = "dgvListe";
            dgvListe.RowHeadersWidth = 51;
            dgvListe.Size = new Size(878, 644);
            dgvListe.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 53);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 10;
            label1.Text = "Ürün Adı: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 139);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 11;
            label2.Text = "Adet: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 228);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 12;
            label3.Text = "Fiyat:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 311);
            label4.Name = "label4";
            label4.Size = new Size(118, 20);
            label4.TabIndex = 13;
            label4.Text = "Ürün Kategorisi: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(428, 53);
            label5.Name = "label5";
            label5.Size = new Size(95, 20);
            label5.TabIndex = 14;
            label5.Text = "Ürün Arama: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(428, 139);
            label6.Name = "label6";
            label6.Size = new Size(120, 20);
            label6.TabIndex = 15;
            label6.Text = "Ürünün Durumu: ";
            // 
            // ListeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 192);
            ClientSize = new Size(1803, 777);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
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
            Load += ListeForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvListe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void txtKategori_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ListeForm_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void nudAdet_ValueChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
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
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}