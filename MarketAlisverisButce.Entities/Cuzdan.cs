using System;

namespace MarketAlisverisButce.Entities
{
    public class Cuzdan
    {
        public int Id { get; private set; }
        public int Yil { get; private set; }
        public int Ay { get; private set; }
        public decimal ToplamButce { get; private set; }

        public Cuzdan(int id, int yil, int ay, decimal toplamButce)
        {
            Id = id;
            Yil = yil;
            Ay = ay;
            ButceAyarla(toplamButce, 0);
        }

        public void ButceAyarla(decimal yeniButce, decimal harcanan)
        {
            if (yeniButce <= 0)
                throw new ArgumentException("Bütçe sıfırdan büyük olmalı.");
            if (yeniButce < harcanan)
                throw new ArgumentException($"Bütçe, harcanan tutardan ({harcanan:N2} TL) küçük olamaz.");
            ToplamButce = yeniButce;
        }
    }
}
