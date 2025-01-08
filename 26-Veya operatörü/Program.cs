using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Veya_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Veya operatörü "||" şeklindedir.
            //Veya operatöründe en az bir tane bile true değeri dönmüşse true çıkar.
            //Bütün değerler yanlış çıkarsa eğer false çıkar.

            int sayi1 = 3;
            int sayi2 = 3;
            int sayi3 = 6;
            bool kontrolet = sayi1 == sayi2 || sayi2 > sayi3;
            Console.WriteLine(kontrolet);
            Console.ReadLine();

            int sayi4 = 5;
            int sayi5 = 16;
            int sayi6 = 37;
            int sayi7 = 16;
            int sayi8 = 32;
            bool kontrolet2 = sayi4 == sayi5 || sayi5 > sayi6;
            bool kontrolet3 = sayi5 == sayi7 || sayi7 > sayi6;
            bool kontrolet4 = sayi5 == sayi7 || sayi8 > sayi7;
            bool kontrolet5 = sayi6 == sayi7 || sayi7 > sayi4;
            Console.WriteLine(kontrolet2);
            Console.WriteLine(kontrolet3);
            Console.WriteLine(kontrolet4);
            Console.WriteLine(kontrolet5);
            Console.ReadLine();

            int sayi9 = 5;
            int sayi10 = 9;
            int sayi11 = 17;
            int sayi12 = 9;
            bool kontrolet6 = sayi9 + sayi10 == 14 || sayi10 == sayi11;
            bool kontrolet7 = sayi10 + sayi11 == 30 || sayi10 == sayi12;
            bool kontrolet8 = sayi9 + sayi12 == 14 || sayi10 == sayi12;
            bool kontrolet9 = sayi12 + sayi10 == 20 || sayi9 == sayi11;
            Console.WriteLine(kontrolet6);
            Console.WriteLine(kontrolet7);
            Console.WriteLine(kontrolet8);
            Console.WriteLine(kontrolet9);
            Console.ReadLine();

            string anahtar = "asdfgh";
            bool Kontroletme = anahtar == "qwretey" || anahtar == "asdfgh" || anahtar == "zxvcbnmv";
            Console.WriteLine(Kontroletme);
            Console.ReadLine();




























        }
    }
}
