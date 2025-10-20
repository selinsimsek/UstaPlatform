using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Schedule
    {
        private readonly Dictionary<DateOnly, List<WorkOrder>> _takvim = new();

        // Dizinleyici (Indexer)
        public List<WorkOrder> this[DateOnly gun]
        {
            get
            {
                if (!_takvim.ContainsKey(gun))
                {
                    _takvim[gun] = new List<WorkOrder>();
                }
                return _takvim[gun];
            }
        }

        public void Ekle(WorkOrder isEmri)
        {
            // Güvenlik görevlimizi metodun en başına, kapıya koyuyoruz.
            // Gelen 'isEmri'nin null olup olmadığını kontrol et.
            // Eğer null ise, hata fırlat ve metodun geri kalanını çalıştırma.
            Guard.AgainstNull(isEmri, nameof(isEmri));

            // Eğer kontrolü geçtiyse, yani isEmri null değilse, kod normal şekilde çalışmaya devam eder.
            this[isEmri.PlanlananTarih].Add(isEmri);
        }
    }
}
