using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    // Bu sınıf, sistemde hizmet talep eden bir vatandaşı temsil eder.
    public class Vatandas
    {
       
        public int Id { get; init; } // 'init' sayesinde bu ID, nesne oluşturulurken sadece bir kez atanabilir, sonradan değiştirilemez.

        // 'set' sayesinde bu bilgi (AdSoyad, Telefon, Adres) daha sonra güncellenebilir.
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        // Nesne Başlatıcı ile kolayca Vatandas oluşturmak için boş yapıcı metot.
        public Vatandas() { }
    }
}
