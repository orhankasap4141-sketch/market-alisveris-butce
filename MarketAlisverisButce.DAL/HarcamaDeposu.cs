using System;
using System.Collections.Generic;
using MarketAlisverisButce.Entities;
using MySqlConnector;

namespace MarketAlisverisButce.DAL
{
    public interface IHarcamaDeposu
    {
        void Ekle(Harcama h);
        List<Harcama> Listele(DateTime? baslangic, DateTime? bitis, string? arama);
        bool BugunVarMi();
    }

    public class HarcamaDeposu : IHarcamaDeposu
    {
        public void Ekle(Harcama h)
        {
            using var c = VeriTabani.BaglantiAc();
            using var tr = c.BeginTransaction();

            try
            {
                using var cmd = new MySqlCommand(
                    @"INSERT INTO Harcama (CuzdanId, ListeUrunuId, UrunAdi, Tutar, Tarih)
                      VALUES (@c, @l, @u, @t, @d)", c, tr);

                cmd.Parameters.AddWithValue("@c", h.CuzdanId);
                cmd.Parameters.AddWithValue("@l", h.ListeUrunuId.HasValue ? (object)h.ListeUrunuId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@u", h.UrunAdi);
                cmd.Parameters.AddWithValue("@t", h.Tutar);
                cmd.Parameters.AddWithValue("@d", h.Tarih);
                cmd.ExecuteNonQuery();

                // Listedeki ürün alındıysa durumunu da güncelle.
                // Aynı işlem içinde olduğu için biri başarısız olursa ikisi de geri alınır.
                if (h.ListeUrunuId.HasValue)
                {
                    using var up = new MySqlCommand(
                        "UPDATE ListeUrunu SET AlindiMi = 1 WHERE Id = @id AND AlindiMi = 0", c, tr);
                    up.Parameters.AddWithValue("@id", h.ListeUrunuId.Value);

                    if (up.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Bu ürün zaten alınmış.");
                }

                tr.Commit();
            }
            catch
            {
                tr.Rollback();
                throw;
            }
        }

        public List<Harcama> Listele(DateTime? baslangic, DateTime? bitis, string? arama)
        {
            var liste = new List<Harcama>();

            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                @"SELECT * FROM Harcama
                  WHERE (@b IS NULL OR Tarih >= @b)
                    AND (@s IS NULL OR Tarih < DATE_ADD(@s, INTERVAL 1 DAY))
                    AND (@a IS NULL OR UrunAdi LIKE CONCAT('%', @a, '%'))
                  ORDER BY Tarih DESC", c);

            cmd.Parameters.AddWithValue("@b", baslangic.HasValue ? (object)baslangic.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@s", bitis.HasValue ? (object)bitis.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@a", string.IsNullOrWhiteSpace(arama) ? (object)DBNull.Value : arama.Trim());

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new Harcama(
                    r.GetInt32("Id"),
                    r.GetInt32("CuzdanId"),
                    r.IsDBNull(r.GetOrdinal("ListeUrunuId")) ? null : r.GetInt32("ListeUrunuId"),
                    r.GetString("UrunAdi"),
                    r.GetDecimal("Tutar"),
                    r.GetDateTime("Tarih")));
            }

            return liste;
        }

        public bool BugunVarMi()
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM Harcama WHERE DATE(Tarih) = CURDATE()", c);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
