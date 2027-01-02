using MarketAlisverisButce.BLL;
using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MarketAlisverisButce.UI
{
    public partial class ListeForm : Form
    {

        private readonly ListeUrunuServisi _servis = new ListeUrunuServisi(new ListeUrunuDeposu());

        public ListeForm()
        {
            InitializeComponent();
            cmbDurum.Items.AddRange(new object[] { "Tümü", "Bekleyenler", "Alınanlar" });
            cmbDurum.SelectedIndex = 0;
            Yenile();
        }

        private void Yenile()
        {
            bool? alindiMi = cmbDurum.SelectedIndex switch
            {
                1 => false,
                2 => true,
                _ => null
            };
            dgvListe.DataSource = _servis.Listele(txtArama.Text, alindiMi);
        }

        private bool FiyatOku(out decimal fiyat)
        {
            if (decimal.TryParse(txtFiyat.Text, out fiyat) && fiyat >= 0)
                return true;
            MessageBox.Show("Fiyat geçerli bir sayı olmalı.");
            return false;
        }

        private void Goster(IslemSonucu sonuc)
        {
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");
            if (sonuc.Basarili)
                Yenile();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FiyatOku(out var fiyat)) return;
            Goster(_servis.Ekle(txtAd.Text, fiyat, (int)nudAdet.Value, txtKategori.Text));
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow?.DataBoundItem is not ListeUrunu secili)
            {
                MessageBox.Show("Önce listeden bir ürün seçin.");
                return;
            }
            if (!FiyatOku(out var fiyat)) return;
            Goster(_servis.Guncelle(secili.Id, txtAd.Text, fiyat, (int)nudAdet.Value));
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvListe.CurrentRow?.DataBoundItem is not ListeUrunu secili)
            {
                MessageBox.Show("Önce listeden bir ürün seçin.");
                return;
            }
            Goster(_servis.Sil(secili.Id));
        }

        private void txtArama_TextChanged(object sender, EventArgs e) => Yenile();
        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e) => Yenile();

        private void nudAdet_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ListeForm_Load(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtKategori_TextChanged(object sender, EventArgs e)
        {

        }
    }

}

