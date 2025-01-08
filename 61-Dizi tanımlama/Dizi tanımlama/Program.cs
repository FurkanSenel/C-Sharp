using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dizi_tanımlama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Dizi tanımlama
            {
                {
                    string[] iha = new string[3];
                    {
                        iha[0] = "AKINCI";
                        iha[1] = "ANKA";
                        iha[2] = "TUSAŞ";
                        foreach (string s in iha)
                        {
                            Console.WriteLine(s);
                        }
                        Console.WriteLine("---------------------------");
                        for (int a = 0; a < iha.Length; a++)
                        {
                            Console.WriteLine(iha[a]);
                        }
                        Console.ReadLine();
                    }
                }
                {
                    string[] iha = new string[3];
                    {
                        iha[0] = "AKINCI";
                        iha[1] = "ANKA";
                        iha[2] = "TUSAŞ";
                        Console.WriteLine(iha[0]);
                        Console.WriteLine(iha[1]);
                        Console.WriteLine(iha[2]);
                    }
                    Console.ReadLine();
                }
                string[] ogrenciListesi = new string[4];
                {
                    ogrenciListesi[0] = "furkan";
                    ogrenciListesi[1] = "emir";
                    ogrenciListesi[2] = "sezar";
                    ogrenciListesi[3] = "iskender";
                    foreach (var item in ogrenciListesi)
                    {
                        Console.WriteLine(item);
                    }
                    Console.WriteLine("----------------------");
                    for (int i = 0; i < ogrenciListesi.Length; i++)
                    {
                        string gelenİsim = ogrenciListesi[i];
                        Console.WriteLine(gelenİsim);
                    }
                    Console.ReadLine();
                }
            }
            //int ile dizi tanımı
            {
                int[] sayilar = new int[5];
                sayilar[0] = 10;
                sayilar[1] = 20;
                sayilar[2] = 30;
                sayilar[3] = 40;
                sayilar[4] = 50;
                for (int i = 0; i < sayilar.Length; i++)
                {
                    Console.WriteLine(sayilar[i]);
                }
                Console.ReadLine();
            }
            //string ile dizi tanımlama
            {
                string[] isimler = { "furkan", "emir", "turgut" };
                Console.WriteLine(isimler[1]);
                Console.ReadLine();
            }
            //string dizisini döngü ile sıralama
            {
                string[] isimler2 = { "furkan", "emir", "turgut" };
                for(int i = 0; i<isimler2.Length; i++)
                {
                    Console.WriteLine(isimler2[i]);
                }
                Console.ReadLine();
            }
            //ondalıklı sayı dizisi tanımlama ve döngü ile sıralama
            {
                double[] ondalikli = { 2.15, 1.34, 7.89, 5.74, 8.93 };
                Console.WriteLine("tanımlanan indeks : "+ondalikli[3]);
                for (int a = 0; a < ondalikli.Length; a++)
                {
                    Console.WriteLine(ondalikli[a]);
                }
                Console.ReadLine();
            }
            //char ile dizi tanımlama
            {
                char[] dizi = { 'a', 'b', 'c', 'd', 'e' };
                Console.WriteLine("tanımlanan indeks : "+dizi[4]);
                for(int b = 0; b < dizi.Length; b++)
                {
                    Console.WriteLine(dizi[b]);
                }
                Console.ReadLine();
            }
            //dizi elemanlarını kullanıcıdan alıp ekrana yazdırma
            {
                int[] sayi = new int[5];
                for(int c = 0; c < sayi.Length; c++)
                {
                    Console.WriteLine("dizinin "+c+". indeksi : ");
                    sayi[c] = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("-------");
                for(int c = 0; c<sayi.Length; c++)
                {
                    Console.WriteLine(sayi[c]); 
                }
                Console.ReadLine();
            }
            //kullanıcının girdiği sayının dizinin içinde olup olmadığını bulan ve varsa kaç tane olduğunu bulan program
            {
                int[] sayilardizi = { 5, 10, 20, 30, 40, 50, 50, 60, 60, 70, 75, 75, 80, 85, 85, 90, 90, 90, 90, 95 };
                int adet = 0;
                Console.WriteLine("sayı girin : ");
                int dizisayi = Convert.ToInt32(Console.ReadLine());
                for(int f = 0; f < sayilardizi.Length; f++)
                {
                    if (dizisayi == sayilardizi[f])
                    {
                        adet++;
                    }
                    
                }
                if (adet == 0)
                {
                    Console.WriteLine("girilen değer dizide bulunamadı.");
                }
                else
                {
                    Console.WriteLine("girilen değer bulundu.");
                    Console.WriteLine("adet : " + adet);
                }
                Console.ReadLine();
            }
            //kullanıcıdan 10 tane değer alan ve kaç adet tek, çift elemanı olduğunu, çift
            //elemanların toplamı ve tek elemanların toplamını ve
            //son olarak çift değerlerin toplamı tek değerlerin toplamından büyükse
            //çift değerlerin toplamı büyüktür yazan, tek değerlerin toplamı
            //çift değerlerin toplamından büyükse tek değerlerin toplamı büyüktür yazan program.
            {
                int[] sayidizisi = new int[10];
                int tekadettoplam = 0;
                int ciftadettoplam = 0;
                int teksayitoplam = 0;
                int ciftsayitoplam = 0;
                for(int z = 0; z<sayidizisi.Length; z++)
                {
                    Console.Write(z+" .index değeri girin : ");
                    int kullanicideger = Convert.ToInt32(Console.ReadLine());
                    sayidizisi[z]=kullanicideger;
                }
                for (int y = 0; y < sayidizisi.Length; y++)
                {
                        if (sayidizisi[y] % 2 == 0)
                        {
                            ciftadettoplam++;
                            ciftsayitoplam += sayidizisi[y];
                        }
                        else
                        {
                            tekadettoplam++;
                            teksayitoplam += sayidizisi[y];
                        }
                }
                Console.WriteLine("------------------");
                if (ciftsayitoplam > teksayitoplam)
                {
                    Console.WriteLine("çift sayıların toplamı büyüktür.");
                }
                else
                {
                    Console.WriteLine("tek sayıların toplamı büyüktür.");
                }
                Console.WriteLine("-------------------------");
                Console.WriteLine("çift sayıların toplamı : " + ciftsayitoplam);
                Console.WriteLine("çift sayıların adedi : " + ciftadettoplam);
                Console.WriteLine("-------------------------");
                Console.WriteLine("tek sayıların toplamı : " + teksayitoplam);
                Console.WriteLine("tek sayıların adedi : " + tekadettoplam);
                Console.ReadLine();
            }
            //int veri tipinde bir dizi oluşturulup kullanıcı dizinin kaç elemanlı olacağı bilgisini
            //verip ve dizi içindeki alanlara değer ataması yapılıp daha sonra dizi içerisindeki
            //elemanların toplamlarını ve ortalamasını ekrana yazdıran uygulama
            {
                Console.WriteLine("Oluşturulmak istenen veri kümesi uzunluğu giriniz : ");
                string uygulamaDiziUzunluk = Console.ReadLine();
                int uygulamaDiziUzunlukİnt = int.Parse(uygulamaDiziUzunluk);
                int[] uygulamaDizi = new int[uygulamaDiziUzunlukİnt];
                for (int uygulamaSayac = 0; uygulamaSayac < uygulamaDizi.Length; uygulamaSayac++)
                {
                    Console.WriteLine("{0}. indexe denk gelen değeri girin : " + uygulamaSayac);
                    uygulamaDizi[uygulamaSayac] = int.Parse(Console.ReadLine());
                }
                Console.WriteLine("Tebrikler dizinin içerisindeki tüm alanları doldurdunuz");
                Console.WriteLine("Dizinin içerisindeki değerler ve toplam, ortalama değeri aşağıdaki gibidir");
                int uygulamaToplam = 0, uygulamaOrtalama = 0;
                foreach (int item in uygulamaDizi)
                {
                    Console.WriteLine(item);
                    uygulamaToplam = uygulamaToplam + item;
                }
                Console.WriteLine("----------------------------------------- ");
                Console.WriteLine(uygulamaToplam);
                Console.WriteLine("Uygulama içerisindeki eleman sayısı : {0}" + uygulamaDizi.Length);
                uygulamaOrtalama = uygulamaToplam / uygulamaDizi.Length;
                Console.WriteLine("Ortalama : {0}" + uygulamaOrtalama);
                Console.ReadLine();
            }
            //20 elemanlı bir int dizi oluşturulsun değerlerinizi random sınıfının next fonksiyonu ile
            //1 - 10 arasındaki değerler ile doldurulsun. Daha sonra dizi içerisindeki elemanları ekrana
            //yazdıran ve ilgili dizi içerisinde kaç tane 4 değeri bulan uygulama
            {
                Random rnd = new Random();
                int[] uygulama2dizi = new int[20];
                for (int uygulama2sayac = 0; uygulama2sayac < uygulama2dizi.Length; uygulama2sayac++)
                {
                    uygulama2dizi[uygulama2sayac] = rnd.Next(1, 10);
                }
                int uygulama2Bul = 0;
                foreach (int item in uygulama2dizi)
                {
                    Console.WriteLine(item);
                    if (item == 4)
                        uygulama2Bul++;
                }
                Console.WriteLine("Dizi içindeki 4 değeri {0}", uygulama2Bul);
                Console.ReadLine();
            }

        }


    }
}
