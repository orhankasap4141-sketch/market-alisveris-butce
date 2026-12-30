using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.DAL
{
    public interface IHarcamaDeposu
    {
        void Ekle(Harcama h);
        List<Harcama> Listele(DateTime? baslangic, DateTime? bitis, string? arama);
        bool BugunVarMi();
    }
}
