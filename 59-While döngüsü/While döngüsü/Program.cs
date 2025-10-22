using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace While_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1'den 10'a kadar olan sayıları while döngüsü ile ekrana yazdıran program
            {
                int a = 1;
                while (a <= 10)
                {
                    Console.WriteLine(a);
                    a++;
                }
                Console.ReadLine();
            }
            //100'den 0'a kadar olan sayıların çift olanlarını büyükten küçüğe while döngüsü ile yazan
            //program
            {
                int b = 100;
                while(b >= 0)
                {
                    Console.WriteLine(b);
                    b -= 2;
                }
                Console.ReadLine();
            }
            //kullanıcıdan gelen sayısal değere göre ekrana 1 eksilterek 0 değerine ulaşıncaya kadar
            //ekrana yazdıran uygulama
            {
                Console.Write("Girilen sayı : ");
                string girilensayi = Console.ReadLine();
                Console.WriteLine("------------------------------");
                int sayi = int.Parse(girilensayi);
                while (sayi != 0)
                {
                    sayi--;
                    //sayi = sayi - 1;
                    Console.WriteLine(sayi);
                }
                Console.ReadLine();
            }
            //kullanıcıdan gelen negatif sayısal değere göre ekrana 1 toplanarak 0 değerine ulaşıncaya
            //kadar ekrana yazdıran uygulama
            {
                Console.Write("Girilen negatif sayı : ");
                string girileceksayi = Console.ReadLine();
                Console.WriteLine("------------------------------");
                int sayi2 = Convert.ToInt32(girileceksayi);
                while (sayi2 != 0)
                {
                    sayi2++;
                    //sayi2 = sayi2 + 1;
                    Console.WriteLine(sayi2);
                }
                Console.ReadLine();
            }

            //kullanıcıdan gelen değerlerin toplamını ekrana yazdıran, 0'dan küçük bir değer girişi
            //yapılırsa toplama işlemini bitiren ve ekrana toplam sonucu yazan uygulama
            {
                Console.WriteLine("Değerleri girin : ");
                Console.WriteLine("Not : -1 değeri işlemleri durdurur.");
                int ornekkullanim = 0;
                while (true)
                {
                    string ornekkullanim2 = Console.ReadLine();
                    int ornekkullanimint = int.Parse(ornekkullanim2);
                    if (ornekkullanimint < 0)
                        break;
                    else
                        ornekkullanim = ornekkullanim + ornekkullanimint;
                }
                Console.WriteLine("Toplam Değer : {0}", ornekkullanim);
            }
            Console.ReadLine();
            {
                //Sistemin çalışma zamanında oluşturduğu 1 ile 10 arasındaki bir değeri kullanıcısının tahmin
                //etmesini isteyen uygulama
                {
                    int deger = 0;
                    int tahmin = 1;
                    Random rndm = new Random();
                    deger = rndm.Next(1, 10);
                    while (true)
                    {
                        Console.WriteLine("{0}. deneme - Sistemin ürettiği sayıyı tahmin edin : ", tahmin);
                        string rndmkullanici = Console.ReadLine();
                        if (int.Parse(rndmkullanici) == deger)
                        {
                            tahmin++;
                            Console.WriteLine("{0}. denemede buldunuz Tebrikler..", tahmin);
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Tahmin doğru değil yeniden deneyin.....");
                            tahmin++;
                        }
                        Console.ReadLine();
                    }
                }
            }

//Sonsuz Döngü:
ulong i = 0;
while (true)  // Koşul her zaman "true" olduğu için döngü sonsuz çalışır
{
    Console.WriteLine("Hello : {0} ", i);
    i++;
}

//Sonsuz döngü
ulong i = 0;
while (true)
{
    Console.WriteLine("Hello : {0} ", i);
    i++;
}

        }
        
        
        
    }
}
