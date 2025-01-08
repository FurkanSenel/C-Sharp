using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eşit__değildir_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayi1 = 4;
            int sayi2 = 5;
            bool kontrolEt = sayi1 != sayi2;
            Console.WriteLine(kontrolEt);
            Console.ReadLine();

            int sayi3 = 4;
            int sayi4 = 4;
            bool kontrolEt2 = sayi3 != sayi4;
            Console.WriteLine(kontrolEt2);
            Console.ReadLine();

        }
    }
}
