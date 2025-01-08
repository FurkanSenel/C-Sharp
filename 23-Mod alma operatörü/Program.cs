using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mod_alma_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mod alma operatörü sayıların bölümünden kalanı verir.

            int sayi1 = 100;
            int sayi2 = 4;
            int mod_deger = sayi1 % sayi2;
            Console.WriteLine(mod_deger);
            Console.ReadLine();

            double sayi3 = 140;
            double sayi4 = 6.5;
            double mod_deger2 = sayi3 % sayi4;
            Console.WriteLine(mod_deger2);
            Console.ReadLine();

            float sayi5 = 107.4f;
            float sayi6 = 7.4f;
            float mod_deger3 = sayi5 % sayi6;
            Console.WriteLine(mod_deger3);
            Console.ReadLine();

            decimal sayi7 = 400.6m;
            decimal sayi8 = 6.6m;
            decimal sayi9 = 10;
            decimal mod_deger4 = sayi7 % sayi8 % sayi9;
            Console.WriteLine(mod_deger4);
            Console.ReadLine();

















            


        }
    }
}
