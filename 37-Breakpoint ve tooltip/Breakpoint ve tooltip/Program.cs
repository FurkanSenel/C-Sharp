using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Breakpoint_ve_tooltip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //breakpoint yapılan yerde değer durur.
            int a = 10;
            int b = 30;
            int c = 50;
            int sonuc = a + b + c;
            Console.WriteLine(sonuc);
            Console.WriteLine(c);
            Console.ReadLine();


        }
    }
}
