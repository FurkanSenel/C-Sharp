using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aritmetiksel_operatörlerle_örnek_proje_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //sayı 1 değerini giriniz :
            //sayı 2 değerini giriniz :
            /* + :
             * - : 
            * / :
            * * :
            * * % :
            * Mutlak Değer toplamı
            *
            */
            Console.Write("Sayı 1 değerini giriniz : ");
            string strs1 = Console.ReadLine();
            Console.Write("Sayı 2 değerini giriniz : ");
            string strs2 = Console.ReadLine();
            decimal s1 = Convert.ToDecimal(strs1);
            decimal s2 = Convert.ToDecimal(strs2);
            decimal sonucTopla = s1 + s2;
            decimal sonucCıkart = s1 - s2;
            decimal sonucCarp = s1 * s2;
            decimal sonucBol = s1 / s2;
            decimal sonucMod = s1 % s2;
            decimal sonucMutlak = Math.Abs(s1)+(s2);
            Console.WriteLine("+ : "+sonucTopla);
            Console.WriteLine("- : "+sonucCıkart);
            Console.WriteLine("* : "+sonucCarp);
            Console.WriteLine("/ : "+sonucBol);
            Console.WriteLine("% : "+sonucMod);
            Console.WriteLine("Mutlak Değer toplamı : "+sonucMutlak);
            Console.ReadLine();

        }
    }
}
