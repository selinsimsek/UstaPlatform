using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UstaPlatform.Domain;
using UstaPlatform.Pricing;

namespace UstaPlatform.App
{
    // Bu sınıf, belirtilen bir klasördeki tüm fiyat kurallarını dinamik olarak bulur ve çalıştırır.
    // Bu sınıf, belirtilen bir klasördeki tüm fiyat kurallarını dinamik olarak bulur ve çalıştırır.
    public class PricingEngine
    {
        // bulunan tüm kuralların saklanacağı özel bir liste. 'readonly' atandıktan sonra değiştirilemez demektir.
        private readonly List<IPricingRule> _kurallar;

        public int YuklenenKuralSayisi => _kurallar.Count;

        // PricingEngine'in yapıcı metodu (constructor). Bir motor nesnesi oluşturulduğunda ilk çalışan koddur.
        public PricingEngine(string kuralKlasoru)
        {
            // Kural listesini ilk başta boş olarak oluştur.
            _kurallar = new List<IPricingRule>();

            // 1. Adım: Belirtilen klasördeki tüm .dll uzantılı dosyaları bul.
            var kuralDosyalari = Directory.GetFiles(kuralKlasoru, "*.dll");

            // 2. Adım: Bulunan her bir .dll dosyası için döngü başlat.
            foreach (var dosya in kuralDosyalari)
            {
                // 3. Adım: .dll dosyasını bir kütüphane (Assembly) olarak hafızaya yükle.
                var assembly = Assembly.LoadFrom(dosya);

                // 4. Adım: Kütüphane içindeki tüm tipleri (sınıfları) tara ve
                // sadece IPricingRule sözleşmesine uyanları filtrele.
                var tipler = assembly.GetTypes().Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface);

                // 5. Adım: Filtrelenen her bir tip (kural sınıfı) için...
                foreach (var tip in tipler)
                {
                    // 6. Adım: O sınıfın bir nesnesini (örneğini) yarat.
                    var kural = (IPricingRule)Activator.CreateInstance(tip);

                    // 7. Adım: Yaratılan kural nesnesini, motorun kendi kural listesine ekle.
                    if (kural != null)
                    {
                        _kurallar.Add(kural);
                        Console.WriteLine($"[+] Kural Yüklendi: {tip.Name}");
                    }
                }
            }
        }

        // Bu metot, verilen bir iş emri için tüm kuralları sırayla uygulayarak nihai fiyatı hesaplar.
        public decimal Hesapla(WorkOrder workOrder)
        {
            // Bütün işlerin bir başlangıç fiyatı olduğunu varsayalım.
            decimal temelFiyat = 100m;

            // Moturun listesindeki her bir kural için döngüye gir.
            foreach (var kural in _kurallar)
            {
                // Kuralı çalıştır. Kuralın döndürdüğü yeni fiyatı, temelFiyat değişkenine ata.
                // Bir sonraki kural, bir öncekinin değiştirdiği fiyat üzerinden çalışır.
                temelFiyat = kural.CalculatePrice(workOrder, temelFiyat);
            }

            // Tüm kurallar uygulandıktan sonraki son fiyatı geri döndür.
            return temelFiyat;
        }
    }
}
