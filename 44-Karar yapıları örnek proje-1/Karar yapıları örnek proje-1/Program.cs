using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları_örnek_proje_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //karar yapıları örnek proje
            //kullanıcı adı : admin
            //şifre : 12345
            Console.Write("Kullanıcı adı : ");
            string kullaniciadi = Console.ReadLine();
            Console.Write("Şifre : ");
            string sifre = Console.ReadLine();
            if (kullaniciadi == "admin" && sifre == "12345")
            {
                Console.WriteLine("Giriş başarılı..");
            }
            else
            {
                Console.WriteLine("Giriş başarısız..");
            }
            Console.ReadLine();
            
        }
    }
}
