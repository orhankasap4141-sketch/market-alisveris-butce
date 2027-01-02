using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace MarketAlisverisButce.DAL
{
    public static class VeriTabani
    {
        private static string? _cumle;

        private static string Cumle()
        {
            if (_cumle != null) return _cumle;

            var dalYolu = Path.GetDirectoryName(typeof(VeriTabani).Assembly.Location)!;
            var yol = Path.Combine(dalYolu, "appsettings.json");

            using var doc = JsonDocument.Parse(File.ReadAllText(yol));
            _cumle = doc.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("MarketButce")
                .GetString()!;
            return _cumle;
        }

        public static MySqlConnection BaglantiAc()
        {
            var c = new MySqlConnection(Cumle());
            c.Open();
            return c;
        }
    }
}

