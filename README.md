# Proje: UstaPlatform - Þehrin Uzmanlýk Platformu

Bu proje, **Nesne Yönelimli Programlama (NYP) ve Ýleri C#** dersi kapsamýnda geliþtirilmiþtir. Projenin temel amacý, Arcadia adlý kurgusal bir þehirdeki vatandaþlarýn uzmanlýk gerektiren taleplerini en uygun ustalarla eþleþtiren, dinamik fiyatlandýrma ve akýllý rota planlama yeteneklerine sahip, geniþletilebilir bir platform oluþturmaktýr.

## ?? Projenin Amacý ve Çözdüðü Problem

Arcadia þehrinde, belediyenin "Uzman Kayýt Sistemi"nin çökmesiyle ortaya çýkan karmaþayý çözmek hedeflenmiþtir. Vatandaþlarýn acil durumlarda güvenilir bir uzmana ulaþamamasý temel problemdir. **UstaPlatform**, bu probleme modern yazýlým mimarisi prensipleriyle çözüm getirir: Vatandaþ bir talep açtýðýnda, sistem doðru uzmaný bulur, dinamik olarak fiyat hesaplar ve iþi uzmanýn takvimine yerleþtirir.

## ? Ana Özellikler

- **Dinamik Fiyatlandýrma:** Fiyatlar, temel bir ücrete ek olarak sisteme dýþarýdan eklenebilen kurallara (`.dll` eklentileri) göre dinamik olarak hesaplanýr.
- **Akýllý Usta Eþleþtirme:** Gelen bir talep için en uygun uzman, mevcut iþ yükü gibi basit sezgisel yöntemler kullanýlarak sistem tarafýndan otomatik olarak atanýr.
- **Geniþletilebilir Eklenti Mimarisi (Plug-in):** Sistemin ana mantýðýna dokunmadan, yeni fiyatlandýrma kurallarý sadece yeni bir `.dll` dosyasý eklenerek sisteme dahil edilebilir.
- **SOLID Prensiplerine Uygun Tasarým:** Proje, Tek Sorumluluk, Açýk/Kapalý ve Baðýmlýlýklarýn Tersine Çevrilmesi gibi temel SOLID prensiplerine uygun olarak tasarlanmýþtýr.

## ?? Proje Yapýsý (Katmanlý ve Modüler Mimari)

Proje, sorumluluklarýn net bir þekilde ayrýlmasý prensibine uygun olarak çok projeli bir yapýdan oluþmaktadýr:

- **`UstaPlatform.Domain`**: Projenin kalbidir. `Usta`, `Vatandas`, `Talep` gibi temel iþ nesnelerini ve `MoneyFormatter`, `Guard` gibi yardýmcý sýnýflarý içerir.
- **`UstaPlatform.Infrastructure`**: Veri eriþim katmanýný soyutlar. `Repository` desenini uygulayan (`InMemoryUstaRepository`) ve verileri yöneten sýnýflarý barýndýrýr.
- **`UstaPlatform.Pricing`**: **Saf Sözleþme Kütüphanesi.** Bu proje, bir fiyat kuralýnýn ne olmasý gerektiðini tanýmlayan `IPricingRule` arayüzünü içerir. Ýçinde somut bir kural implementasyonu bulunmaz.
- **`UstaPlatform.OzelKurallar`**: **Baðýmsýz Eklenti Paketi.** `IPricingRule` arayüzünü uygulayan tüm somut kurallarý (`HaftasonuEkUcretiKurali`, `AcilServisUcretiKurali`) barýndýrýr. Bu projenin çýktýsý olan `.dll` dosyasý, sistemin ana eklentisidir.
- **`UstaPlatform.App`**: Uygulamanýn ana giriþ noktasýdýr. Konsol uygulamasý olarak geliþtirilmiþtir ve tüm akýþý simüle eder. `PricingEngine` ve `UstaEslestirici` gibi ana mantýk sýnýflarýný barýndýrýr.

## ?? Kurulum ve Çalýþtýrma

