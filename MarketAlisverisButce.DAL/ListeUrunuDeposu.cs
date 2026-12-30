using MySqlConnector;
using MarketAlisverisButce.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketAlisverisButce.DAL
{
    public class ListeUrunuDeposu : IListeUrunuDeposu
    {
        public void Ekle(string ad, decimal fiyat, int adet, string? kategori)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "INSERT INTO ListeUrunu (Ad, Fiyat, Adet, Kategori, AlindiMi, Aktif) " +
                "VALUES (@ad, @f, @a, @k, 0, 1)", c);

            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@f", fiyat);
            cmd.Parameters.AddWithValue("@a", adet);
            cmd.Parameters.AddWithValue("@k", (object?)kategori ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public ListeUrunu? Getir(int id)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "SELECT * FROM ListeUrunu WHERE Id = @id AND Aktif = 1", c);
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            return r.Read() ? Oku(r) : null;
        }

        public List<ListeUrunu> Listele(string? arama, bool? alindiMi)
        {
            var sonuc = new List<ListeUrunu>();

            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                @"SELECT * FROM ListeUrunu
                  WHERE Aktif = 1
                    AND (@arama IS NULL OR Ad LIKE CONCAT('%', @arama, '%'))
                    AND (@alindi IS NULL OR AlindiMi = @alindi)
                  ORDER BY Id DESC", c);

            cmd.Parameters.AddWithValue("@arama",
                string.IsNullOrWhiteSpace(arama) ? (object)DBNull.Value : arama.Trim());
            cmd.Parameters.AddWithValue("@alindi",
                alindiMi.HasValue ? (object)(alindiMi.Value ? 1 : 0) : DBNull.Value);

            using var r = cmd.ExecuteReader();
            while (r.Read())
                sonuc.Add(Oku(r));

            return sonuc;
        }

        public void Guncelle(ListeUrunu urun)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "UPDATE ListeUrunu SET Ad = @ad, Fiyat = @f, Adet = @a, AlindiMi = @alindi " +
                "WHERE Id = @id", c);

            cmd.Parameters.AddWithValue("@ad", urun.Ad);
            cmd.Parameters.AddWithValue("@f", urun.Fiyat);
            cmd.Parameters.AddWithValue("@a", urun.Adet);
            cmd.Parameters.AddWithValue("@alindi", urun.AlindiMi ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", urun.Id);

            cmd.ExecuteNonQuery();
        }

        public void PasifeAl(int id)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "UPDATE ListeUrunu SET Aktif = 0 WHERE Id = @id", c);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static ListeUrunu Oku(MySqlDataReader r)
        {
            return new ListeUrunu(
                r.GetInt32("Id"),
                r.GetString("Ad"),
                r.GetDecimal("Fiyat"),
                r.GetInt32("Adet"),
                r.IsDBNull(r.GetOrdinal("Kategori")) ? null : r.GetString("Kategori"));
        }
    }
}


