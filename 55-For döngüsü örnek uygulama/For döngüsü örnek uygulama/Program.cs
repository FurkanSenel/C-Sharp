using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace For_döngüsü_örnek_uygulama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ekran üzerinde 1 - 10 arasındaki değerleri ekran üzerinde yazdırma 
            for(int i = 1; i<=10; i++)
            {
                Console.WriteLine(i+" .");
            }
            Console.ReadLine();
            #endregion
            Console.Clear();

            #region 1 - 100 arasındaki tek sayıları ekran üzerinde yazdırma
            for (int a = 1; a <= 100; a += 2)
            {
                Console.WriteLine(a+" - tek sayıdır.");
            }
            Console.ReadLine();
            #endregion
            Console.Clear();

            #region 1 - 100 arasındaki çift sayıları ekran üzerinde yazdırma
            for (int sayac = 1; sayac<=100; sayac++)
            {
                if(sayac % 2 == 0)
                {
                    Console.WriteLine(sayac+ " - çift sayıdır.");
                }
            }
            Console.ReadLine();
            #endregion
            Console.Clear();

            #region 1 - 100 arasındaki çift sayıların toplamını ekran üzerinde yazdırma
            int toplam = 0;
            for(int sayac = 1; sayac<=100; sayac++)
            {
                if(sayac % 2 == 0)
                {
                    toplam += sayac;
                }
                Console.WriteLine("1 ile 100 arasındaki çift sayıların toplamı : "+ toplam);
            }
            #endregion
            Console.ReadLine();
            Console.Clear();

            #region kullanıcı ekran üzerinden bir sayı girişi yapacak. (5) girilen sayının faktöriyel hesabını ekrana yazdırma
            string kullaniciGelenDeger = string.Empty;
            int kullaniciDegerInt = 0;
            int faktoriyelHesapla = 1;
            Console.WriteLine("Lütfen faktöriyel hesabı yapmak istediğiniz değeri ekrana yazın.");
            kullaniciGelenDeger = Console.ReadLine();
            kullaniciDegerInt = int.Parse(kullaniciGelenDeger);
            for(int i = kullaniciDegerInt; i > 1; i--)
            {
                faktoriyelHesapla = faktoriyelHesapla * i;
            }
            Console.WriteLine("{0} değerin faktöriyel sonucu : {1}", kullaniciGelenDeger, faktoriyelHesapla);
            #endregion
            Console.ReadLine();
        }
    }
}
