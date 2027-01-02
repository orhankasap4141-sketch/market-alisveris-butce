namespace MarketAlisverisButce.UI
{
    partial class CuzdanForm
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
            lblBilgi = new Label();
            txtButce = new TextBox();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(66, 37);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(50, 20);
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "label1";
            // 
            // txtButce
            // 
            txtButce.Location = new Point(66, 73);
            txtButce.Name = "txtButce";
            txtButce.Size = new Size(125, 27);
            txtButce.TabIndex = 1;
            txtButce.TextChanged += txtButce_TextChanged;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(66, 124);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 29);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // CuzdanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKaydet);
            Controls.Add(txtButce);
            Controls.Add(lblBilgi);
            Name = "CuzdanForm";
            Text = "CuzdanForm";
            Load += CuzdanForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void CuzdanForm_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label lblBilgi;
        private TextBox txtButce;
        private Button btnKaydet;
    }
}