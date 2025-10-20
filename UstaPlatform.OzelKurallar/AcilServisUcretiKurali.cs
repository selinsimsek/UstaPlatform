// UstaPlatform.Pricing projesinin içinde
using UstaPlatform.Domain;
using UstaPlatform.Pricing;

// Bu yeni kuralımız da IPricingRule sözleşmesini uyguluyor.
public class AcilServisUcretiKurali : IPricingRule
{
    // Kuralın mantığı çok basit: mevcut fiyata 75 TL ekle.
    public decimal CalculatePrice(WorkOrder workOrder, decimal currentPrice)
    {
        // Bu kuralın her zaman çalıştığını varsayıyoruz.
        // Daha karmaşık bir senaryoda, işin acil olup olmadığı kontrol edilebilirdi.
        Console.WriteLine("[Kural Uygulandı]: Acil Servis Ücreti (+75 TL)");
        return currentPrice + 75m;
    }
}