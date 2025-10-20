using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    // Bu sınıf, sistemdeki bir uzmanı (tesisatçı, elektrikçi vb.) temsil eder.
    public class Usta
    {
        public int Id { get; init; } // init: Değeri sadece oluşturulurken verilebilir, sonra değiştirilemez.
        public string AdSoyad { get; set; }
        public string UzmanlikAlani { get; set; } // "Tesisatçı", "Elektrikçi" gibi
        public double Puan { get; set; } // Vatandaşların verdiği oylarla oluşan puanı.

        // Nesne Başlatıcı ile kolayca Usta oluşturmak için boş bir yapıcı metot ekleyelim.
        public Usta() { }
    }
}
