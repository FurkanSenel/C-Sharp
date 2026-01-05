using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Problemler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //C# denklem ve problemleri

            //bir öğrencinin aldığı vize notunun %40'ı, final notunun ise %60'ı alınıyor. öğrencinin not
            //ortalamasını bulan program.
            {
                Console.WriteLine("vize notu : ");
                int not1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("final notu : ");
                int not2 = Convert.ToInt32(Console.ReadLine());
                double vize = not1 * 0.4;
                double final = not2 * 0.6;
                double ortalama = (vize + final);
                Console.WriteLine("not ortalaması : " + ortalama);
                Console.ReadLine();
            }
            //bir öğrencinin aldığı vize notunun %40'ı, final notunun ise %60'ı alınıyor. öğrencinin not
            //ortalaması 50, final notu ise 60 ve üzerindeyse öğrenci geçiyor, altındaysa kalıyor.
            //öğrencinin not ortalamasını, geçtiğini ya da kaldığını bulan program.
            {
                Console.WriteLine("vize notu : ");
                int vize1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("final notu : ");
                int final1 = Convert.ToInt32(Console.ReadLine());
                double vizenot = vize1 * 0.4;
                double finalnot = final1 * 0.6;
                double not_ortalama = (vizenot + finalnot);
                Console.WriteLine("not ortalaması : " + not_ortalama);
                if (not_ortalama >= 50 && final1 >= 60)
                {
                    Console.WriteLine("Geçme durumu : Öğrenci geçti.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Geçme durumu : Öğrenci kaldı.");
                    Console.ReadLine();
                }
            }
            //ax^2+bx+c şeklinde olan denklemin köklerini bulan program.
            //delta = b^2-4ac
            //delta < 0 ise denklemin reel bir kökü yoktur.
            //delta = 0 ise denklemin 1 tane reel kökü vardır.
            //delta > 0 ise denklemin birbirinden farklı 2 tane reel kökü vardır.
            {
                Console.WriteLine("a değerini giriniz : ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("b değerini giriniz : ");
                double b = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("c değerini giriniz : ");
                double c = Convert.ToDouble(Console.ReadLine());
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                {
                    Console.WriteLine("denklemin kökü yoktur.");
                    Console.ReadLine();
                }
                else if (delta == 0)
                {
                    double kok = (-1 * b) / (2 * a);
                    Console.WriteLine("denklemin kökü : " + kok);
                    Console.ReadLine();
                }
                else
                {
                    double kok1 = (-1 * b - Math.Sqrt(delta)) / (2 * a);
                    double kok2 = (-1 * b + Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine("denklemin kökleri : " + kok1);
                    Console.WriteLine("denklemin kökleri : " + kok2);
                    Console.ReadLine();
                }
            }
            //dairenin alanını bulan program
            {
                const double pi = 3.14;
                Console.WriteLine("yarıçapı giriniz : ");
                int r = Convert.ToInt32(Console.ReadLine());
                double alan = pi * r * r;
                Console.WriteLine("çemberin alanı : " + alan);
                Console.ReadLine();
            }
            //klavyeden girilen sayının karesini alan program
            {
                Console.WriteLine("klavyeden sayı girin.");
                int klavye_sayi = Convert.ToInt32(Console.ReadLine());
                int karesi = klavye_sayi * klavye_sayi;
                Console.WriteLine("klavyeden girilen sayının karesi : " + karesi);
                Console.ReadLine();
            }
            //klavyeden girilen sayının küpünü bulan program
            {
                Console.WriteLine("klavyeden girilen sayı.");
                int sayiküp = Convert.ToInt32(Console.ReadLine());
                int küpsayi = sayiküp * sayiküp * sayiküp;
                Console.WriteLine("klavyeden girilen sayının küpü : " + küpsayi);
                Console.ReadLine();
            }
            //klavyeden girilen iki sayının toplamını bulan program
            {
                Console.WriteLine("klavyeden birinci sayıyı giriniz : ");
                int ilksayi = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("klavyeden ikinci sayıyı giriniz : ");
                int ikincisayi = Convert.ToInt32(Console.ReadLine());
                int toplamsayi = ilksayi + ikincisayi;
                Console.WriteLine("sayıların toplamı : " + toplamsayi);
                Console.ReadLine();
            }
            //dikdörtgenler prizmasının yüzey alanını bulan program
            //yüzey alanı formülü = 2*(a*b+a*c+b*c)
            {
                Console.WriteLine("dikdörtgenler prizmasının a kenarı : ");
                double a_kenar = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("dikdörtgenler prizmasının b kenarı : ");
                double b_kenar = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("dikdörtgenler prizmasının c kenarı : ");
                double c_kenar = Convert.ToDouble(Console.ReadLine());
                double yuzey_alan = 2 * (a_kenar * b_kenar + a_kenar * c_kenar + b_kenar * c_kenar);
                Console.WriteLine("dikdörtgenler prizmasının yüzey alanı : " + yuzey_alan);
                Console.ReadLine();
            }
            //üçgenin alanını bulan program
            //üçgen alan formülü = taban * yükseklik / 2
            {
                Console.WriteLine("üçgenin tabanı : ");
                int taban = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("üçgenin yüksekliği : ");
                int yukseklik = Convert.ToInt32(Console.ReadLine());
                int ucgen_alani = (taban * yukseklik) / 2;
                Console.WriteLine("üçgenin alanı : " + ucgen_alani);
                Console.ReadLine();
            }
            //kenar uzunlukları farklı üçgenin çevresini bulan program
            {
                Console.WriteLine("üçgenin a kenarının uzunluğu : ");
                int a_uzunluk = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("üçgenin b kenarının uzunluğu : ");
                int b_uzunluk = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("üçgenin c kenarının uzunluğu : ");
                int c_uzunluk = Convert.ToInt32(Console.ReadLine());
                int ucgen_uzunluk = a_uzunluk + b_uzunluk + c_uzunluk;
                Console.WriteLine("üçgenin çevresi : " + ucgen_uzunluk);
                Console.ReadLine();
            }

//Örnek - Kullanıcıdan Veri Alarak dikdörtgen Alan ve Çevre Hesaplama:
{
Console.Write("Kısa Kenarı Giriniz: ");
double kisa = Convert.ToDouble(Console.ReadLine());
Console.Write("Uzun Kenarı Giriniz: ");
double uzun = Convert.ToDouble(Console.ReadLine());
double alan = kisa * uzun;
double cevre = (kisa + uzun) * 2;
Console.WriteLine("Alan: {0}", alan);
Console.WriteLine("Çevre: {0}", cevre);

//Dikdörtgenin alanı = kısa * uzun
//Dikdörtgenin çevresi = (kısa + uzun) * 2
}

            //silindir alanını bulan program
            //2*3.14*(r+h)
            {
                Console.WriteLine("silindirin yarıçap uzunluğu:");
                double yari_cap = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("silindirin yükseklik uzunluğu:");
                double yukseklik_ = Convert.ToInt32(Console.ReadLine());
                double alan_ = 2 * 3.14 * yari_cap * (yari_cap + yukseklik_);
                Console.WriteLine("silindirin alanı:" + alan_);
                Console.ReadLine();
            }
            //klavyeden girilen üç sayının aritmetik ortalamasını bulan program
            {
                Console.WriteLine("klavyeden girilen birinci sayı:");
                double sayi_1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("klavyeden girilen ikinci sayı:");
                double sayi_2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("klavyeden girilen üçüncü sayı:");
                double sayi_3 = Convert.ToDouble(Console.ReadLine());
                double artmet = (sayi_1 + sayi_2 + sayi_3) / 3;
                Console.WriteLine("klavyeden girilen 3 sayının aritmetik ortalaması :" + artmet);
                Console.ReadLine();
            }
            //kullanıcıdan alınan iki sayının aritmetik ortalamasını bulan program
            {
                Console.WriteLine("ilk sayı:");
                int ilk_sayi1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("ikinci sayı:");
                int ikinci_sayi2 = Convert.ToInt32(Console.ReadLine());
                double artmetik_o = (ilk_sayi1 + ikinci_sayi2) / 2;
                Console.WriteLine("iki sayının aritmetik ortalaması :" + artmetik_o);
                Console.ReadLine();
            }
            //5, -12 ve 124'ün mutlak değerini alan program
            {
                double mutlak_d1 = 5;
                double mutlak_d2 = -12;
                double mutlak_d3 = 124;
                Console.WriteLine(Math.Abs(mutlak_d1));
                Console.WriteLine(Math.Abs(mutlak_d2));
                Console.WriteLine(Math.Abs(mutlak_d3));
                Console.ReadLine();

            }
            //2, -7 ve 14 sayılarının kare köklerini alıp aritmetik ortalamasını bulan program
            {
                int ilk_kare1 = 2;
                int ilk_kare2 = 25;
                int ilk_kare3 = 100;
                Console.WriteLine(Math.Sqrt(ilk_kare1));
                Console.WriteLine(Math.Sqrt(ilk_kare2));
                Console.WriteLine(Math.Sqrt(ilk_kare3));
                double karee_1 = (Math.Sqrt(ilk_kare1));
                double karee_2 = (Math.Sqrt(ilk_kare2));
                double karee_3 = (Math.Sqrt(ilk_kare3));
                double artmeti_ort = (karee_1 + karee_2 + karee_3) / 3;
                Console.WriteLine(artmeti_ort);
                Console.ReadLine();
            }
            //100, 280 ve 350 sayılarının kareköklerinin toplamını bulan program
            {
                int koksayi1 = 100;
                int koksayi2 = 280;
                int koksayi3 = 350;
                double karekoksayi1 = (Math.Sqrt(koksayi1));
                double karekoksayi2 = (Math.Sqrt(koksayi2));
                double karekoksayi3 = (Math.Sqrt(koksayi3));
                double karekoktoplam = karekoksayi1 + karekoksayi2 + karekoksayi3;
                Console.WriteLine(karekoktoplam);
                Console.ReadLine();
            }
            //-40, 60 ve 120 sayılarının mutlak değerlerinin toplamını bulan program
            {
                int mutlaksayi1 = -40;
                int mutlaksayi2 = 60;
                int mutlaksayi3 = 120;
                int mutlakalinmis1 = Math.Abs(mutlaksayi1);
                int mutlakalinmis2 = Math.Abs(mutlaksayi2);
                int mutlakalinmis3 = Math.Abs(mutlaksayi3);
                int mutlaktoplam = mutlakalinmis1 + mutlakalinmis2 + mutlakalinmis3;
                Console.WriteLine(mutlaktoplam);
                Console.ReadLine();
            }
            //kullanıcıdan alınan n+2 değerli iki ardışık sayının toplamını bulan program
            {
                Console.WriteLine("kullanıcıdan alınan birinci n sayı");
                int birinciardisik = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("n+2 ikinci ardışık sayı");
                Console.WriteLine(birinciardisik + 2);
                int ikinciardisik = Convert.ToInt32(birinciardisik + 2 + (Console.ReadLine()));
                int toplamardisik = birinciardisik + ikinciardisik;
                Console.WriteLine("iki ardışık sayının toplamı : " + toplamardisik);
                Console.ReadLine();
            }
            //kullanıcıdan alınan 2n+1 değerli üç ardışık sayının toplamını bulan program
            {
                Console.WriteLine("kullanıcıdan alınan birinci n sayı");
                int nolanardisik = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("2n+1 ikinci ardışık sayı");
                Console.WriteLine(2 * nolanardisik + 1);
                int n2olanardisik = Convert.ToInt32(2 * nolanardisik + 1 + (Console.ReadLine()));
                Console.WriteLine("2n+1 olan üçüncü ardışık sayı");
                Console.WriteLine(2 * n2olanardisik + 1);
                int n3olanardisik = Convert.ToInt32(2 * n2olanardisik + 1 + (Console.ReadLine()));
                int nlerintoplami = nolanardisik + n2olanardisik + n3olanardisik;
                Console.WriteLine("üç ardışık sayının toplamı : " + nlerintoplami);
                Console.ReadLine();
            }
            //kullanıcının girdiği n sayıya kadar olan tüm 1'den n'e kadar olan tam sayıların toplamını bulan program
            {
                Console.WriteLine("sayı giriniz : ");
                int girilenardisiksayi = Convert.ToInt32(Console.ReadLine());
                int toplamdeger = 0;
                for (int iiiii = 1; iiiii <= girilenardisiksayi; iiiii++)
                {
                    toplamdeger += iiiii;
                }
                Console.WriteLine("n'e kadar olan sayıların toplamı : " + toplamdeger);
                Console.ReadLine();
            }
            //10, 20 ve 40 sayılarının karelerini alıp toplayan program
            {
                int karesayi1 = 10 * 10;
                int karesayi2 = 20 * 20;
                int karesayi3 = 40 * 40;
                int toplamkaresayi = karesayi1 + karesayi2 + karesayi3;
                Console.WriteLine(toplamkaresayi);
                Console.ReadLine();
            }
            //-25, 25, 4 ve -12 sayılarının karelerini bulup toplayan program
            {
                int ilkkaresayi = -25 * -25;
                int ikincikaresayi = 25 * 25;
                int ucuncukaresayi = 4 * 4;
                int dorduncukaresayi = -12 * -12;
                int karesayitoplam = ilkkaresayi + ikincikaresayi + ucuncukaresayi + dorduncukaresayi;
                Console.WriteLine(karesayitoplam);
                Console.ReadLine();
            }
            //10 metreküp hacmi olan 20 kilo kütlesi olan cismin yoğunluğunu bulan program
            {
                int cisimhacmi = 10;
                int kutlecisim = 20;
                int yogunlukcisim = kutlecisim / cisimhacmi;
                Console.WriteLine("cismin yoğunluğu : " + yogunlukcisim);
                Console.ReadLine();
            }
            //üslü sayı problemleri
            //2'nin üst sayı değerlerinin 100 den küçük olanları sırasıyla yazdıran program
            {
                for (int us = 2; us < 100; us *= 2)
                {
                    Console.WriteLine("2'nin 100'den küçük üsleri : " + us);
                    Console.ReadLine();
                }
            }
            //3'ün üst sayı değerlerinin 200 den küçük olanları sırasıyla yazdıran program
            for (int us2 = 3; us2 < 200; us2 *= 3)
            {
                Console.WriteLine("3'ün üsleri : " + us2);
                Console.ReadLine();
            }
            //3 üzeri 1,2,..5'a kadar olan ardışık sayıların toplamını bulan program (Math.Pow olmadan)
            {
                int sayac2 = 0;
                for (int us3 = 3; us3 <= 243; us3 *= 3)
                {
                    Console.WriteLine("3'ün üsleri : " + us3);
                    int ardisiktoplasayi1 = sayac2 += us3;
                    Console.WriteLine("ardışık sayıların toplamı : " + ardisiktoplasayi1);
                    Console.ReadLine();
                }
            }
            //3 üzeri 1,2,..5'a kadar olan ardışık sayıların toplamını bulan program (Math.Pow ile)
            {
                int sayac3 = 0;
                double usluifade12 = Math.Pow(3, 5);
                for (int us4 = 3; us4 <= usluifade12; us4 *= 3)
                {
                    Console.WriteLine("3'ün üsleri : " + us4);
                    int ardisiktoplasayi2 = sayac3 += us4;
                    Console.WriteLine("ardışık sayıların toplamı : " + ardisiktoplasayi2);
                }
                Console.ReadLine();
            }
            //math.pow ile 4 üzeri 5
            {
                double uslusayitaban12 = 4;
                double uslusayius = 5;
                double uslusayisonuc = Math.Pow(uslusayitaban12, uslusayius);
                Console.WriteLine("4 üzeri 5 sonucu : " + uslusayisonuc);
                Console.ReadLine();
            }
            //2 üzeri 8 ile 5 üzeri 9 sayılarının toplamını bulan program
            {
                double uslusayitaban2 = 2;
                double uslusayius2 = 8;
                double uslusayitaban3 = 5;
                double uslusayius3 = 9;
                double uslusayiysys1 = Math.Pow(uslusayitaban2, uslusayius2);
                double uslusayiysys2 = Math.Pow(uslusayitaban3, uslusayius3);
                Console.WriteLine("sayıların toplamı : " + uslusayiysys1 + uslusayiysys2);
                Console.ReadLine();
            }
            //Random komutu ile problem
            //random() fonksiyonu kullanılır. Random olarak atanan değerle birlikte Next() fonksiyonu
            //kullanılır.

            //81 ilin plakalarından bir tanesini rastgele seçen program
            {
                Random rastgele = new Random();
                int plaka = rastgele.Next(1, 81);
                Console.WriteLine("rastgele seçilen şehrin plaka kodu : " + plaka);
                Console.ReadLine();
            }
            //rastgele atılan çift zarda gelen sayıları bulan program
            {
                Random zarat = new Random();
                int atilanzar = zarat.Next(1, 6);
                int atilanzar2 = zarat.Next(1, 6);
                Console.WriteLine("ilk zarda gelen sayı : " + atilanzar);
                Console.WriteLine("ikinci zarda gelen sayı : " + atilanzar2);
                Console.ReadLine();
            }
            //20 elemanlı diziye rastgele -100 ile +100 arası sayılar atan ve daha sonra dizinin elemanlarını,
            //pozitif sayı adetini, negatif sayı adetini ve işaretsiz sayı adetini ekranda gösteren program
            {
                int[] sayidizi = new int[20];
                int pozitif = 0;
                int negatif = 0;
                int notr = 0;
                Random rng1 = new Random();
                for (int iii = 0; iii < 20; iii++)
                {
                    sayidizi[iii] = rng1.Next(-100, 100);
                }
                foreach (int x in sayidizi)
                {
                    if (x > 0)
                    {
                        pozitif++;
                    }
                    else if (x < 0)
                    {
                        negatif++;
                    }
                    else
                    {
                        notr++;
                    }
                }
                Console.WriteLine("pozitif sayı adedi : " + pozitif);
                Console.WriteLine("negatif sayı adedi : " + negatif);
                Console.WriteLine("işaretsiz sayı adedi : " + notr);
                Console.ReadLine();
            }
            //şehir isimlerinin yazılı olduğu dizide rastgele şehir seçen program
            {
                Random rastsehir = new Random();
                string[] sehirler = { "İstanbul", "Ankara", "Samsun", "Tokat", "Erzurum", "İzmir", "Manisa", "Konya" };
                int secilensehir = rastsehir.Next(0, sehirler.Length);
                Console.WriteLine("seçilen şehir numarası : " + secilensehir);
                Console.WriteLine("seçilen şehir : " + (sehirler[secilensehir]));
                Console.ReadLine();
            }
            //rastgele 4 haneli bir sayı yazdıran program
            {
                Random sayiyaz = new Random();
                int dorthanesayi = sayiyaz.Next(1000, 9999);
                Console.WriteLine("rastgele yazılan dört haneli sayı : " + dorthanesayi);
                Console.ReadLine();
            }
            //rastgele sayı yazan program
            {
                Random yazilansayi = new Random();
                int rastgeleyazisayi = yazilansayi.Next();
                Console.WriteLine("rastgele yazılan sayı : " + rastgeleyazisayi);
                Console.ReadLine();
            }
            //1'den 5'e kadar olan sayıların çarpım tablosunu oluşturan program
            {
                for (int abcd = 1; abcd <= 10; abcd++)
                {
                    for (int abc = 1; abc <= 5; abc++)
                    {
                        Console.WriteLine("{0}*{1}={2}", abc, abcd, (abc * abcd));
                    }
                    Console.WriteLine();
                }
                Console.ReadLine();
            }
            //klavyeden girilen sayının hangi güne ait olduğunu bulan program(switch case ile)
            {
                Console.WriteLine("bir sayı girin : ");
                int haftagun = Convert.ToInt32(Console.ReadLine());
                switch (haftagun)
                {
                    case 1: Console.WriteLine("pazartesi"); break;
                    case 2: Console.WriteLine("salı"); break;
                    case 3: Console.WriteLine("çarşamba"); break;
                    case 4: Console.WriteLine("perşembe"); break;
                    case 5: Console.WriteLine("cuma"); break;
                    case 6: Console.WriteLine("cumartesi"); break;
                    case 7: Console.WriteLine("pazar"); break;

                    default: Console.WriteLine("haftada bu sayıya ait bir gün yok"); break;
                }
                Console.ReadLine();
            }
            //faktöriyel problemleri
            //girilen n sayının faktöriyelini bulan program
            {
                Console.WriteLine("sayı giriniz : ");
                double faktoriyelsayi = Convert.ToDouble(Console.ReadLine());
                double faktoriyel = 1;
                for (int aaaa = 1; aaaa <= faktoriyelsayi; aaaa++)
                {
                    faktoriyel = faktoriyel * aaaa;
                }
                Console.WriteLine("girilen sayı : " + faktoriyelsayi);
                Console.WriteLine("girilen sayının faktöriyeli : " + faktoriyel);
                Console.ReadLine();
            }
            //10! sayısının sonucunu bulan program
            {
                int faktoriyel2 = 1;
                for (int a4444 = 1; a4444 <= 10; a4444++)
                {
                    int faktoriyel3 = faktoriyel2 *= a4444;
                    Console.WriteLine("10 sayısının faktöriyeli : " + faktoriyel3);
                }
                Console.ReadLine();
            }
            //girilen n sayının faktöriyelini bulan program(While döngüsü ile)
            {
                Console.WriteLine("n sayısı : ");
                double girilennsayi = Convert.ToDouble(Console.ReadLine());
                double girilennsayifaktoriyel = 1;
                while (girilennsayi > 0)
                {
                    girilennsayifaktoriyel *= girilennsayi;
                    girilennsayi--;
                }
                Console.WriteLine("girilen n sayısının faktöriyeli : " + girilennsayifaktoriyel);
                Console.ReadLine();
            }
            //kullanıcı tarafından girilen bir sayının asal olup olmadığını bulan program
            {
                int asalsayac = 0;
                Console.WriteLine("sayı girin : ");
                double asalsayii = Convert.ToDouble(Console.ReadLine());
                for (int iasal = 1; iasal <= asalsayii; iasal++)
                {
                    if (asalsayii % iasal == 0)
                    {
                        asalsayac++;
                    }
                }
                if (asalsayac == 2)
                {
                    Console.WriteLine("girilen " + asalsayii + " sayısı asal sayıdır.");
                }
                else
                {
                    Console.WriteLine("girilen " + asalsayii + " sayısı asal sayı değildir.");
                }
                Console.ReadLine();
            }
            //kullanıcı tarafından girilen sayının çift yada tek olduğunu bulan program
            {
                Console.WriteLine("bir sayı girin : ");
                double tekciftsayi = Convert.ToDouble(Console.ReadLine());
                if (tekciftsayi % 2 == 0)
                {
                    Console.WriteLine("girilen " + tekciftsayi + " sayısı çift sayıdır.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("girilen " + tekciftsayi + " sayısı tek sayıdır.");
                    Console.ReadLine();
                }
            }
            //kullanıcının girdiği n sayısının 1'den n'e kadar olan çift ve tek sayıların toplamını bulan
            //program
            {
                int ciftsayac = 0;
                int teksayac = 0;
                Console.WriteLine("n sayısı giriniz : ");
                int ardisiktekcift = Convert.ToInt32(Console.ReadLine());
                for (int ii66 = 1; ii66 <= ardisiktekcift; ii66++)
                {
                    if (ii66 % 2 == 0)
                    {
                        ciftsayac += ii66;
                    }
                    else
                    {
                        teksayac += ii66;
                    }
                }
                Console.WriteLine("çift sayıların toplamı : " + ciftsayac);
                Console.WriteLine("tek sayıların toplamı : " + teksayac);
                Console.ReadLine();
            }
            //KDV problemi
            //girilen fiyatın %40 KDV'sini alan program
            {
                Console.WriteLine("fiyat girin : ");
                int fiyat = Convert.ToInt32(Console.ReadLine());
                int kdvfiyat = (fiyat * 40) / 100 + fiyat;
                Console.WriteLine("KDV'li fiyat : " + kdvfiyat);
                Console.ReadLine();
            }
            //girilen tam sayının pozitif yada negatif olduğunu bulan program
            {
                Console.WriteLine("sayı girin : ");
                int pozitifnegatifsayi = Convert.ToInt32(Console.ReadLine());
                if (pozitifnegatifsayi > 0)
                {
                    Console.WriteLine("sayı pozitiftir.");
                }
                else if (pozitifnegatifsayi < 0)
                {
                    Console.WriteLine("sayı negatiftir.");
                }
                else
                {
                    Console.WriteLine("sayı sıfıra eşittir.");
                }
                Console.ReadLine();
            }
            //vücut kitle endeksini bulan program
            //kilo/boy^2
            //(18'den küçük zayıf,18-25 normal, 26-30 kilolu, 30'dan fazla ise obezite)
            {
                Console.WriteLine("boyu girin : ");
                double boy = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("kiloyu girin : ");
                double kilo = Convert.ToDouble(Console.ReadLine());
                double bedenkitle = kilo / (boy * boy);
                if (bedenkitle < 18)
                {
                    Console.WriteLine("zayıf");
                    Console.ReadLine();
                }
                else if (bedenkitle >= 18 && bedenkitle <= 25)
                {
                    Console.WriteLine("normal");
                    Console.ReadLine();
                }
                else if (bedenkitle >= 26 && bedenkitle <= 30)
                {
                    Console.WriteLine("kilolu");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("obezite");
                    Console.ReadLine();
                }
            }
            //girilen yılın artık yıl olup olmadığını bulan program
            {
                Console.WriteLine("yılı girin : ");
                int yil = Convert.ToInt32(Console.ReadLine());
                if (yil % 4 == 0 && yil % 100 != 0)
                {
                    Console.WriteLine("artık yıldır şubat 29 gündür.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("artık yıl değildir.");
                    Console.ReadLine();
                }
            }
            //1'den 10'a kadar olan sayıların 4 haricinde kalan sayıların küçükten büyüğe
            //sırası ile yazıldığı program
            {
                for (int conttt = 1; conttt <= 10; conttt++)
                {
                    if (conttt == 4)
                    {
                        continue;
                    }
                    Console.WriteLine(conttt);
                }
                Console.ReadLine();
            }
            //asal çarpanlara ayırma
            {
                int asalcarpan = 2;
                Console.WriteLine("bir sayı girin : ");
                double carpanasal = Convert.ToDouble(Console.ReadLine());
                while (carpanasal != 1)
                {
                    if (carpanasal % asalcarpan == 0)
                    {
                        Console.WriteLine("{0} ", asalcarpan);
                        carpanasal /= asalcarpan;
                    }
                    else
                        asalcarpan++;
                }
                Console.WriteLine();
                Console.ReadLine();
            }
            //while döngüsü ile girilen sayıyı tersten yazdıran program
            {
                Console.WriteLine("sayı girin : ");
                int terssayi = Convert.ToInt32(Console.ReadLine());
                int rakam;
                while (terssayi > 0)
                {
                    rakam = terssayi % 10;
                    Console.Write(rakam);
                    terssayi /= 10;
                }
                Console.ReadLine();
            }
            //girilen 5 elemanlı diziyi tersten yazdıran program
            {
                int[] tersdizi = new int[5];
                for (int tersdizii = 0; tersdizii < tersdizi.Length; tersdizii++)
                {
                    Console.WriteLine("Dizinin " + (tersdizii + 1) + ". elemanını girin : ");
                    tersdizi[tersdizii] = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("elemanların tersten yazılışı");
                for (int tersdizii = (tersdizi.Length - 1); tersdizii >= 0; tersdizii--)
                {
                    Console.WriteLine("Dizinin " + (tersdizi.Length - tersdizii) + ".elemanını = " + tersdizi[tersdizii]);
                }
                Console.ReadLine();
            }
            //kullanıcı tarafından girilen iki sayının arasındaki sayıların toplamını yazdıran program
            {
                int ilksayacc = 0;
                Console.WriteLine("1.sayı : ");
                int sayıilk = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("2.sayı : ");
                int sayıiki = Convert.ToInt32(Console.ReadLine());
                for (int illl = sayıilk; illl < sayıiki; illl++)
                {
                    ilksayacc += illl;
                }
                Console.WriteLine("Aradaki sayıların toplamı : " + ilksayacc);
                Console.ReadLine();
            }
            //girilen n sayısına kadar tüm sayıların faktöriyellerinin toplamını hesaplayan program
            {
                int a = 0;
                Console.WriteLine("girilen n sayı : ");
                int b = Convert.ToInt32(Console.ReadLine());
                int c = 1;
                for (int ab = 1; ab <= b; ab++)
                {
                    a += c = c * ab;
                }
                Console.WriteLine("girilen n sayısına kadar olan sayıların faktöriyellerinin toplamı : " + a);
                Console.ReadLine();
            }
            //girilen sayının karesi 30'dan küçükse 30'dan küçüktür yazdıran, 30'dan büyükse 30'dan
            //büyüktür yazdıran program
            {
                Console.WriteLine("girilen sayı : ");
                int a = Convert.ToInt32(Console.ReadLine());
                int karesonuccc = a * a;
                if (karesonuccc > 30)
                {
                    Console.WriteLine("karesi 30'dan büyüktür.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("karesi 30'dan küçüktür.");
                    Console.ReadLine();
                }
            }


//Kullanıcı tarafından girilen Sayının Tam Kökünü Bulma:

double gs1 = Convert.ToDouble(Console.ReadLine());
for (int i = 1; i < gs1; i++)
{
    if (i * i == gs1)
    {
        Console.WriteLine("Tam Kökü : {0}", i);
        break; // Kök bulunduğunda döngüden çıkılır.
    }
}

//kullanıcının girdiği üslü sayıyı hesaplama:

int a, b;
int sonuc = 1;

Console.Write("Taban sayıyı gir: ");
a = Convert.ToInt32(Console.ReadLine());

Console.Write("Üs sayıyı gir: ");
b = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= b; i++)
{
    sonuc = sonuc * a;
}

Console.WriteLine("Sonuç = " + sonuc);
}

//Belirlenen koordinatlara kutu çizen program

Static void kutu (int x1, int y1, int x2, int y2) 
{
for (int i = y1; i<=y2; i++)
{
Console.SetCursorPosition(i, x1);
Console.WriteLine("*");
Console.SetCursorPosition(i, x2);
Console.WriteLine("*");
}
Console.WriteLine();
}
Static void main(string [] args)
{
kutu(1,1,10,20);
kutu(10,40,15,80);
}

//Bir int dizisi içindeki en büyük elemanı bulup ekrana yazdıran program

Static int enbuyuk(int [] a)
{
İnt enb = a[0];
for(int i=0; i<a.Lenght; i++)
{
İf(a[i]>enb)
enb = a[i];
}
return enb;
}
static void main(string [] args)
{
int [] dizi = new int[]{1,55,3,8,2,4};
Console.WriteLine(enbuyuk(dizi));
}

//10 tane 20 ile 50 arasında rastgele sayı üretip ekrana yazdıran program

static int[] SayiUret(int adet, int min, int max)
{
    Random r = new Random();
    int[] dizi = new int[adet];

    for (int i = 0; i < adet; i++)
    {
        dizi[i] = r.Next(min, max + 1);
    }

    return dizi;
}

static void Main(string[] args)
{
    int[] sayilar = SayiUret(10, 20, 50);

    for (int i = 0; i < sayilar.Length; i++)
    {
        Console.WriteLine(sayilar[i]);
    }
}


        }
    }
}
