using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Char_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Tek karakterleri tutmak için char veri tipi olarak kullanılır.
            //Tek tırnak içerisinde tek değer olacak şekilde kullanılır.
            char karakter = 'E';
            char karakter2 = 'a';
            Console.WriteLine(karakter);
            Console.WriteLine(karakter2);
            Console.ReadLine();

            char birinci = 'f';
            Console.WriteLine(birinci);
            Console.ReadLine();

            char ikinci = '5';
            Console.WriteLine(ikinci);
            Console.ReadLine();

            char ucuncu = '-';
            Console.WriteLine(ucuncu);
            Console.ReadLine();


            //Sadece tek tırnak ve tek karakter kullanılır. Yoksa hata verir.

        }
    }
}
