using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace UstaPlatform.Domain
{
    // Bu sınıf, bir vatandaş tarafından oluşturulan ham iş talebini temsil eder.
    public class Talep
    {
        public int Id { get; init; }
        public Vatandas TalepEden { get; set; } 
        public string Aciklama { get; set; }

        public DateTime KayitZamani { get; init; } = DateTime.Now;

        public Talep() { }
    }
}
