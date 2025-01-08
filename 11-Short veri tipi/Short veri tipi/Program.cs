using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Short_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Short değişkeni -32768 ile 32767 arasında değer depolayabilmektedir.
            short birinciDegisken = -50;
            short ikinciDegisken = 25550;
            short ucuncuDegisken = 32000;
            Console.WriteLine(birinciDegisken);
            Console.WriteLine(ikinciDegisken);
            Console.WriteLine(ucuncuDegisken);
            Console.ReadLine();

            //Short veri tipinde maksimum ve minimum değer bulma.

            short MaxDeger = short.MaxValue;
            short MinDeger = short.MinValue;
            Console.WriteLine(MaxDeger);
            Console.WriteLine(MinDeger);
            Console.ReadLine();

            //Short veri tipinde aritmetik işlemler

            short a = 10000;
            short b = 2000;
            int sonuc = a + b;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            short c = 9050;
            short d = 1057;
            int sonuc2 = c - d;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            short e = 109;
            short f = 3;
            Console.WriteLine(e%f);
            Console.ReadLine();

            short g = 39;
            short h = 2;
            int sonuc3 = g / h;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            short i = 176;
            short j = 4;
            int sonuc4 = i * j;
            Console.WriteLine(sonuc4);
            Console.ReadLine();

































        }
    }
}