1.  Projeyi klonlayýn veya indirin.
2.  `UstaPlatform.sln` dosyasýný Visual Studio ile açýn.
3.  Solution'a sað týklayýp **Build Solution** seçeneði ile tüm projeleri derleyin.
4.  Derleme sonrasý, `UstaPlatform.OzelKurallar/bin/Debug/netX.X/` klasörü içinde oluþan **`UstaPlatform.OzelKurallar.dll`** dosyasýný kopyalayýn.
5.  `UstaPlatform.App/bin/Debug/netX.X/` klasörü içine gidin, **`Rules`** adýnda yeni bir klasör oluþturun.
6.  Kopyaladýðýnýz `.dll` dosyasýný bu `Rules` klasörünün içine yapýþtýrýn.
7.  `UstaPlatform.App` projesini baþlangýç projesi olarak ayarlayýn ve çalýþtýrýn (F5).

## ??? Mimari ve Tasarým Kararlarý

Projenin temelinde **SOLID** prensipleri ve esnek bir mimari oluþturma hedefi yatmaktadýr.

### SOLID Prensipleri Uygulamalarý

- **S - Tek Sorumluluk Prensibi (SRP):**
  - `UstaPlatform.Pricing` projesinin tek sorumluluðu, bir fiyat kuralýnýn sözleþmesini (`IPricingRule`) tanýmlamaktýr.
  - `UstaPlatform.OzelKurallar` projesinin tek sorumluluðu, bu sözleþmeyi uygulayan somut kurallar sunmaktýr.
  - `InMemoryUstaRepository` sýnýfýnýn tek sorumluluðu, usta verilerini bellekte yönetmektir.

- **O - Açýk/Kapalý Prensibi (OCP):**
  - Bu prensip, projenin **en kritik** özelliðidir ve **Eklenti Mimarisi** ile saðlanmýþtýr.
  - `PricingEngine`, yeni bir fiyat kuralý geldiðinde **deðiþtirilmeye kapalýdýr**. Ancak `IPricingRule` arayüzünü uygulayan yeni `.dll` eklentilerinin `Rules` klasörüne býrakýlmasýna, yani **geniþletilmeye açýktýr**.

- **D - Baðýmlýlýklarýn Tersine Çevrilmesi (DIP):**
  - `PricingEngine`, somut kural sýnýflarýna deðil, `IPricingRule` arayüzüne (soyutlama) baðýmlýdýr. Bu sayede `PricingEngine`, kurallarýn hangi projeden veya `.dll`'den geldiðini bilmeden çalýþabilir.
  - `Program.cs` içerisindeki ana mantýk, somut `InMemoryUstaRepository` sýnýfýna deðil, `IUstaRepository` arayüzüne baðýmlýdýr.

## ?? Demo Senaryosu: "Öncesi ve Sonrasý"

Bu mimarinin gücünü kanýtlamak için aþaðýdaki demo senaryosu uygulanmalýdýr.

### Aþama 1: Eklenti Yokken

1.  `UstaPlatform.App/bin/Debug/netX.X/` klasörü içindeki `Rules` klasörünün **boþ** olduðundan emin olun.
2.  `UstaPlatform.App` projesini çalýþtýrýn.
3.  **Beklenen Çýktý:** Program `ADIM 3`'e geldiðinde "Tarama tamamlandý. 'Rules' klasörü boþ olduðu için yüklenecek bir kural bulunamadý." mesajýný gösterecektir. Finalde hesaplanan fiyat, sadece temel ücret olan **100,00 TL** olacaktýr.

### Aþama 2: Eklenti Eklendikten Sonra

1.  `UstaPlatform.OzelKurallar.dll` dosyasýný `Rules` klasörünün içine kopyalayýn.
2.  `UstaPlatform.App` projesini **yeniden derlemeden**, sadece tekrar çalýþtýrýn.
3.  **Beklenen Çýktý:** Program `ADIM 3`'e geldiðinde `HaftasonuEkUcretiKurali` ve `AcilServisUcretiKurali`'nýn yüklendiðini gösterecektir. Simülasyon tarihi hafta sonu olduðu için her iki kural da uygulanacak ve nihai fiyat **210,00 TL** olarak hesaplanacaktýr.

Bu "öncesi ve sonrasý" karþýlaþtýrmasý, ana uygulamayý deðiþtirmeden sistemin davranýþýnýn nasýl geniþletilebildiðini somut bir þekilde kanýtlar.