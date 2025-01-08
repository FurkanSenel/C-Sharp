using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch_case
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Switch kullanımı
             * switch(ifade)
             * {
             * case kontrol1 :
             * çalışacak olan işlemler
             * break;
             * case kontrol2 :
             * çalışacak olan işlemler
             * break;
             * }
             */
            //ocak, şubat ve mart ayının ay numarasını veren kod (switch ile)
            {
                Console.Write("Hangi ay : ");
                string kullanıcıDeger = Console.ReadLine();
                switch (kullanıcıDeger)
                {
                    case "ocak":
                        Console.WriteLine("01");
                        break;
                    case "şubat":
                        Console.WriteLine("02");
                        break;
                    case "mart":
                        Console.WriteLine("03");
                        break;
                    default:
                        Console.WriteLine("Belirtilen değerlerin dışında bir değer girdisi yapıldı.");
                        break;

                }
            }

            //Mini ATM uygulaması (switch case ile)
            //1-Bakiye görüntüle
            //2-Para çek
            //3-Para yatır
            //4-Çıkış yaptır
            //1-2-3-4 dışında bir değer girilmiş ise hata versin.

            {
                int bakiye = 800;

                Console.WriteLine("ATM'ye hoşgeldiniz...");

                Console.WriteLine("Lütfen bir işlem seçiniz");
                Console.WriteLine("1-Bakiye görüntüle");
                Console.WriteLine("2-Para çek");
                Console.WriteLine("3-Para yatır");
                Console.WriteLine("4-çıkış yap");


                string secim = Console.ReadLine();

                switch (secim)  
                {
                    case "1":
                        Console.WriteLine("Bakiyeniz :" + bakiye);
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("çekmek istediğiniz tutarı giriniz");
                        int cekilecek_tutar = Convert.ToInt32(Console.ReadLine());

                        if (cekilecek_tutar > bakiye)
                        {
                            Console.WriteLine("Bakiyenizden fazla para çekemezsiniz");
                            Console.ReadLine();
                        }
                        else
                        {
                            Console.WriteLine("Kalan Bakiyeniz:" + (bakiye - cekilecek_tutar));
                            Console.ReadLine();
                        }
                        break;

                    case "3":
                        Console.WriteLine("yatırmak istediğiniz tutarı giriniz");
                        int yatirilacak_tutar = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Yeni bakiyeniz :" + (bakiye + yatirilacak_tutar));
                        Console.ReadLine();
                        break;

                    case "4":

                        Console.WriteLine("Hesabınızdan çıkış yapılıyor iyi günler");
                        Console.ReadLine();
                        break;

                    default:
                        Console.WriteLine("Lütfen geçerli bir değer giriniz");
                        Console.ReadLine();
                        break;



                }





            }


        }

    }
}

