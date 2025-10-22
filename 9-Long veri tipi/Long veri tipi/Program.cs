using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Long_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Long veri tipi -9.223.372.036.775.808 ile 9.223.372.036.775.807 arasında değer depolayabilmektedir.

            long birinciDegisken = 575000;
            long ikinciDegisken = -500;
            long ucuncuDegisken = -2202350356;
            long dorduncuDegisken = 95504059690909653;
            Console.WriteLine(birinciDegisken);
            Console.WriteLine(ikinciDegisken);
            Console.WriteLine(ucuncuDegisken);
            Console.WriteLine(dorduncuDegisken);
            Console.ReadLine();

            //Long veri tipinde aritmetik işlemler
            long ab = 109;
            long ba = 45780;
            long sonuc = ab + ba;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            long ac = 90437190;
            long ad = 2059201;
            long sonuc2 = ac - ad;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            long af = 2052;
            long an = 1948;
            long sonuc3 = af * an;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            long az = 9328987;
            long bs = 18;
            long sonuc4 = az / bs;
            Console.WriteLine(sonuc4);
            Console.ReadLine();

            long bz = 200;
            long bn = 3;
            long sonuc5 = bz % bn;
            Console.WriteLine(sonuc5);
            Console.ReadLine();

            //Long veri tipinde maksimum ve minimum değer alma

            long MaxDeger = long.MaxValue;
            long MinDeger = long.MinValue;
            Console.WriteLine(MaxDeger);
            Console.WriteLine(MinDeger);
            Console.ReadLine();

            //Long veri tipinde aritmetik işlem kontrol etme

            long zb = 10;
            long cb = 20;
            bool kontrol = zb * cb == 200;
            Console.WriteLine(kontrol);
            Console.ReadLine();

            long ec = 100;
            long tb = 20;
            bool kontrol2 = ec / tb == 7;
            Console.WriteLine(kontrol2);
            Console.ReadLine();


//ulong

{
            ulong birinci = 123;
            ulong ikinci = 1234567890123;
            ulong maxUlongDegeri = ulong.MaxValue;
            ulong minUlongDegeri = ulong.MinValue;
 
            Console.WriteLine("Birinci degisken: " + birinci);
            Console.WriteLine("Ikinci degisken: " + ikinci);
            Console.WriteLine("Maksimum deger: " + maxUlongDegeri);
            Console.WriteLine("Minimum deger: " + minUlongDegeri);
        }









        }
    }
}
