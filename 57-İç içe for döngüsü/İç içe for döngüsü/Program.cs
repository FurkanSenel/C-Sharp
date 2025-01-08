using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İç_içe_for_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                for (int i = 1; i <= 10; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(j);
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }
            //1'den 100'e kadar olan iç içe döngü
            {
                for (int a = 1; a <= 100; a++)
                {
                    for (int d = 1; d <= a; d++)
                    {
                        Console.Write(d);
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }
            //1'den 15'e kadar olan iç içe döngü
            {
                for (int c = 1; c <= 15; c++)
                {
                    for (int f = 1; f <= c; f++)
                    {
                        Console.Write(f);
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }
            //1'den -10'a kadar olan iç içe döngü
            {
                for (int n = 1; n >= -15; n--)
                {
                    for (int m = 1; m >= n; m--)
                    {
                        Console.Write(m);
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }
            //iç içe for döngüsü ile çarpım tablosu
            {
                for (int e = 1; e <= 9; e++)
                {
                    for (int x = 1; x <= 9; x++)
                    {
                        int carpimSonuc = e * x;
                        Console.Write("{0}*{1}={2} ", e, x, carpimSonuc);
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }


        }
            
    }
}
