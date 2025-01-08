using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kullanıcıdan_değer_alma_örnek_proje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //kullanıcıdan isim, soyisim, şehir ve yaş alıp ekrana yazdırma
            Console.WriteLine("İsminizi girin : ");
            string a = Console.ReadLine();

            Console.WriteLine("Soyisminizi girin : ");
            string b = Console.ReadLine();

            Console.WriteLine("Şehrinizi girin : ");
            string c = Console.ReadLine();

            Console.WriteLine("Yaşınızı girin : ");
            int d = Convert.ToInt32(Console.ReadLine());

            Console.Clear();

            Console.WriteLine("İsim : "+a);
            Console.WriteLine("Soyisim : "+b);
            Console.WriteLine("Şehir : "+c);
            Console.WriteLine("Yaş : "+d);
            Console.ReadLine();
        }
    }
}
