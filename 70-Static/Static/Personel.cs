using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static
{
    public class Personel
    {
        public static void isimyazdir()
        {
            Console.WriteLine("furkan");
            Console.ReadLine();
        }
        public static void sayilarTopla(int sayi1, int sayi2)
        {
            Console.WriteLine("iki sayıların toplamı : " + (sayi1 + sayi2));
        }

        //static olmadan
        //public void isimyazdir2()
        //{
        //  Console.WriteLine("furkan");  
        //}

    }

}
