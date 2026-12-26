-- Kurulum betigi: market alisveris listesi ve butce sistemi
-- Calistirmadan once sema adini kendi numaranizla degistirin.

USE db_132530013;

CREATE TABLE Cuzdan (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Yil INT NOT NULL,
  Ay INT NOT NULL,
  ToplamButce DECIMAL(10,2) NOT NULL,
  UNIQUE KEY uq_cuzdan_ay (Yil, Ay)
);

CREATE TABLE ListeUrunu (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Ad VARCHAR(100) NOT NULL,
  Fiyat DECIMAL(10,2) NOT NULL,
  Adet INT NOT NULL,
  Kategori VARCHAR(50) NULL,
  AlindiMi TINYINT(1) NOT NULL DEFAULT 0,
  Aktif TINYINT(1) NOT NULL DEFAULT 1
);

CREATE TABLE Harcama (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  CuzdanId INT NOT NULL,
  ListeUrunuId INT NULL,
  UrunAdi VARCHAR(100) NOT NULL,
  Tutar DECIMAL(10,2) NOT NULL,
  Tarih DATETIME NOT NULL,
  FOREIGN KEY (CuzdanId) REFERENCES Cuzdan(Id),
  FOREIGN KEY (ListeUrunuId) REFERENCES ListeUrunu(Id)
);
