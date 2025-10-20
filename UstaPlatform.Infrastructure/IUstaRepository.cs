using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

// Bu arayüz, Usta verileriyle ilgili yapılabilecek işlemleri tanımlar.
public interface IUstaRepository
{
    // Belirtilen ID'ye sahip tek bir ustayı getiren metot.
    Usta GetById(int ustaId);

    // Sistemdeki tüm ustaların listesini getiren metot.
    List<Usta> GetAll();

    // Gelecekte buraya Add, Update, Delete gibi metotlar da eklenebilir.
}