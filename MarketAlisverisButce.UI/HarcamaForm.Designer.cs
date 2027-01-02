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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblKalan = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHarcamalar).BeginInit();
            SuspendLayout();
            // 
            // btnHarcamaYap
            // 
            btnHarcamaYap.Location = new Point(150, 340);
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
            cmbUrun.Location = new Point(150, 67);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(250, 28);
            cmbUrun.TabIndex = 1;
            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged_1;
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(150, 171);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(250, 27);
            txtUrunAdi.TabIndex = 2;
            txtUrunAdi.TextChanged += txtUrunAdi_TextChanged;
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(150, 270);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(250, 27);
            txtTutar.TabIndex = 3;
            txtTutar.TextChanged += txtTutar_TextChanged;
            // 
            // dtpBas
            // 
            dtpBas.Location = new Point(150, 449);
            dtpBas.Name = "dtpBas";
            dtpBas.Size = new Size(250, 27);
            dtpBas.TabIndex = 4;
            dtpBas.ValueChanged += dtpBas_ValueChanged;
            // 
            // dtpBit
            // 
            dtpBit.Location = new Point(509, 449);
            dtpBit.Name = "dtpBit";
            dtpBit.Size = new Size(250, 27);
            dtpBit.TabIndex = 5;
            dtpBit.ValueChanged += dtpBit_ValueChanged;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(338, 581);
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(150, 33);
            label1.Name = "label1";
            label1.Size = new Size(134, 20);
            label1.TabIndex = 8;
            label1.Text = "Listendeki Ürünler: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(150, 137);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 9;
            label2.Text = "Ürün Adı:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(150, 237);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 10;
            label3.Text = "Tutar:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(150, 414);
            label4.Name = "label4";
            label4.Size = new Size(118, 20);
            label4.TabIndex = 11;
            label4.Text = "Başlangıç Tarihi: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(509, 414);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 12;
            label5.Text = "Bitiş Tarihi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(400, 549);
            label6.Name = "label6";
            label6.Size = new Size(95, 20);
            label6.TabIndex = 13;
            label6.Text = "Ürün Arama: ";
            // 
            // lblKalan
            // 
            lblKalan.AutoSize = true;
            lblKalan.Location = new Point(431, 643);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new Size(50, 20);
            lblKalan.TabIndex = 14;
            lblKalan.Text = "label7";
            // 
            // HarcamaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1778, 745);
            Controls.Add(lblKalan);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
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
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblKalan;
    }
}