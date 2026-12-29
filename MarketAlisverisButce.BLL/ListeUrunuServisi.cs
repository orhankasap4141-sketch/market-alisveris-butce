using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.BLL
{
    public class ListeUrunuServisi
    {
        private readonly IListeUrunuDeposu _depo;

        public ListeUrunuServisi(IListeUrunuDeposu depo)
        {

        }
            _depo = depo;
        }

        public IslemSonucu Ekle(string ad, decimal fiyat, int adet, string? kategori)
        {
            try
            {
                new ListeUrunu(0, ad, fiyat, adet, kategori); // doğrulama entity içinde
                _depo.Ekle(ad.Trim(), fiyat, adet, kategori);
                return IslemSonucu.Ok("Ürün listeye eklendi.");
            }
            catch (ArgumentException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }
        }

        public IslemSonucu Guncelle(int id, string ad, decimal fiyat, int adet)
        {
            var urun = _depo.Getir(id);
            if (urun == null)
                return IslemSonucu.Hata("Ürün bulunamadı.");

            iiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiişşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşşş
            try
            {
                urun.Guncelle(ad, fiyat, adet);
            }
            catch (ArgumentException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }

            _depo.Guncelle(urun);
            return IslemSonucu.Ok("Ürün güncellendi.");
        }

        public IslemSonucu Sil(int id)
        {
            _depo.PasifeAl(id);
            return IslemSonucu.Ok("Ürün listeden kaldırıldı.");
        }

        public List<ListeUrunu> Listele(string? arama, bool? alindiMi)
        {
            return _depo.Listele(arama, alindiMi);
        }
    }
}
