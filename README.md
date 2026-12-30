# market alışveriş listesi ve bütçe sistemi

Amaç: Market alışverişi yapan kullanıcının aylık bütçesini tanımlayıp harcamasını takip etmesini sağlayan bir masaüstü uygulaması geliştiriyoruz. Kullanıcı aylık market alışverişine ayırmak istediği bütçeyi girer, aldığı ürünü ve tutarı kaydeder, tutar cüzdandan düşer ve kalan para görünür. Uygulama alışveriş listesini de takip eder ve her gün "Bugün alışveriş yaptın mı? Bütçenden şu kadar harcanabilir para kaldı" bildirimini gönderir.

Grup Üyeleri: 
1- Muhammed Orhan Kasap (grup sözcüsü) (132530002)
2- Esin Tilkici (132530013)
3- Ayça Arslan (132530032)
4- Kardelen Tekin (132530029)

Kullanılan teknolojiler: C#, .NET, Windows Forms, MySQL

Depo Bağlantısı: 
https://github.com/orhankasap4141-sketch/market-alisveris-butce.git

Pano Bağlantısı: 
https://github.com/users/orhankasap4141-sketch/projects/2/views/2

Kısa Kullanım:
Uygulamayı ilk açtığınızda bu ay için market bütçenizi girmenizi ister. Bütçeyi kaydettikten sonra ana ekranınızda kalan tutarınız görünür. Alışveriş listesi ekranından ürün ekleyip listenizi takip edebilirsiniz. Harcama ekranından aldığınız ürünü ve tutarını girersiniz; tutar cüzdanınızdan düşülür ve kalan paranız güncellenir. Uygulama günde bir kez size "Bugün alışveriş yaptın mı? Bütçenden şu kadar harcanabilir para kaldı" bildirimi gönderir.

Sürümler:
Bu bölüm, projenin geliştirme sürecinde yapılan teslimleri ve her sürümde eklenen işleri gösterir.
Sürüm  Tarih    	 Yapılan iş	                                                                    Katkıda bulunanlar	 PR
v0.1	 22.12.2026  DAL, BLL, Entities ve UI projeleri eklendi — proje iskeleti kuruldu. 	        Orhan	               #1
v0.2	 25.12.2026  Alışveriş listesi ekranları ve katmanları eklendi	                            Orhan	               #9
v0.3	 25.12.2026  Özellik 5 bildirimi eklendi	                                                  Kardelen	           #10
v0.4	 25.12.2026  HarcamaServisi.cs ve Harcama.cs eklendi	                                      Ayça	               #11
v0.5	 27.12.2026  Bildirim servisi ve ana form eklendi	                                          Kardelen	           #12
v0.6	 27.12.2026  Veritabanı bağlaması, cüzdan modülü ve yapılması eklendi	                      Esin	               #13
v0.7	 29.12.2026  HarcamaDeposu.cs ile HarcamaForm.cs eklendi	                                  Ayça	               #14
v0.8	 29.12.2026  Özellik 4 harcama kaydı eklendi	                                              Ayça	               #15
v0.9	 30.12.2026  GunlukMesaj namespace hatası düzeltildi	                                      Kardelen	           #16
v0.10	 30.12.2026  Harcama modülü arayüzü ve servis düzenlemesi	                                  Ayça	               #17
v0.11  30.12.2026  Özellik 2 alışveriş listesi güncellendi	                                      Orhan	               #18
v1.0	             Modüller birleştirildi, derleme hataları giderildi, test senaryoları çalıştırıldı	Orhan, Esin, Ayça, Kardelen	—

Kurulum
1. Gereksinimler
Visual Studio (Masaüstü geliştirme ve .NET iş yükü)
.NET 8 SDK
MySQL ve MySQL Workbench
Bu üçü kurulu olmadan proje açılmaz. Visual Studio derler, .NET SDK kodu çalıştırır, MySQL Server verileri tutar, Workbench ise veritabanını yönetmene yarar.

2. Depoyu indirme
git clone https://github.com/orhankasap4141-sketch/market-alisveris-butce.git
Bu komut projenin bütün dosyalarını bilgisayarına indirir. Git kurulu değilse önce onu kurmalısın.

3. Veritabanını oluşturma
MySQL Workbench'i aç, MarketAlisverisButce.DAL/kurulum.sql dosyasını açıp çalıştır. Betik veritabanını ve Cuzdan, ListeUrunu, Harcama tablolarını oluşturur.
kurulum.sql bir kez çalıştırılır. Veritabanı ortak sunucuda duruyorsa, kuran kişi dışındakilerin bu adımı tekrar yapmasına gerek yoktur; yalnızca bir sonraki adımdaki bağlantı ayarını kendi bilgisayarlarına girmeleri yeter.

## Örnek Ayar Dosyası

`MarketAlisverisButce.DAL` klasöründe iki ayar dosyası bulunur:

| Dosya | Depoya gider mi | İçeriği |
|---|---|---|
| `appsettings.example.json` | Evet | Boş şablon; yalnızca alanların biçimini gösterir |
| `appsettings.json` | Hayır (`.gitignore` içinde) | Gerçek bağlantı bilgileri; herkes kendi bilgisayarında tutar |

### Nasıl doldurulur

1. `appsettings.example.json` dosyasını kopyalayın.
2. Aynı klasöre `appsettings.json` adıyla yapıştırın.
3. İçindeki alanları kendi MySQL kurulumunuza göre doldurun:

```json
{
  "ConnectionStrings": {
    "MarketButce": "Server=172.21.54.250;Port=30606;Database=db_132530013;User=132530013;Password=SIFRENIZ;"
  }
}

