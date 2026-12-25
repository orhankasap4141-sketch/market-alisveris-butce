using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.BLL
{

    using System;

    namespace MarketAlisverisButce.BLL
    {
        public abstract class GunlukMesaj
        {
            public abstract string Baslik { get; }
            public abstract string Metin(decimal kalanButce);
        }

        public class AlisverisYapilmadiMesaji : GunlukMesaj
        {
            public override string Baslik => "Bugün alışveriş yaptın mı?";

            public override string Metin(decimal kalanButce) =>
                $"Bütçenden {kalanButce:N2} TL harcanabilir para kaldı.";
        }

        public class AlisverisYapildiMesaji : GunlukMesaj
        {
            public override string Baslik => "Bugünkü alışverişin kaydedildi";

            public override string Metin(decimal kalanButce) =>
                $"Bütçenden {kalanButce:N2} TL harcanabilir para kaldı. Harcamaya dikkat!";
        }
    }




}
