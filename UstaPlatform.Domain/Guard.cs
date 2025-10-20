using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// UstaPlatform.Domain projesinin içinde

// Bu da statik bir sınıftır, yani bir "alet çantası".
public static class Guard
{
    // Bu metot, kendisine verilen bir nesnenin null olup olmadığını kontrol eder.
    // <T> ifadesi bu metodun "Jenerik (Generic)" olduğunu belirtir.
    // Yani, sadece WorkOrder veya sadece Usta için değil, HERHANGİ BİR nesne tipiyle çalışabilir.
    // where T : class -- bu, metoda sadece referans tipli (class) nesnelerin gönderilebileceğini söyler.
    public static void AgainstNull<T>(T argument, string paramName) where T : class
    {
        // Eğer metoda gönderilen 'argument' (yani kontrol edilecek nesne) null ise...
        if (argument == null)
        {
            // ...programı anında bir "ArgumentNullException" hatasıyla durdur.
            // Bu hata, hangi parametrenin ('paramName') null geldiğini de açıkça belirtir.
            throw new ArgumentNullException(paramName);
        }
    }
}