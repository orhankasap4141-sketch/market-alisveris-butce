# Kullanım Senaryoları

Her senaryoya başlangıç verisi, adımlar, beklenen sonuç ve gerçekleşen sonuç yazılır.

---

## Senaryo 1 — Başarılı: Aylık bütçe tanımlama (Esin)

*Başlangıç:  Bu ay için cüzdan kaydı yok.
*Adımlar:  Cüzdan ekranı açılır, 5000 yazılır, Kaydet'e basılır.
*Beklenen:  Kayıt oluşur, kalan bütçe 5000,00 TL görünür.
*Gerçekleşen:  Kayıt oluştu, kalan bütçe 5000,00 TL olarak göründü. Beklenen sonuç gerçekleşti.


---

## Senaryo 2 — Hatalı: Sıfır bütçe girme (Esin)

*Başlangıç:  Bu ay için cüzdan kaydı yok.
*Adımlar:  Cüzdan ekranında 0 yazılır, Kaydet'e basılır.
*Beklenen: İşlem reddedilir, veritabanına kayıt düşmez.
*Gerçekleşen:  "Geçerli bir tutar girin." uyarısı çıktı, veritabanına kayıt düşmedi. Beklenen sonuç gerçekleşti.


---

## Senaryo 3 — Başarılı: Listeye ürün ekleme (Orhan)

*Başlangıç: Alışveriş listesi boş.
*Adımlar: Ad = "Süt", Fiyat = 35, Adet = 2 girilir, Ekle'ye basılır.
*Beklenen: Ürün listeye eklenir ve tabloda görünür.
*Gerçekleşen: "Süt" ürünü tabloda göründü, ListeUrunu tablosuna yazıldı. Beklenen sonuç gerçekleşti.


---

## Senaryo 4 — Hatalı: Boş isimle ürün ekleme (Orhan)

*Başlangıç: Alışveriş listesi boş.
*Adımlar: Ad alanı boş bırakılır, Fiyat = 20 girilir, Ekle'ye basılır.
*Beklenen: İşlem reddedilir, veritabanına kayıt düşmez.
*Gerçekleşen: "Geçerli bir ürün adı girin." uyarısı göründü, veritabanına kayıt düşmedi. Beklenen sonuç gerçekleşti.


---

## Senaryo 5 — Başarılı: Harcama kaydı ve bakiyeden düşme (Ayça)

*Başlangıç: Cüzdanda 2000 TL var, listede "Süt" bekliyor.
*Adımlar: Listeden "Süt" seçilir, tutar 35 girilir, kaydedilir.
*Beklenen: Harcama kaydedilir, ürün "alındı" olur, kalan 1965,00 TL'ye düşer.
*Gerçekleşen: Harcama kaydedildi, "Süt" ürünü alındı olarak işaretlendi, kalan bütçe 1965,00 TL'ye düştü. Beklenen sonuç gerçekleşti.


---

## Senaryo 6 — Hatalı: Kalan bütçeyi aşan harcama (Ayça)

*Başlangıç: Kalan bütçe 1965,00 TL.
*Adımlar: Tutar 5000 girilir, kaydedilmeye çalışılır.
*Beklenen: İşlem reddedilir, kalan tutar değişmez.
*Gerçekleşen: "Bütçe yetersiz. Kalan: 1965,00 TL" uyarısı çıktı, kayıt eklenmedi. Beklenen sonuç gerçekleşti.


---

## Senaryo 7 — Başarılı: Harcama yokken günlük bildirim (Kardelen)

*Başlangıç: Bütçe tanımlı, bugün harcama yok.
*Adımlar: Ana ekranda "Bildirim testi"ne basılır.
*Beklenen: Kalan tutarı yazan bildirim görünür.
*Gerçekleşen: Kalan bütçe yazıldı. Beklenen sonuç gerçekleşti.


---

## Senaryo 8 — Hatalı: Harcama varken bütçeyi düşürmek (Kardelen)

*Başlangıç: Bütçe 2000 TL, harcanan 35 TL.
*Adımlar: Cüzdan ekranında bütçe 20 yapılmaya çalışılır.
*Beklenen: İşlem reddedilir, kalan tutar değişmez.
*Gerçekleşen: İşlem reddedildi, kalan tutar değişmedi. Beklenen sonuç gerçekleşti.

