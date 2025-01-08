using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decimal_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal decimalv1 = 10.3M;
            Console.WriteLine(decimalv1);
            Console.ReadLine();

            //Decimal veri tipinde maksimum ve minimum değer alma

            decimal decimalMax = decimal.MaxValue;
            Console.WriteLine(decimalMax);
            decimal decimalMin = decimal.MinValue;
            Console.WriteLine(decimalMin);
            Console.ReadLine();

            //Decimal veri tipinde aritmetik işlem
            
            decimal birinci = 10.990M;
            decimal ikinci = -5.7M;
            decimal sonuc = birinci - ikinci;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            decimal ucuncu = 2098.78M;
            decimal dorduncu = 108M;
            decimal sonuc2 = ucuncu + dorduncu;
            Console.WriteLine(sonuc2);
            Console.ReadLine();













        }
    }
}
