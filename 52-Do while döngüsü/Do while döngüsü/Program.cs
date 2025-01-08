using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Do_while_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        //do while döngülerindeki en temel fark şartları ne olursa olsun 1 kere kesin çalışır.
        {
            //do while döngüsü ile 1'den 10'a kadar olan sayıları ekrana yazdıran program
            {
                int a = 1;
                do
                {
                    Console.WriteLine(a);
                    a++;
                }while (a<=10);
                Console.ReadLine();
            }
            //do while döngüsü ile 10'dan 1'e kadar olan sayıları ekrana yazdıran program
            {
                int b = 10;
                do
                {
                    Console.WriteLine(b);
                    b--;
                }while (b>=1);
                Console.ReadLine();
            }
            //do while ile 1'den 100'e kadar olan sayıların toplamını ekrana yazdıran program
            {
                int c = 1;
                int toplam = 0;
                do
                {
                    toplam += c;
                    c++;
                }while(c<=100);
                Console.WriteLine("1'den 100'e kadar olan sayıların toplamı : "+toplam);
                Console.ReadLine();
            }
            //do while döngüsü ile 1'den 100'e kadar olan sayılardan çift ve tek olanları ekrana yazdırma
            {
                int d = 0;
                int f = 1;
                int toplam2 = 0;
                do
                {
                    toplam2 += d += 2;
                } while (d <= 100);
                Console.WriteLine("1'den 100'e kadar olan çift sayıların toplamı : " + toplam2);
                do
                {
                    toplam2 += f += 2;
                } while (f <= 100);
                Console.WriteLine("1'den 100'e kadar olan tek sayıların toplamı : " + toplam2);
                Console.ReadLine();
            }
            /*kullanıcıdan 1 ile x arasında bir sayı girmesini isteyin. Daha sonra sistem
            kullanıcının girmiş olduğu 1 ile x değerleri arasında bir sayı tahmini yapılsın
            daha sonra kullanıcı sistemin tahmin etmiş olduğu sayıyı bulmaya çalışsın. Bulmaz
            ise yeniden sorsun ne zaman kullanıcı ilgili değeri bulursa y kadar denediniz ve sonuca
            ulaştınız desin.*/
            {
                int odev2tahmin = 0;
                int odev2uretilensayi = 0;
                int odev2sayac = 0;
                Console.WriteLine("tahmin oyunu için en yüksek değer : ");
                int odev2 = Convert.ToInt32(Console.ReadLine());
                Random rnd = new Random();
                rnd.Next(1, odev2);
                do
                {
                    odev2sayac++;
                    Console.WriteLine("{0}. hakkınız üretilen sayıyı tahmin ediniz", odev2sayac);
                    odev2tahmin = Convert.ToInt32(Console.ReadLine());
                } while (odev2tahmin != odev2uretilensayi);
                Console.WriteLine("{0}. kere denediniz ve sayıyı tahmin ettiniz", odev2tahmin);
            }
            Console.ReadLine();

            /*kullanıcıyı do while içerisine alıp ve kullanıcı adı ile password soran
            kullanıcı adı : Demo Şifre : Demo eğer kullanıcı bu değerleri bilirse döngüden çıkıp ve
            başarılı yazan eğer yanlış giriş yapıyorsa do while ile ilgili değerleri sormaya devam
            eden uygulama  */
            {
                string kullaniciadi = string.Empty;
                string sifre = string.Empty;
                int sayac = 0;
                do
                {
                    if (sayac > 0)
                        Console.WriteLine("Kullanıcı adı veya şifre değerlerinizden birisi hatalı");
                    Console.WriteLine("kullanıcı adını girin ");
                    kullaniciadi = Console.ReadLine();
                    Console.WriteLine("şifre girişi yapınız");
                    sifre = Console.ReadLine();
                    sayac++;
                } while (kullaniciadi.ToLower() != "demo" || sifre.ToLower() != "demo");
                Console.WriteLine("Başarılı kullanıcı girişi");
            }
            Console.ReadLine();
        }




    }
}
