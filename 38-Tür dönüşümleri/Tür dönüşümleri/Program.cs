using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tür_dönüşümleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            //Bilinçli tür dönüşümü
            byte sayi1 = 100;
            int sayi2 = sayi1;
            Console.WriteLine(sayi2);
            Console.ReadLine();

            //Bilinçsiz tür dönüşümü
            int sayi3 = 300;
            byte sayi4 = (byte)sayi3;
            Console.WriteLine(sayi4);
            Console.ReadLine();

            int a = 5;
            byte b = (byte)a;
            Console.WriteLine(b.GetType());
            Console.WriteLine(b);
            Console.ReadLine();

            //GetType, türünü alan bir fonksiyondur. Yani değişkenin içindeki tür nedir onu gösterir.

            int c = 100;
            int d = 200;
            byte e = (byte)c;
            byte f = (byte)d;
            Console.WriteLine(e.GetType());
            Console.WriteLine(f.GetType());
            Console.WriteLine(e);
            Console.WriteLine(f);
            Console.ReadLine();

            int ba = 600;
            int ab = -600;
            byte cd = (byte)ba;
            byte bd = (byte)ab;
            Console.WriteLine(cd.GetType());
            Console.WriteLine(bd.GetType());
            Console.WriteLine(cd);
            Console.WriteLine(bd);
            Console.ReadLine();

            //byte veri tipi 0-255 değerlerini tutar. bu yüzden değer aralığında olmayan sayılara
            //tutabileceği hale getirene kadar 256 ekler veya çıkarır.
            //600' den 2 defa 256 çıkarınca tutabileceği değer ortaya çıktı ve o değeri yazdı.
            //-600 değerine tutabileceği değeri bulana kadar 256 ekler ve tutabileceği değer çıkınca
            //o değeri yazdırır. Yazılımda değer kaybı diye kural vardır.Tutulamayan verilerde
            //Değer kaybı yaşanır.

            //Long veri tipinden int veri tipine dönüştürürken de değer kaybı olur. Çünkü long veri tipini
            //tutacak değerler daha yüksek olur.

            long abcd = 1050590594;
            long bcda = 34934980;
            int acb = Convert.ToInt32(abcd);
            int bcz = Convert.ToInt32(bcda);
            Console.WriteLine(acb.GetType());
            Console.WriteLine(bcz.GetType());
            Console.WriteLine(acb);
            Console.WriteLine(bcz);
            Console.ReadLine();

            //string veri tipinden int veri tipine dönüştürme.
            //kullanıcıdan alınan değerler string veri tipinde olur.

            string sayi7 = "1";
            string sayi8 = "2";
            int abc = int.Parse(sayi7);
            int bca = int.Parse(sayi8);
            Console.WriteLine(abc + bca);
            Console.ReadLine();

            string zbc = "184";
            string rbc = "274";
            int sayiint1 = int.Parse(zbc);
            int sayiint2 = Convert.ToInt32(rbc);
            Console.WriteLine(sayiint1 + sayiint2);
            Console.ReadLine();

            string sayi13 = "13";
            string sayi14 = "24";
            int bz = Convert.ToInt32(sayi13);
            int zb = Convert.ToInt32(sayi14);
            Console.WriteLine(bz.GetType());
            Console.WriteLine(zb.GetType());
            Console.WriteLine(bz);
            Console.WriteLine(zb);
            Console.WriteLine("ikisinin toplamı: " + (bz + zb));
            Console.ReadLine();

            //int veri tipinden string veri tipine dönüştürme

            int sayi5 = 28;
            int sayi6 = 25;
            string azb = sayi5.ToString();
            string bza = sayi6.ToString();
            Console.WriteLine(azb.GetType());
            Console.WriteLine(bza.GetType());
            Console.WriteLine(azb + bza);
            Console.ReadLine();

            //double veri tipinden int veri tipine dönüştürme

            double sayi17 = 5.22;
            int aab = Convert.ToInt32(sayi17);
            Console.WriteLine(sayi7.GetType());
            Console.WriteLine(aab.GetType());
            Console.WriteLine(aab);
            Console.ReadLine();

            string metin1 = "true";
            bool b1 = bool.Parse(metin1);
            bool b2 = Convert.ToBoolean(metin1);
            Console.WriteLine(b1);
            Console.WriteLine(b2);
            Console.ReadLine();

            //int tam sayı olduğundan tür dönüşümü olduktan sonra noktadan sonraki değeri almaz.

            Console.WriteLine("lütfen yaşınızı giriniz");
            string kullanici_yas = Console.ReadLine();
            int kullanici_yas2 = int.Parse(kullanici_yas);
            int kullanici_yas3 = Convert.ToInt32(kullanici_yas);
            Console.WriteLine(kullanici_yas2);
            Console.WriteLine(kullanici_yas3);
            Console.ReadLine();

                //kullanıcıdan 2 tane sayı alan ve ikisinin toplamını ve türünü alıp ekrana yazdıran
                //program.

                Console.WriteLine("birinci sayıyı giriniz");
            string sayi23 = Console.ReadLine();
            Console.WriteLine("ikinci sayıyı giriniz");
            Console.WriteLine(sayi13.GetType());
            string sayi24 = Console.ReadLine();
            Console.WriteLine(sayi14.GetType());
            int sayi1int = Convert.ToInt32(sayi23);
            int sayi2int = int.Parse(sayi24);
            Console.WriteLine(sayi2int.GetType());
            Console.WriteLine("iki sayının toplamı: " + (sayi1int + sayi2int));
            Console.ReadLine();


        }
    }
}
