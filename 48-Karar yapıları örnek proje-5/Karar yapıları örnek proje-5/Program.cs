using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları_örnek_proje_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Kullanıcı kodu = AA - BB - CC
             * admin yetkisine sahipsiniz
             * kullanıcı kodu = DD
             * Güçlü kullanıcı yetkisine sahipsiniz
             * Kullanıcı kodu = FF - EE - GG
             * Standart kullanıcı yetkisine sahipsiniz
             * Farklı bir giriş olursa : Hatalı kullanıcı kodu
             */
            Console.Write("Kullanıcı kodu giriniz : ");
            string a = Console.ReadLine();
            if(a == "AA"|| a == "BB"||a == "CC")
            {
                Console.WriteLine("ADMİN YETKİSİNE SAHİPSİNİZ..");
            }
            else if(a == "DD")
            {
                Console.WriteLine("GÜÇLÜ KULLANICI YETKİSİNE SAHİPSİNİZ..");
            }
            else if( a == "FF" || a == "EE" || a == "GG")
            {
                Console.WriteLine("STANDART KULLANICI YETKİSİNE SAHİPSİNİZ..");
            }
            else
            {
                Console.WriteLine("HATALI KULLANICI KODU..");
            }
            Console.ReadLine();

            /*Kullanıcı kodu = ZZ - HH - EE
            * admin yetkisine sahipsiniz
            * kullanıcı kodu = RR
            * Güçlü kullanıcı yetkisine sahipsiniz
            * Kullanıcı kodu = XX - VV - UU
            * Standart kullanıcı yetkisine sahipsiniz
            * Farklı bir giriş olursa : Hatalı kullanıcı kodu
            * (SWİTCH İLE)
            */
            {
                Console.Write("Kullanıcı kodu : ");
                string b = Console.ReadLine();
                switch(b)
                {
                    case "ZZ":
                    case "HH":
                    case "EE":
                        Console.WriteLine("Admin yetkisine sahipsiniz..");
                        break;
                    case "RR":
                        Console.WriteLine("Güçlü kullanıcı yetkisine sahipsiniz..");
                        break;
                    case "XX":
                    case "VV":
                    case "UU":
                        Console.WriteLine("Standart kullanıcı yetkisine sahipsiniz..");
                        break;
                    default:
                        Console.WriteLine("Hatalı kullanıcı kodu..");
                        break;
                }
                Console.ReadLine();
            }
        }
    }
}
