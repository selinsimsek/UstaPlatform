// Gerekli kütüphaneleri ekliyoruz.
using UstaPlatform.Domain;
using UstaPlatform.Infrastructure;
using System;
using System.IO;
using System.Threading;
using UstaPlatform.App;

class Program
{
    static void Main(string[] args)
    {
        // --- SUNUM BAŞLANGICI ---
        BaslikYaz("UstaPlatform Dinamik Fiyatlandırma ve Eklenti Mimarisi");

        // --- Adım 1: SİSTEMİN HAZIRLANMASI ---
        AdimYaz("ADIM 1: SİSTEM HAZIRLANIYOR");
        MetinYaz("Veri deposu (Repository) oluşturuluyor ve ustalar sisteme yükleniyor...");

        // Depomuzu (Ambar Sorumlusu) oluşturuyoruz.
        IUstaRepository ustaDeposu = new InMemoryUstaRepository();
        var tumUstalar = ustaDeposu.GetAll();
        var usta1 = ustaDeposu.GetById(1);

        MetinYaz($"{tumUstalar.Count} adet usta sisteme başarıyla eklendi.", ConsoleColor.Green);

        // Genel iş takvimini hazırlıyoruz.
        var genelProgram = new Schedule();
        var mevcutIsEmri = new WorkOrder { Id = 999, AtananUsta = usta1, PlanlananTarih = new DateOnly(2025, 10, 25) };
        genelProgram.Ekle(mevcutIsEmri);
        MetinYaz($"{usta1.AdSoyad} ustasına bir iş atanarak meşgul duruma getirildi.", ConsoleColor.Cyan);

        Duraklat();

        // --- Adım 2: YENİ TALEP VE USTA EŞLEŞTİRME ---
        AdimYaz("ADIM 2: YENİ TALEP GELDİ VE USTA EŞLEŞTİRİLİYOR");
        var vatandas = new Vatandas { Id = 1, AdSoyad = "Ayşe Yılmaz", Adres = "Arcadia Cad. No:5" };
        var yeniTalep = new Talep { Id = 101, TalepEden = vatandas, Aciklama = "Mutfak musluğu su sızdırıyor" };
        MetinYaz($"Talep geldi: '{yeniTalep.Aciklama}'");

        var eslestirici = new UstaEslestirici(tumUstalar, genelProgram);
        Usta atananUsta = eslestirici.Eslestir(yeniTalep);
        MetinYaz($"Sistem, en az işi olan ustayı otomatik olarak seçti: {atananUsta.AdSoyad}", ConsoleColor.Green);

        Duraklat();

        // --- Adım 3: FİYATLANDIRMA MOTORU ÇALIŞIYOR ---
        AdimYaz("ADIM 3: DİNAMİK FİYATLANDIRMA MOTORU ÇALIŞIYOR");
        MetinYaz($"Motor, 'Rules' klasöründeki .dll uzantılı eklentileri tarayacak...");

        string rulePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rules");
        if (!Directory.Exists(rulePath)) Directory.CreateDirectory(rulePath);

        // Fiyat motorunu başlatıyoruz, bu aşamada kurallar dinamik olarak yüklenecek.
        // ...
        var engine = new PricingEngine(rulePath);

        // ŞİMDİ KONTROL EDİYORUZ:
        if (engine.YuklenenKuralSayisi > 0)
        {
            MetinYaz($"Tarama tamamlandı. {engine.YuklenenKuralSayisi} adet kural bulundu ve yukarıda listelendi.", ConsoleColor.Green);
        }
        else
        {
            MetinYaz("Tarama tamamlandı. 'Rules' klasörü boş olduğu için yüklenecek bir kural bulunamadı.", ConsoleColor.Yellow);
        }

        Duraklat();
        // ...

        // --- Adım 4: FİYAT HESAPLAMA VE SONUÇ ---
        AdimYaz("ADIM 4: FİYAT HESAPLANIYOR VE İŞ EMRİ OLUŞTURULUYOR");
        var yeniIsEmri = new WorkOrder
        {
            Id = 1001,
            AtananUsta = atananUsta,
            IlgiliTalep = yeniTalep,
            PlanlananTarih = new DateOnly(2025, 10, 25) // Tarihi özellikle Hafta Sonu (Cumartesi) yapıyoruz.
        };

        MetinYaz($"İş Emri Cumartesi gününe planlandı. Hafta Sonu Kuralının uygulanması bekleniyor.", ConsoleColor.Yellow);

        // Fiyatı hesaplatıyoruz.
        yeniIsEmri.Fiyat = engine.Hesapla(yeniIsEmri);
        MetinYaz($"Tüm kurallar sırasıyla uygulandı.", ConsoleColor.Cyan);

        SonucYaz("--- SENARYO SONUCU ---");
        SonucDetayYaz("Atanan Usta", yeniIsEmri.AtananUsta.AdSoyad);
        SonucDetayYaz("Planlanan Tarih", $"{yeniIsEmri.PlanlananTarih} ({yeniIsEmri.PlanlananTarih.DayOfWeek})");
        SonucDetayYaz("Nihai Fiyat", MoneyFormatter.Format(yeniIsEmri.Fiyat));

        BaslikYaz("İşlem Tamam!");
    }

    #region Sunum Yardımcı Metotları
    static void BaslikYaz(string metin)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine($"\n================== {metin.ToUpper()} ==================");
        Console.ResetColor();
    }

    static void AdimYaz(string metin)
    {
        Console.ForegroundColor = ConsoleColor.Black;
        Console.BackgroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n--- {metin} ---");
        Console.ResetColor();
    }

    static void MetinYaz(string metin, ConsoleColor renk = ConsoleColor.Gray)
    {
        Console.ForegroundColor = renk;
        Console.WriteLine($"-> {metin}");
        Console.ResetColor();
        Thread.Sleep(500); // Yazılar arasında yarım saniye bekleme
    }

    static void SonucYaz(string metin)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"\n{metin}");
        Console.ResetColor();
    }

    static void SonucDetayYaz(string baslik, string deger)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"   {baslik}: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(deger);
        Console.ResetColor();
    }

    static void Duraklat()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n   (Devam etmek için bir tuşa basın...)");
        Console.ResetColor();
        Console.ReadKey();
    }
    #endregion
}