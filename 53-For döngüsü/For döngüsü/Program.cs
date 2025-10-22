using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace For_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //for döngüsü
            //1'den 10'a kadar olan sayıları alt alta yazdıran döngü
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(i);
                }
                Console.ReadLine();
            }
            //1'den 10'a kadar olan sayılardan çift olanları alt alta yazdıran döngü
            {
                for (int a = 0; a<= 10; a += 2)
                {
                    Console.WriteLine(a);
                }
                Console.ReadLine();
            }
            //100'den 0'a kadar olan sayıları alt alta yazdıran program
            {
                for (int e = 100; e >= 0; e--)
                {
                    Console.WriteLine(e);
                }
                Console.ReadLine();
            }
            //1'den 10'a kadar olan sayılardan tek olanları yan yana yazdıran döngü
            {
                for(int b = 1; b<=10; b += 2)
                {
                    Console.Write(b+",");
                }
                Console.WriteLine();
                Console.ReadLine();
            }
            //10'dan 0'a kadar olan sayılardan çift olanları alt alta yazdıran program
            {
                for(int f = 10; f >= 0; f-=2)
                {
                    Console.WriteLine(f);
                }
                Console.ReadLine();
            }
            //2'den 100'e kadar olan sayıları yan yana yazdıran döngü
            {
                for(int c = 2; c<=100; c++)
                {
                    Console.Write(c+",");
                }
                Console.WriteLine();
                Console.ReadLine();
            }
            //1'den 1000'e kadar olan sayıları alt alta yazdıran döngü
            {
                for(int d =1; d<=1000; d++)
                {
                    Console.WriteLine(d);
                }
                Console.ReadLine();
            }
            
//Girilen İki Sayı Arasındaki Çift Sayıları Bulma:
Console.Write("Birinci Sayı: ");
int bs1 = Convert.ToInt32(Console.ReadLine());
Console.Write("İkinci Sayı: ");
int is2 = Convert.ToInt32(Console.ReadLine());
int k = bs1 > is2 ? is2 : bs1;
int b = bs1 > is2 ? bs1 : is2;
for (int i = k; i <= b; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}


        }

    }
}
