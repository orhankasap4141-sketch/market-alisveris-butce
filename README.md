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
