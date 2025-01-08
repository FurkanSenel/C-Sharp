using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları_örnek_proje_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*sistem içerisine giriş yapabilecek kullanıcı kodları
            /ABCD - 1234 - CMKL
            *Kullanıcı girişiniz başarılı
            *Sistem içerisine girişi yasaklanmış kullanıcı kodları
            *HHH - BBB - MMM
            *Kullanıcı girişiniz kilitlenmiştir.
            *Bunların dışında ise
            *Hatalı kullanıcı kodu
            */
            Console.Write("Kullanıcı kodu giriniz : ");
            string KullaniciKod = Console.ReadLine();
            if (KullaniciKod == "ABCD" || KullaniciKod == "1234" || KullaniciKod == "CMKL")
            {
                Console.WriteLine("Kullanıcı girişiniz başarılı.");
            }
            else if (KullaniciKod == "HHH" || KullaniciKod == "BBB" || KullaniciKod == "MMM")
            {
                Console.WriteLine("Kullanıcı girişiniz kilitlenmiştir.");
            }
            else
            {
                Console.WriteLine("Hatalı kullanıcı kodu.");
            }
            Console.ReadLine();

        }
    }
}
