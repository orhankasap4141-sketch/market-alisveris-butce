using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.Entities
{
    public class ListeUrunu
    {
        public int Id { get; private set; }
        public string Ad { get; private set; }
        public decimal Fiyat { get; private set; }
        public int Adet { get; private set; }
        public bool AlindiMi { get; private set; }
        public string? Kategori { get; private set; }

        public decimal ToplamTutar => Fiyat * Adet;

        public ListeUrunu(int id, string ad, decimal fiyat, int adet = 1, string? kategori = null)
        {
            Id = id;
            AlindiMi = false;
            Kategori = kategori;
            Ad = ""; // Guncelle ile doğrulanarak atanır
            Guncelle(ad, fiyat, adet);
        }

        public void Guncelle(string ad, decimal fiyat, int adet)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Ürün adı boş olamaz.");
            if (fiyat < 0)
                throw new ArgumentException("Fiyat negatif olamaz.");
            if (adet <= 0)
                throw new ArgumentException("Adet sıfırdan büyük olmalı.");

            Ad = ad.Trim();
            Fiyat = fiyat;
            Adet = adet;
        }

        // İş kuralı: alınmış ürün ikinci kez alınamaz.
        public void AlindiYap()
        {
            if (AlindiMi)
                throw new InvalidOperationException("Bu ürün zaten alınmış.");
            AlindiMi = true;
        }
    }
}
