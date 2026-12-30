namespace MarketAlisverisButce.UI
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            btnCuzdan = new Button();
            btnListe = new Button();
            btnHarcama = new Button();
            btnBildirimTest = new Button();
            notifyIcon1 = new NotifyIcon(components);
            timer1 = new System.Windows.Forms.Timer(components);
            lblOzet = new Label();
            SuspendLayout();
            // 
            // btnCuzdan
            // 
            btnCuzdan.BackColor = SystemColors.ActiveBorder;
            btnCuzdan.Location = new Point(60, 12);
            btnCuzdan.Name = "btnCuzdan";
            btnCuzdan.Size = new Size(286, 113);
            btnCuzdan.TabIndex = 0;
            btnCuzdan.Text = "Cüzdan";
            btnCuzdan.UseVisualStyleBackColor = false;
            btnCuzdan.Click += btnCuzdan_Click;
            // 
            // btnListe
            // 
            btnListe.BackColor = SystemColors.ActiveBorder;
            btnListe.Location = new Point(423, 12);
            btnListe.Name = "btnListe";
            btnListe.Size = new Size(280, 113);
            btnListe.TabIndex = 1;
            btnListe.Text = "Alışveriş Listesi";
            btnListe.UseVisualStyleBackColor = false;
            btnListe.Click += btnListe_Click;
            // 
            // btnHarcama
            // 
            btnHarcama.BackColor = SystemColors.ActiveBorder;
            btnHarcama.Location = new Point(798, 12);
            btnHarcama.Name = "btnHarcama";
            btnHarcama.Size = new Size(270, 113);
            btnHarcama.TabIndex = 2;
            btnHarcama.Text = "Harcama";
            btnHarcama.UseVisualStyleBackColor = false;
            btnHarcama.Click += btnHarcama_Click;
            // 
            // btnBildirimTest
            // 
            btnBildirimTest.BackColor = Color.LightCoral;
            btnBildirimTest.Location = new Point(1178, 12);
            btnBildirimTest.Name = "btnBildirimTest";
            btnBildirimTest.Size = new Size(243, 113);
            btnBildirimTest.TabIndex = 3;
            btnBildirimTest.Text = "Bildirim Testi";
            btnBildirimTest.UseVisualStyleBackColor = false;
            btnBildirimTest.Click += btnBildirimTest_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // timer1
            // 
            timer1.Interval = 60000;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(677, 326);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(50, 20);
            lblOzet.TabIndex = 4;
            lblOzet.Text = "label1";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1513, 696);
            Controls.Add(lblOzet);
            Controls.Add(btnBildirimTest);
            Controls.Add(btnHarcama);
            Controls.Add(btnListe);
            Controls.Add(btnCuzdan);
            Name = "AnaForm";
            Text = "AnaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCuzdan;
        private Button btnListe;
        private Button btnHarcama;
        private Button btnBildirimTest;
        private NotifyIcon notifyIcon1;
        private System.Windows.Forms.Timer timer1;
        private Label lblOzet;
    }
}