using System;
using System.Windows.Forms;
using MarketAlisverisButce.BLL;
using MarketAlisverisButce.DAL;

namespace MarketAlisverisButce.UI
{
    public partial class CuzdanForm : Form
    {
        private readonly CuzdanServisi _servis = new CuzdanServisi(new CuzdanDeposu());

        public CuzdanForm()
        {
            InitializeComponent();
            Goster();
        }

        private void Goster()
        {
            var c = _servis.AktifCuzdan();
            lblBilgi.Text = c == null
                ? "Bu ay market alışverişi için ne kadar bütçe ayırdın?"
                : $"Bütçe: {c.ToplamButce:N2} TL | Harcanan: {_servis.ToplamHarcama():N2} TL | Kalan: {_servis.KalanButce():N2} TL";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtButce.Text, out var butce))
            {
                MessageBox.Show("Geçerli bir tutar girin.");
                return;
            }

            var sonuc = _servis.ButceBelirle(butce);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");
            Goster();
        }

        private void txtButce_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

