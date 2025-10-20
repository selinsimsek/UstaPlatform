using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;


// Bu sınıf, IUstaRepository sözleşmesini uygular.
// Verileri, program çalıştığı sürece bellekteki bir listede saklar.
public class InMemoryUstaRepository : IUstaRepository
{
    // Ustaları saklayacağımız özel (private) ve sadece okunabilir (readonly) liste.
    // Bu liste bizim "bellek içi veritabanımız" olacak.
    private readonly List<Usta> _ustalar;

    // Sınıf oluşturulduğunda, başlangıç verilerini listeye ekleyelim.
    public InMemoryUstaRepository()
    {
        _ustalar = new List<Usta>
        {
            new Usta { Id = 1, AdSoyad = "Ali Veli", UzmanlikAlani = "Tesisatçı" },
            new Usta { Id = 2, AdSoyad = "Hasan Kaya", UzmanlikAlani = "Elektrikçi" },
            new Usta { Id = 3, AdSoyad = "Mehmet Yılmaz", UzmanlikAlani = "Tesisatçı" }
        };
    }

    // Sözleşmenin gerektirdiği GetAll metodunu dolduruyoruz.
    public List<Usta> GetAll()
    {
        // Listedeki tüm ustaları geri döndür.
        return _ustalar;
    }

    // Sözleşmenin gerektirdiği GetById metodunu dolduruyoruz.
    public Usta GetById(int ustaId)
    {
        // LINQ kullanarak listede ID'si eşleşen ilk ustayı bul ve geri döndür.
        return _ustalar.FirstOrDefault(u => u.Id == ustaId);
    }
}
