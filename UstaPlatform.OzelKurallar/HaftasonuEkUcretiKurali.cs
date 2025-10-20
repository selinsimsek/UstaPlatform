using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    // Bu sınıf, IPricingRule sözleşmesini uygular. (Sözleşmeye uyacağına söz verir).
    // Amacı, hafta sonu yapılan işlere ek ücret uygulamaktır.
    public class HaftasonuEkUcretiKurali : IPricingRule
    {
        // Sözleşmenin zorunlu kıldığı metodu burada dolduruyoruz.
        public decimal CalculatePrice(WorkOrder workOrder, decimal currentPrice)
        {
            // İşin planlandığı tarihin hangi güne denk geldiğini bul.
            var gun = workOrder.PlanlananTarih.DayOfWeek;

            // Eğer gün Cumartesi VEYA Pazar ise...
            if (gun == DayOfWeek.Saturday || gun == DayOfWeek.Sunday)
            {
                Console.WriteLine("[Kural Uygulandı]: Hafta Sonu Ücreti (+%20)");
                return currentPrice * 1.20m;
            }

            // Eğer hafta içiyse, fiyata dokunma, olduğu gibi geri döndür.
            return currentPrice;
        }
    }
}