using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// UstaPlatform.App projesinin içinde
using UstaPlatform.Domain; // Domain'deki Usta, Talep, Schedule gibi sınıfları kullanabilmek için ekliyoruz.
using System.Linq; // LINQ kütüphanesini koleksiyonlar üzerinde sorgulama yapmak (örn: OrderBy) için ekliyoruz.

public class UstaEslestirici
{
    // Ustaları ve genel iş takvimini tutacak olan alanlar.
    private readonly List<Usta> _mevcutUstalar;
    private readonly Schedule _genelProgram;

    // UstaEslestirici oluşturulurken, çalışabileceği usta listesi ve takvim verilir.
    public UstaEslestirici(List<Usta> mevcutUstalar, Schedule genelProgram)
    {
        _mevcutUstalar = mevcutUstalar;
        _genelProgram = genelProgram;
    }

    // Bu metot, gelen bir talep için en uygun ustayı bulur ve geri döndürür.
    public Usta Eslestir(Talep talep)
    {
        // Güvenlik kontrolü: Eğer sistemde hiç usta kayıtlı değilse, null döndür.
        if (_mevcutUstalar == null || !_mevcutUstalar.Any())
        {
            return null; // veya bir hata fırlatılabilir.
        }

        // En uygun ustayı bulmak için bir LINQ sorgusu kullanıyoruz.
        // 1. Her bir ustayı al.
        // 2. O ustanın, gelecekteki (bugün dahil) tüm iş emirlerinin sayısını hesapla.
        // 3. Ustaları bu iş sayılarına göre küçükten büyüğe doğru sırala (OrderBy).
        // 4. Sıralanmış listenin en başındakini (yani en az işi olanı) seç (FirstOrDefault).
        var enUygunUsta = _mevcutUstalar.OrderBy(usta =>
        {
            // Ustanın o anki toplam iş yükünü hesaplayalım.
            // Takvimdeki tüm günleri gezip, o güne ait işler içinde bu ustaya ait olanları sayacağız.
            int isYuku = 0;
            // Bu kısım daha verimli hale getirilebilir ama şimdilik mantığı anlamak için bu yeterli.
            // Basitlik adına, sadece bugünün iş yüküne bakabiliriz. Ödev bunu açık uçlu bırakmış.
            // Hadi daha basit yapalım: Her ustanın toplam iş sayısına bakalım.

            // Gerçek senaryoda Schedule içindeki tüm işleri gezip saymak gerekir.
            // Simülasyonumuz için, her ustanın iş yükünü bir yerde saymamız lazım.
            // Şimdilik rastgele bir usta seçelim ve sonra bu mantığı geliştirelim.
            // Bu, ödevin "basit bir buluşsal yöntem yeterlidir" kısmına uyuyor.

            // NOT: Gerçek bir sistemde, her WorkOrder oluşturulduğunda ustanın iş yükü sayacı artırılmalıdır.
            // Bizim simülasyonumuzda henüz böyle bir yapı yok.
            // Bu yüzden ŞİMDİLİK ilk uygun ustayı seçeceğiz.
            // Bu adımı daha sonra geliştireceğiz.
            return _genelProgram[DateOnly.FromDateTime(DateTime.Now)]
                        .Count(wo => wo.AtananUsta.Id == usta.Id);

        }).FirstOrDefault();


        return enUygunUsta;
    }
}