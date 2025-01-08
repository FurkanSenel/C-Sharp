using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatörlerle_proje_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*operatörlerle
             * kullanıcı adı ve şifre kontrol etme
             * 
             * kullanıcı adı = admin
             * şifre = 1234
             */
            Console.Write("Kullanıcı adı : ");
            string kullaniciAdi = Console.ReadLine();
            Console.Write("şifre : ");
            string sifre = Console.ReadLine();
            bool kontrol1 = kullaniciAdi == "admin";
            bool kontrol2 = kullaniciAdi != "admin";
            bool kontrol3 = sifre == "1234";
            bool kontrol4 = sifre != "1234";
            Console.WriteLine(kontrol1);
            Console.WriteLine(kontrol3);//istenilen koşula göre kontrol edilir eşit mi veya eşit değil mi?
            Console.ReadLine();
        }
    }
}
