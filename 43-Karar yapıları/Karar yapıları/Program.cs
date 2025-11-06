using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //öğrencinin notu 50'den büyükse başarılı, değilse başarısız yazdıran program çıktısını
            //kodlayınız.

            int not1 = 75;

            if (not1 > 50)
            {
                Console.WriteLine("öğrenci başarılı");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("öğrenci başarısız");
                Console.ReadLine();
            }

            //bir öğrencinin notu 50'den büyükse A, 50'den küçükse F yazdıran programı kodlayınız.

            int not2 = 40;

            if (not2 > 50)
            {
                Console.WriteLine("A");
                Console.ReadLine();

            }
            else
            {
                Console.WriteLine("F");
                Console.ReadLine();
            }

            //bir insansız hava aracının uzunluğu 50 metreden büyükse Büyük İHA, 50 metreden küçükse
            //Küçük İHA yazdıran programı kodlayınız.

            int uzunluk = 60;

            if (uzunluk > 50)
            {
                Console.WriteLine("Büyük İHA");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Küçük İHA");
                Console.ReadLine();
            }

            //Else if yapısı
            //1-İf blokları çalışırsa diğer blokları çalıştırmadan geçer.
            //2-Else if çalışırsa diğerleri çalışmaz.

            //Kullanıcıdan 3 tane not alan ve bu notların ortalamasını bulan ve ortalaması eğer 80-100
            //arasındaysa A+ yazdıran 60-80 arasındaysa A yazdıran 40-60 arasındaysa B+ yazdıran 40'dan
            //küçükse F yazdıran örneğin kod parçalarını yazınız.

            Console.WriteLine("Lütfen notlarınızı giriniz:");
            int birinci_not = Convert.ToInt32(Console.ReadLine());
            int ikinci_not = Convert.ToInt32(Console.ReadLine());
            int ucuncu_not = Convert.ToInt32(Console.ReadLine());
            int sonuc = (birinci_not + ikinci_not + ucuncu_not) / 3;

            if (sonuc >= 80 && sonuc <= 100)
            {
                Console.WriteLine("A+");
                Console.ReadLine();
            }
            else if (sonuc >= 60 && sonuc <= 80)
            {
                Console.WriteLine("A");
                Console.ReadLine();
            }
            else if (sonuc >= 40 && sonuc <= 60)
            {
                Console.WriteLine("B+");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("F");
                Console.ReadLine();
            }

            //Bir öğrencinin dersten 50 ve üstünde not aldığında dersten geçtiği
            //50'nin altında alırsa kaldığı programı kodlayınız.

            Console.WriteLine("öğrencinin aldığı not: ");
            int not = Convert.ToInt32(Console.ReadLine());

            if (not >= 50)
            {
                Console.WriteLine("Dersten geçti");
                Console.ReadLine();
            }
            else if (not < 50)
            {
                Console.WriteLine("Dersten kaldı");
                Console.ReadLine();
            }

            //Mini ATM uygulaması
            //ATM'de kullanıcıya nasıl bir işlem yapılması istenilen soru sorulacak.
            //1-Bakiye görüntüleme
            //2-Para çekme
            //3-Para yatırma
            //4-Borç görüntüleme
            //5-q'ya basarsa çıkış yaptırma

            int bakiye = 1000;
            int borc = 250;

            Console.WriteLine("yapmak istediğiniz işlemi seçin");
            string secim = Console.ReadLine();

            if (secim == "1")
            {
                Console.WriteLine("şuanki bakiye: " + bakiye);
                Console.ReadLine();
            }
            else if (secim == "2")
            {
                Console.WriteLine("çekmek istediğiniz tutar");
                int cekilecek_tutar = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("kalan bakiyeniz: " + (bakiye - cekilecek_tutar));
                Console.ReadLine();


            }
            else if (secim == "3")
            {
                Console.WriteLine("yatırmak istediğiniz para tutarı");
                int yatirilacak_para = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("şuanki bakiyeniz: " + (bakiye + yatirilacak_para));
                Console.ReadLine();
            }
            else if (secim == "4")
            {
                Console.WriteLine("borcunuz: " + borc + " TL");
                Console.ReadLine();

            }
            else if (secim == "q")
            {
                Console.WriteLine("ATM'den çıkış yapılıyor...");
                Console.WriteLine("iyi günler..");
                Console.ReadLine();

            }
            else
            {
                Console.WriteLine("yapmak istediğiniz işlemi geçerli bir değer girerek belirtiniz.");
                Console.ReadLine();
            }


            //Beden kitle uygulaması
            //Beden kitle indeksi = kilo/boy*boy
            //beden kitle indeksi 17'e eşit veya düşükse zayıf
            //17 ile 22 arasındaysa normal
            //22 ile 27 arasındaysa kilolu
            //27'den büyükse obez yazdıran program parçasını kodlayınız.

            Console.WriteLine("kilonuzu giriniz");
            int kilo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("boyunuzu giriniz");
            double boy = Convert.ToDouble(Console.ReadLine());
            double bki = kilo / (boy * boy);

            if (bki <= 16)
            {
                Console.WriteLine("indeks zayıf");
                Console.ReadLine();
            }
            else if (bki >= 17 && bki <= 22)
            {
                Console.WriteLine("indeks normal");
                Console.ReadLine();
            }
            else if (bki >= 23 && bki <= 27)
            {
                Console.WriteLine("indeks kilolu");
                Console.ReadLine();

            }
            else if (bki > 27)
            {
                Console.WriteLine("indeks obez");
                Console.ReadLine();
            }

            //Bir insansız hava aracının kalkış hızına göre 
            //1 ile 30 saniye arasında kalkıyorsa hızlı kalkıyor.
            //30 ile 40 saniye arasında kalkıyorsa normal kalkıyor
            //40 ile 55 saniye arasında kalkıyorsa yavaş kalkıyor.
            //55 ile 65 saniye arasında kalkıyorsa yetersiz.
            //65 saniyeden fazla sürüyorsa bozuk yazdıran programı yazınız.

            Console.WriteLine("insansız hava aracının kalkış süresi: ");
            int hız = Convert.ToInt32(Console.ReadLine());

            if (hız >= 1 && hız <= 30)
            {
                Console.WriteLine("insansız hava aracı hızlı kalkıyor.");
                Console.ReadLine();
            }
            else if (hız >= 31 && hız <= 40)
            {
                Console.WriteLine("insansız hava aracı normal kalkıyor");
                Console.ReadLine();
            }
            else if (hız >= 41 && hız <= 55)
            {
                Console.WriteLine("insansız hava aracı yavaş kalkıyor");
                Console.ReadLine();
            }
            else if (hız >= 56 && hız <= 65)
            {
                Console.WriteLine("insansız hava aracı hız bakımından yetersiz");
                Console.ReadLine();
            }
            else if (hız > 65)
            {
                Console.WriteLine("insansız hava aracı bozuk");
                Console.ReadLine();
            }


