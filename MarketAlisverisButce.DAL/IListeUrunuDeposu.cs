using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.DAL
{
    public interface IListeUrunuDeposu
    {
        void Ekle(string ad, decimal fiyat, int adet, string? kategori);
        ListeUrunu? Getir(int id);
        List<ListeUrunu> Listele(string? arama, bool? alindiMi);
        void Guncelle(ListeUrunu urun);
        void PasifeAl(int id);
    }
}
