using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İf_ve_else_if_kullanımı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if ve else if kullanımı
            //else if birden fazla koşul durumunda kullanılır.
            decimal s1 = 120.8m;
            decimal s2 = -19.287m;
            decimal toplam = s1 + s2;
            if (toplam >= 100)
            {
                Console.WriteLine("Girilen değer 100'e eşit veya büyük.");
            }
            else if (toplam >= 50)
            {
                Console.WriteLine("Girilen değer 50'ye eşit veya büyük.");
            }
            else
            {
                Console.WriteLine("Girilen değer 50'den küçük.");
            }
            Console.ReadLine();
        }
    }
}