//Ternary Operatörü
//değişken = (koşul)? dogru_durum:yanlis_durum;

int a = Convert.ToInt32(Console.ReadLine());
string Metin = a == 53?"Gidiş yönü Rize'ye": "Gidiş yönü farklı bir yer";
Console.WriteLine(Metin);


{
//Switch ile
Console.Write("Haftanın Kaçıncı Günü: ");
int a = Convert.ToInt32(Console.ReadLine());
switch (a)
{
    case 1:
        Console.WriteLine("Pazartesi");
        break;
    case 2:
        Console.WriteLine("Salı");
        break;
    case 3:
        Console.WriteLine("Çarşamba");
        break;
    case 4:
        Console.WriteLine("Perşembe");
        break;
    case 5:Console.WriteLine("Cuma");
        break;
    case 6:
        Console.WriteLine("Cumartesi");
        break;
    case 7:
        Console.WriteLine("Pazar");
        break;
    default:
        Console.WriteLine("Geçersiz Gün!");
        break;

}

}

Console.Write("Birinci Sayı: ");
int a = Convert.ToInt32(Console.ReadLine());
Console.Write("İkinci Sayı: ");
int b = Convert.ToInt32(Console.ReadLine());
if (a > b)
{
    Console.WriteLine("Girdiğiniz Büyük Sayı: {0}", a);
    Console.WriteLine("Girdiğiniz Küçük Sayı: {0}", b);
}
else if (b > a)
{
    Console.WriteLine("Girdiğiniz Büyük Sayı: {0}", b);
    Console.WriteLine("Girdiğiniz Küçük Sayı: {0}", a);
}
else
{
    Console.WriteLine("Girilen iki sayı eşittir: {0}", a);
}


        }
    }
}
