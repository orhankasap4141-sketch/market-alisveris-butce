using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.BLL
{
    public class HarcamaServisi
    {
        private readonly IHarcamaDeposu _depo;
        private readonly IListeUrunuDeposu _urunler;
        private readonly CuzdanServisi _cuzdan;

        public HarcamaServisi(IHarcamaDeposu depo, IListeUrunuDeposu urunler, CuzdanServisi cuzdan)
        {
            _depo = depo;
            _urunler = urunler;
            _cuzdan = cuzdan;
        }

        // İş kuralı: harcama, kalan bütçeyi aşamaz.
        public IslemSonucu HarcamaYap(string urunAdi, decimal tutar, int? listeUrunuId)
        {
            var cuzdan = _cuzdan.AktifCuzdan();
            if (cuzdan == null)
                return IslemSonucu.Hata("Önce bu ay için bütçe tanımlayın.");

            var kalan = _cuzdan.KalanButce();
            if (tutar > kalan)
                return IslemSonucu.Hata($"Bütçe yetersiz. Kalan: {kalan:N2} TL");

            if (listeUrunuId.HasValue)
            {
                var urun = _urunler.Getir(listeUrunuId.Value);
                if (urun == null)
                    return IslemSonucu.Hata("Ürün bulunamadı.");

                try
                {
                    urun.AlindiYap();   // kural entity içinde
                }
                catch (InvalidOperationException ex)
                {
                    return IslemSonucu.Hata(ex.Message);
                }
            }

            try
            {
                _depo.Ekle(new Harcama(0, cuzdan.Id, listeUrunuId, urunAdi, tutar, DateTime.Now));
                return IslemSonucu.Ok($"Harcama kaydedildi. Kalan bütçe: {_cuzdan.KalanButce():N2} TL");
            }
            catch (ArgumentException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }
            catch (Exception ex)
            {
                return IslemSonucu.Hata("Kayıt başarısız: " + ex.Message);
            }
        }

        public List<Harcama> Listele(DateTime? bas, DateTime? bit, string? arama)
        {
            return _depo.Listele(bas, bit, arama);
        }
    }
}


