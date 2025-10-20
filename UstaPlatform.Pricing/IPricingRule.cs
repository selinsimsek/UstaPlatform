using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;


namespace UstaPlatform.Pricing
{
    // Bu bir ARAYÜZ (INTERFACE), yani bir sözleşmedir.
    // "Fiyat Kuralı" olmak isteyen her sınıfın bu sözleşmeye uyması gerekir.
    // Sözleşmenin tek maddesi: Aşağıdaki CalculatePrice metoduna sahip olmak zorundasın.
    public interface IPricingRule
    {
        // Bu metot, bir iş emrini ve o anki fiyatı alır,
        // kendi kuralını uygular ve güncellenmiş yeni fiyatı geri döndürür.
        decimal CalculatePrice(WorkOrder workOrder, decimal currentPrice);
    }
}
