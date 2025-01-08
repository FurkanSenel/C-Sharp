using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arttırma_ve_azaltma_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayi1 = 20;
            sayi1++;
            Console.WriteLine(sayi1);
            Console.ReadLine();

            int sayi2 = 20;
            sayi2--;
            Console.WriteLine(sayi2);
            Console.ReadLine();

            int sayi3 = 20;
            ++sayi3;
            int sayi4 = 20;
            sayi4--;
            int sonuc = sayi3 + sayi4;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            int sayi5 = 20;
            sayi5 += 2;
            int sayi6 = 21;
            sayi6 -= 2;
            int sonuc2 = sayi5 + sayi6;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            int sayi7 = 22;
            sayi7 -= 4;
            int sayi8 = 27;
            sayi8 += 8;
            int sonuc3 = sayi7 + sayi8;
            Console.WriteLine(sonuc3);
            Console.ReadLine();
        }
    }
}
