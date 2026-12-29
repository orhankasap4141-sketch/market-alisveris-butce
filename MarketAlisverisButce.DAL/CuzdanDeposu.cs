using System;
using MarketAlisverisButce.Entities;
using MySqlConnector;

namespace MarketAlisverisButce.DAL
{
    public interface ICuzdanDeposu
    {
        Cuzdan? AyIcinGetir(int yil, int ay);
        void Ekle(int yil, int ay, decimal butce);
        void ButceGuncelle(int id, decimal butce);
        decimal ToplamHarcama(int cuzdanId);
    }

    public class CuzdanDeposu : ICuzdanDeposu
    {
        public Cuzdan? AyIcinGetir(int yil, int ay)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "SELECT * FROM Cuzdan WHERE Yil = @y AND Ay = @a", c);
            cmd.Parameters.AddWithValue("@y", yil);
            cmd.Parameters.AddWithValue("@a", ay);

            using var r = cmd.ExecuteReader();
            return r.Read()
                ? new Cuzdan(r.GetInt32("Id"), r.GetInt32("Yil"), r.GetInt32("Ay"), r.GetDecimal("ToplamButce"))
                : null;
        }

        public void Ekle(int yil, int ay, decimal butce)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "INSERT INTO Cuzdan (Yil, Ay, ToplamButce) VALUES (@y, @a, @b)", c);
            cmd.Parameters.AddWithValue("@y", yil);
            cmd.Parameters.AddWithValue("@a", ay);
            cmd.Parameters.AddWithValue("@b", butce);
            cmd.ExecuteNonQuery();
        }

        public void ButceGuncelle(int id, decimal butce)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "UPDATE Cuzdan SET ToplamButce = @b WHERE Id = @id", c);
            cmd.Parameters.AddWithValue("@b", butce);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public decimal ToplamHarcama(int cuzdanId)
        {
            using var c = VeriTabani.BaglantiAc();
            using var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(Tutar), 0) FROM Harcama WHERE CuzdanId = @id", c);
            cmd.Parameters.AddWithValue("@id", cuzdanId);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
