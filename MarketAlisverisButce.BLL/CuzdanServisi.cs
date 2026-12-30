using System;
using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;

namespace MarketAlisverisButce.BLL
{
    public class CuzdanServisi
    {
        private readonly ICuzdanDeposu _depo;

        public CuzdanServisi(ICuzdanDeposu depo)
        {
            _depo = depo;
        }

        public Cuzdan? AktifCuzdan()
        {
            return _depo.AyIcinGetir(DateTime.Today.Year, DateTime.Today.Month);
        }

        public decimal ToplamHarcama()
        {
            var c = AktifCuzdan();
            return c == null ? 0 : _depo.ToplamHarcama(c.Id);
        }

        // Kalan para saklanmaz, her seferinde hesaplanır.
        // Böylece ekran ile veritabanı hiçbir zaman tutarsız kalmaz.
        public decimal KalanButce()
        {
            var c = AktifCuzdan();
            return c == null ? 0 : c.ToplamButce - _depo.ToplamHarcama(c.Id);
        }

        public IslemSonucu ButceBelirle(decimal butce)
        {
            try
            {
                var mevcut = AktifCuzdan();
                if (mevcut == null)
                {
                    new Cuzdan(0, DateTime.Today.Year, DateTime.Today.Month, butce);
                    _depo.Ekle(DateTime.Today.Year, DateTime.Today.Month, butce);
                    return IslemSonucu.Ok("Bu ayın bütçesi kaydedildi.");
                }

                mevcut.ButceAyarla(butce, _depo.ToplamHarcama(mevcut.Id));
                _depo.ButceGuncelle(mevcut.Id, butce);
                return IslemSonucu.Ok("Bütçe güncellendi.");
            }
            catch (ArgumentException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }
        }
    }
}
