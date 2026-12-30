using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.Entities
{
    
    
        public class Harcama
        {
            public int Id { get; private set; }
            public int CuzdanId { get; private set; }
            public int? ListeUrunuId { get; private set; }
            public string UrunAdi { get; private set; }
            public decimal Tutar { get; private set; }
            public DateTime Tarih { get; private set; }

            public Harcama(int id, int cuzdanId, int? listeUrunuId, string urunAdi, decimal tutar, DateTime tarih)
            {
                if (string.IsNullOrWhiteSpace(urunAdi))
                    throw new ArgumentException("Ürün adı boş olamaz.");
                if (tutar <= 0)
                    throw new ArgumentException("Tutar sıfırdan büyük olmalı.");

                Id = id;
                CuzdanId = cuzdanId;
                ListeUrunuId = listeUrunuId;
                UrunAdi = urunAdi.Trim();
                Tutar = tutar;
                Tarih = tarih;
            }
        }
    

}
