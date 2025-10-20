using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class WorkOrder
    {
        // Bu sınıf, onaylanmış, bir ustaya atanmış ve planlanmış bir işi temsil eder.
        public int Id { get; init; }
        public Talep IlgiliTalep { get; set; }
        public  Usta AtananUsta { get; set; }
        public decimal Fiyat { get; set; }
        public DateOnly PlanlananTarih { get; set; } // Sadece tarih bilgisi tutar (saatsiz)
    }
}
