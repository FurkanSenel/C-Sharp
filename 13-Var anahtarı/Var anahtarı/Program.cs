using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Var_anahtarı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var anahtarı değerin hangi veri tipine ait olduğunu bulur ve değeri tutar.
            //debug yaparak da hangi veri tipinde tuttuğuna bakılabilir.
            var a1 = 1000;
            var a2 = "furkan";
            var a3 = 10.87;
            var a4 = -600;
            var a5 = 'a';
            var a6 = 10.34m;
            Console.WriteLine(a1);
            Console.WriteLine(a2);
            Console.WriteLine(a3);
            Console.WriteLine(a4);
            Console.WriteLine(a5);
            Console.WriteLine(a6);
            Console.ReadLine();
        }
    }
}


