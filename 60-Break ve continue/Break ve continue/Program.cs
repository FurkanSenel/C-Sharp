using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Break_ve_continue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //break ve continue
            {
                for (int i = 1; i <= 10; i++)
                {
                    if (i == 7)
                    {
                        break;
                    }
                    Console.WriteLine("i'nin değeri : " + i);
                }
                Console.ReadLine();
                //7'den sonraki değerler çıkmaz.
            }
            //continue
            {
                for (int i = 1; i <= 10; i++)
                {
                    if (i == 7)
                    {
                        continue;
                    }
                    Console.WriteLine("i'nin değeri : " + i);
                }
                Console.ReadLine();
                //7 değeri çıkmaz.
            }


for (int i = 0; i < 6; i++)
{
    if (i == 4)
    {
        break; // Döngüyü tamamen sonlandırır.
    }
    Console.WriteLine(i);
}
Console.WriteLine("*******************************************");
for (int i = 0; i < 6; i++)
{
    if (i == 4)
    {
        continue; // Sadece 4 değerinde döngünün o adımı atlanır.
    }
    Console.WriteLine(i);
}


        }
    }
}
