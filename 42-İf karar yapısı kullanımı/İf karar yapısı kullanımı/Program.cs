using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İf_karar_yapısı_kullanımı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //If kullanımı
            //ıf kullanımı ile istenilen koşul sağlanır.
            //istenilen koşul sağlanıyorsa if çalışır sağlanmıyorsa else çalışır.
            decimal s1 = 10.34m;
            decimal s2 = 89m;
            decimal s3 = -12.98m;
            decimal toplam = s1 + s2 + s3;
            if (toplam > 50)
            {
                Console.WriteLine("Girilen sayıların toplamı 50'den büyüktür.");
            }
            else
            {
                Console.WriteLine("Girilen sayıların toplamı 50'den küçüktür.");
            }
            Console.ReadLine();
        }
    }
}
