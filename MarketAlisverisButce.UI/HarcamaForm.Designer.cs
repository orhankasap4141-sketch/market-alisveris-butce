namespace MarketAlisverisButce.UI
{
    partial class HarcamaForm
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
            btnHarcamaYap = new Button();
            cmbUrun = new ComboBox();
            txtUrunAdi = new TextBox();
            txtTutar = new TextBox();
            dtpBas = new DateTimePicker();
            dtpBit = new DateTimePicker();
            txtArama = new TextBox();
            dgvHarcamalar = new DataGridView();
            lblKalan = new Label();
            lblTutar = new Label();
            lblUrun = new Label();
            lblUrunAdi = new Label();
            lblBaslangic = new Label();
            lblBitis = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHarcamalar).BeginInit();
            SuspendLayout();
            // 
            // btnHarcamaYap
            // 
            btnHarcamaYap.Location = new Point(150, 242);
            btnHarcamaYap.Name = "btnHarcamaYap";
            btnHarcamaYap.Size = new Size(250, 34);
            btnHarcamaYap.TabIndex = 0;
            btnHarcamaYap.Text = "HarcamaYap";
            btnHarcamaYap.UseVisualStyleBackColor = true;
            btnHarcamaYap.Click += btnHarcamaYap_Click_1;
            // 
            // cmbUrun
            // 
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(150, 17);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(250, 28);
            cmbUrun.TabIndex = 1;
            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged_1;
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(150, 97);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(250, 27);
            txtUrunAdi.TabIndex = 2;
            txtUrunAdi.TextChanged += txtUrunAdi_TextChanged;
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(150, 163);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(250, 27);
            txtTutar.TabIndex = 3;
            txtTutar.TextChanged += txtTutar_TextChanged;
            // 
            // dtpBas
            // 
            dtpBas.Location = new Point(150, 334);
            dtpBas.Name = "dtpBas";
            dtpBas.Size = new Size(250, 27);
            dtpBas.TabIndex = 4;
            dtpBas.ValueChanged += dtpBas_ValueChanged;
            // 
            // dtpBit
            // 
            dtpBit.Location = new Point(150, 443);
            dtpBit.Name = "dtpBit";
            dtpBit.Size = new Size(250, 27);
            dtpBit.TabIndex = 5;
            dtpBit.ValueChanged += dtpBit_ValueChanged;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(150, 570);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(250, 27);
            txtArama.TabIndex = 6;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // dgvHarcamalar
            // 
            dgvHarcamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHarcamalar.Location = new Point(857, 20);
            dgvHarcamalar.Name = "dgvHarcamalar";
            dgvHarcamalar.RowHeadersWidth = 51;
            dgvHarcamalar.Size = new Size(889, 700);
            dgvHarcamalar.TabIndex = 7;
            // 
            // lblKalan
            // 
            lblKalan.AutoSize = true;
            lblKalan.Location = new Point(251, 642);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new Size(50, 20);
            lblKalan.TabIndex = 8;
            lblKalan.Text = "label1";
            lblKalan.Click += lblKalan_Click;
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(624, 20);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(50, 20);
            lblTutar.TabIndex = 9;
            lblTutar.Text = "label1";
            // 
            // lblUrun
            // 
            lblUrun.AutoSize = true;
            lblUrun.Location = new Point(624, 195);
            lblUrun.Name = "lblUrun";
            lblUrun.Size = new Size(50, 20);
            lblUrun.TabIndex = 10;
            lblUrun.Text = "label1";
            lblUrun.Click += lblUrun_Click;
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(624, 363);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(50, 20);
            lblUrunAdi.TabIndex = 11;
            lblUrunAdi.Text = "label1";
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(624, 532);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(50, 20);
            lblBaslangic.TabIndex = 12;
            lblBaslangic.Text = "label1";
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(624, 686);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(50, 20);
            lblBitis.TabIndex = 13;
            lblBitis.Text = "label1";
            // 
            // HarcamaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1778, 745);
            Controls.Add(lblBitis);
            Controls.Add(lblBaslangic);
            Controls.Add(lblUrunAdi);
            Controls.Add(lblUrun);
            Controls.Add(lblTutar);
            Controls.Add(lblKalan);
            Controls.Add(dgvHarcamalar);
            Controls.Add(txtArama);
            Controls.Add(dtpBit);
            Controls.Add(dtpBas);
            Controls.Add(txtTutar);
            Controls.Add(txtUrunAdi);
            Controls.Add(cmbUrun);
            Controls.Add(btnHarcamaYap);
            Name = "HarcamaForm";
            Text = "HarcamaForm";
            Load += HarcamaForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHarcamalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHarcamaYap;
        private ComboBox cmbUrun;
        private TextBox txtUrunAdi;
        private TextBox txtTutar;
        private DateTimePicker dtpBas;
        private DateTimePicker dtpBit;
        private TextBox txtArama;
        private DataGridView dgvHarcamalar;
        private Label lblKalan;
        private Label lblTutar;
        private Label lblUrun;
        private Label lblUrunAdi;
        private Label lblBaslangic;
        private Label lblBitis;
    }
}