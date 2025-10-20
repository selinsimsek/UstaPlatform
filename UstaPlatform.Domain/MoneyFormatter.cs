using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// UstaPlatform.Domain projesinin içinde
using System.Globalization; // Farklı kültürlerin (dil, para birimi, tarih formatı) bilgilerine erişmek için bu kütüphaneyi ekliyoruz.

// 'static' anahtar kelimesi, bu sınıfın bir "alet çantası" gibi olduğunu belirtir.
// Yani, new MoneyFormatter() diyerek bir nesnesini oluşturamayız.
// Amacı, sadece içinde yardımcı metotlar barındırmaktır.
public static class MoneyFormatter
{
    // İçindeki metotlar da 'static' olmak zorundadır.
    // Bu metot, bir decimal (ondalıklı sayı) türünde para miktarı alır
    // ve onu para formatında bir metne (string) çevirir.
    public static string Format(decimal miktar)
    {
        // Türkiye'nin kültür bilgilerini ("tr-TR") kullanarak bir CultureInfo nesnesi oluşturuyoruz.
        // Bu nesne, para birimi simgesinin ₺ olmasını, ondalık ayracının virgül olmasını vb. sağlar.
        var cultureInfo = new CultureInfo("tr-TR");

        // ToString("C", ...) metodu, sayıyı "Currency" (Para Birimi) formatına çevirir.
        // İkinci parametre olarak verdiğimiz cultureInfo sayesinde formatlama işlemini Türkiye'ye özgü yapar.
        return $"{miktar:N2} TL";
    }
}
