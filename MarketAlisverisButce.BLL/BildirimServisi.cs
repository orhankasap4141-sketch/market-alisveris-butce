
using MarketAlisverisButce.DAL;
using MarketAlisverisButce.Entities;

namespace MarketAlisverisButce.BLL
{
    public class BildirimServisi
    {
        private readonly IHarcamaDeposu _harcamalar;
        private readonly CuzdanServisi _cuzdan;

        public BildirimServisi(IHarcamaDeposu harcamalar, CuzdanServisi cuzdan)
        {
            _harcamalar = harcamalar;
            _cuzdan = cuzdan;
        }

        public (string Baslik, string Metin) MesajHazirla()
        {
            if (_cuzdan.AktifCuzdan() == null)
                return ("Bütçe tanımlı değil", "Bu ay için market bütçeni girmeyi unutma.");

            GunlukMesaj mesaj = _harcamalar.BugunVarMi()
                ? new AlisverisYapildiMesaji()
                : new AlisverisYapilmadiMesaji();

            return (mesaj.Baslik, mesaj.Metin(_cuzdan.KalanButce()));
        }
    }
}
