using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tür_dönüşümleri_örnek_proje_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //soru 1 : String olarak verilen değeri bool veri tipine dönüştürün.
            { 
            string metin1 = "true";
            bool b1 = bool.Parse(metin1);
            bool b2 = Convert.ToBoolean(metin1);
            Console.WriteLine(b1);
            Console.WriteLine(b2);
            Console.ReadLine();
            }
            //soru 2 : int içerisinde olan 100 değerini byte ve float değişken tiplerine dönüştürün.
            {
                int s1 = 100;
                byte d1 = Convert.ToByte(s1); //bilinçsiz tür dönüşümü
                float f1 = Convert.ToSingle(s1); //bilinçli tür dönüşümü
                Console.WriteLine(d1);
                Console.WriteLine(f1);
                Console.ReadLine();
            }
            // soru 3 : byte değişken içerisinde olan tipi decimal değişken tipine dönüştürün.
            {
                byte b1 = 100;
                decimal d1 = Convert.ToDecimal(b1);
                decimal d2 = b1;
                Console.WriteLine(d1); //bilinçli tür dönüşümü
                Console.WriteLine(d2);
                Console.ReadLine();
            }
        }


    }
}
