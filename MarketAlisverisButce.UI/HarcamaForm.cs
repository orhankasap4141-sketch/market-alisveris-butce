using System;
using System.Windows.Forms;
using MarketAlisverisButce.BLL;
using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;

namespace MarketAlisverisButce.UI
{
    public partial class HarcamaForm : Form
    {
        private readonly CuzdanServisi _cuzdan = new CuzdanServisi(new CuzdanDeposu());
        private readonly HarcamaServisi _servis;
        private readonly ListeUrunuServisi _urunServisi = new ListeUrunuServisi(new ListeUrunuDeposu());

        public HarcamaForm()
        {
            InitializeComponent();
            _servis = new HarcamaServisi(new HarcamaDeposu(), new ListeUrunuDeposu(), _cuzdan);
            UrunleriYukle();
            Yenile();
        }

        private void UrunleriYukle()
        {
            var bekleyenler = _urunServisi.Listele(null, false);
            bekleyenler.Insert(0, new ListeUrunu(0, "(Listede yok)", 0, 1));
            cmbUrun.DataSource = bekleyenler;
            cmbUrun.DisplayMember = "Ad";
        }

        private void Yenile()
        {
            dgvHarcamalar.DataSource = _servis.Listele(dtpBas.Value, dtpBit.Value, txtArama.Text);
            lblKalan.Text = $"Kalan bütçe: {_cuzdan.KalanButce():N2} TL";
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem is ListeUrunu u && u.Id != 0)
                txtUrunAdi.Text = u.Ad;
        }

        private void btnHarcamaYap_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTutar.Text, out var tutar))
            {
                MessageBox.Show("Tutar sayı olmalı.");
                return;
            }

            int? urunId = cmbUrun.SelectedItem is ListeUrunu u && u.Id != 0 ? u.Id : null;
            var sonuc = _servis.HarcamaYap(txtUrunAdi.Text, tutar, urunId);

            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");
            if (sonuc.Basarili)
            {
                UrunleriYukle();
                Yenile();
            }
        }

        private void Filtre_Changed(object sender, EventArgs e) => Yenile();

        private void dgvHarcamalar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void HarcamaForm_Load(object sender, EventArgs e)
        {

        }
    }
}
