// See https://aka.ms/new-console-template for more information
{
    {
        //parametresiz - geriye değer döndüren metot tanımlama

        furkan();
        adyazdir();

    }
    static void furkan()

    {
        Console.WriteLine("merhaba dünya :");
        Console.ReadLine();
    }
    static void adyazdir()
    {
        Console.WriteLine("furkan");
        Console.ReadLine();
    }
    //Parametre alan - geriye değer döndürmeyen metot yazma
    //istenildiği kadar parametre girilebilir. İlk önce veri tipi girilir sonra ismi
    //girilir.
    //aynı isim farklı metotlara girilebilir.

    {
        toplamayap(5, 7);

        static void toplamayap(int sayi1, int sayi2)
        {
            Console.WriteLine("gönderilen sayıların toplamı : " + (sayi1 + sayi2));
            Console.ReadLine();
        }
        carpmayap(8, 10, 6);
        static void carpmayap(int sayi1, int sayi2, int sayi3)
        {
            Console.WriteLine("sayıların çarpımı : " + (sayi1 * sayi2 * sayi3));
            Console.ReadLine();
        }
        isimverenkyazdır("furkan", "mavi");
        static void isimverenkyazdır(string isim, string renk)
        {
            Console.WriteLine("isim ve renk : " + isim + " ve " + renk);
            Console.ReadLine();
        }
    }
    //return ile girilen sayının tek mi çift mi olduğunu bulan program
    {
        Console.WriteLine("bir sayı girin.");
        int sayi = Convert.ToInt32(Console.ReadLine());
        sayial(sayi);
        Console.ReadLine();
    }
    static void sayial(int a)
    {
        if (a % 2 == 0)
        {
            Console.WriteLine("sayı çifttir.");
        }
        else
        {
            Console.WriteLine("sayı tektir.");
        }
    }
    //kullanıcıdan alınan 2 tane sayının hangisinin yada küçük olduğunu yazdıran program
    {
        Console.Write("birinci sayı : ");
        int sayi = Convert.ToInt32(Console.ReadLine());
        Console.Write("ikinci sayıyı giriniz : ");
        int sayi2 = Convert.ToInt32(Console.ReadLine());
        kontrol(sayi, sayi2);
        Console.ReadLine();
    }
    static void kontrol(int a, int b)
    {
        if (a > b)
        {
            Console.WriteLine("1.sayı 2.sayıdan büyüktür..");
        }
        else if (a == b)
        {
            Console.WriteLine("iki sayının değeri eşittir.");
        }
        else
        {
            Console.WriteLine("1.sayı 2.sayıdan küçüktür.");
        }
    }
}
