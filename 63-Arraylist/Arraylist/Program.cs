using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Arraylist
{
    class Program
    {
        static void Main(string[] args)  
        {
            {
                //AddRange : listenin geçerli öğeleri listenin sonuna eklenir ve tüm öğeler yinelenir.
                //tek değer ekleme
                int Capacity = 0;
                int Count = 0;
                string[] isimler = new string[10];
                ArrayList A1 = new ArrayList();
                A1.Add("TUSAŞ");
                Capacity = A1.Capacity;
                Count = A1.Count;
                A1.Add(220);
                //birden fazla değer ekleme işlemi
                ArrayList A2 = new ArrayList();
                A2.Add("TB2");
                A2.Add("BAYRAKTAR");
                A1.AddRange(A2);
                Capacity = A1.Capacity;
                Count = A1.Count;
                //koleksiyon içindeki değere ulaşmak
                object o1 = A1[3].ToString();
                string s1 = A1[3].ToString();
                A1[3] = "furkan";
                #region Arraylist sıralama
                #endregion
                //arraylist içindeki değeri silme
                A1.RemoveAt(1);
                A1.Remove(2);
                A1.Remove("furkan");
                //dizinin mevcut elemanlarını ters olarak sıralama
                A1.Reverse();
                //a-z sıralama
                A1.Sort();
                //koleksiyonlar yardımcı komutları
                //contains : Belirtilen karşılaştırma kurallarını kullanarak belirtilen karakterin bu dize içinde olup
                //olmadığını belirten bir değer döndürür.
                bool kontrol1 = A1.Contains("furkan");
                bool kontrol3 = A1.Contains(900);
                if (A1.Contains("emir"))
                {
                    int indexDegeri = A1.IndexOf("emir");
                    A1.RemoveAt(indexDegeri);
                }
            }
            
            {
                string kullaniciSecim = Console.ReadLine();
                ArrayList degerListesi = new ArrayList();
                do
                {
                    Console.WriteLine("MENÜ");
                    Console.WriteLine("1 - DEĞER EKLE");
                    Console.WriteLine("2 - DEĞER LİSTELE");
                    Console.WriteLine("3 - DEĞER ARA");
                    Console.WriteLine("4 - DEĞER DÜZENLE");
                    Console.WriteLine("5 - DEĞER SİL");
                    Console.WriteLine("6 - UYGULAMA ÇIKIŞ");
                    Console.Write("SEÇİNİZ : ");
                    String kullanicisecim = Console.ReadLine();
                    ArrayList degerListesi = new ArrayList();
                    switch (kullanicisecim)
                    {
                        case "1":
                            Console.WriteLine("lütfen eklemek istediğiniz değeri giriniz : ");
                            string kullaniciDeger = Console.ReadLine();
                            degerListesi.Add(kullaniciDeger);
                            Console.WriteLine("değeriniz başarılı bir şekilde eklendi.");
                            System.Threading.Thread.Sleep(2000);
                            break;
                        case "2":
                            for (int i = 0; i < degerListesi.Count; i++)
                            {
                                Console.WriteLine("{0}. değer = {1}", i, degerListesi);
                            }
                            Console.WriteLine("devam etmek için bir tuşa basın.");
                            Console.ReadLine();
                            break;
                        case "3":
                            Console.WriteLine("aramak istediğiniz değeri giriniz");
                            string kullaniciAramaDeger = Console.ReadLine();
                            bool kontrol3 = degerListesi.Contains(kullaniciAramaDeger);
                            if (kontrol3)
                            {
                                int bulunanİndex = degerListesi.IndexOf(KullaniciAramaDeger);
                                string bulunanDeger = degerListesi(bulunanİndex).ToString();
                                Console.WriteLine("değeriniz bulundu : index sırası :{0} - değer : {1}"
                                    , bulunanİndex, bulunanDeger);
                            }
                            else
                            {
                                Console.WriteLine("aradığınız kriterlerde bir değer bulunamadı.");
                            }
                            System.Threading.Thread.Sleep(2000);
                            break;
                        case "4":
                            Console.WriteLine("Güncellemek istediğiniz değeri giriniz : ");
                            string kullaniciDuzenlenecekDeger = Console.ReadLine();
                            Console.WriteLine("{0} değerini hangi değer ile güncellemek istiyorsunuz."
                                ,kullaniciDuzenlenecekDeger);
                            string kullaniciYeniDeger = Console.ReadLine();
                            if (degerListesi.Contains(kullaniciDuzenlenecekDeger))
                            {
                                int kullaniciHedefİndex = degerListesi.IndexOf(kullaniciDuzenlenecekDeger);
                                degerListesi[kullaniciHedefİndex] = kullaniciYeniDeger;
                                Console.WriteLine("değeriniz güncellendi");
                            }
                            else
                            {
                                Console.WriteLine("aradığınız değer liste içinde bulunamadı.");
                            }
                            System.Threading.Thread.Sleep(2000);
                            break;
                        case "5":

                            break;
                        default:
                            break;
                    }
                } while (kullaniciSecim != "6");
                
            }


            ArrayList koleksıyon = new ArrayList();

            koleksıyon.Add("furkan");
            koleksıyon.Add("emir");
            koleksıyon.Add("turgut");
            koleksıyon.Add("fatma");

            ArrayList rakamlar = new ArrayList();
            rakamlar.Add(10);
            rakamlar.Add(12);
            rakamlar.Add(8);
            rakamlar.Add(13);
            rakamlar.Add(6);

            //ArrayList koleksiyon içerisinde parametre olarak girilen değeri arar. Dinamik olarak
            //büyüyüp küçülen, farklı değişken türlerini ve nesneleri depolayabilen koleksiyon tabanlı
            //bir sınıftır.
            //count eleman sayısını gösterir.
            //remove ile istenilen obje kaldırılır.
            //koleksıyon.Clear(); clear metodu dizinin içindeki elemanları temizler.
            //contains ile istenilen objenin olup olmadığı kontrol edilebilir. contains türkçede içermek
            //anlamına geliyor. Yani dizide istenilen objenin içerip içermemesi gibi yorumlanabilir.

            //indexOf metodu objenin kaçıncı indexte olduğunu gösterir.
            //insert metoduyla istenilen index numarasına istenilen obje eklenebilir.
            //reverse metodu diziyi ters çevirir. Sondan başlatır.
            //sort metodu diziyi küçükten büyüğe sıralar.
            int index2 = koleksıyon.IndexOf("furkan");
            int index = koleksıyon.IndexOf("emir");
            bool kontrol = koleksıyon.Contains("furkan");
            bool kontrol2 = koleksıyon.Contains("mehmet");
            koleksıyon.Reverse();
            koleksıyon.Remove("fatma");
            koleksıyon.Insert(2, "neslihan");
            int count = koleksıyon.Count;

            foreach (var a in koleksıyon)
            {
                Console.WriteLine(a);
            }
            rakamlar.Sort();
            foreach (var b in rakamlar)
            {
                Console.WriteLine(b);
            }
            Console.WriteLine("Dizinin eleman sayısı : " + count);
            Console.WriteLine("İndex numarası : " + index);
            Console.WriteLine("İndex numarası : " + index2);
            Console.WriteLine("Var mı ? " + kontrol);
            Console.WriteLine("Var mı ? " + kontrol2);
            Console.ReadLine();
            {
                //metodu stringe çevirme
                int c = 20;
                c.ToString();
                Console.WriteLine(c);
                Console.ReadLine();
            }
        }
    }
}
