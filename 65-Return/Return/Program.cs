// See https://aka.ms/new-console-template for more information
//Parametre alan - geriye değer döndüren metot tanımlama..
//return anahtar kelimesi
//metot tanımlama
{
    int dondurulendeger = toplamayap(6, 9);

    if (dondurulendeger > 10)
    {
        Console.WriteLine("döndürülen değer 10'dan büyüktür.");
    }
    else
    {
        Console.WriteLine("döndürülen değer 10'dan küçüktür.");
    }

    static int toplamayap(int sayi1, int sayi2)
    {
        int sonuc = sayi1 + sayi2;
        return sonuc;
    }
    Console.ReadLine();
    {

        string gelendegerler = isimverenkdöndur("furkan ", "mavi");
        Console.WriteLine(gelendegerler);

        static string isimverenkdöndur(string isim, string renk)
        {
            return isim + "" + renk;
        }
        Console.ReadLine();
    }
    //metot ile girilen return ile döndürülen sayının karesini alıp sayının karesinin 25'den büyüktür yada
    //25'den küçüktür diye yazdıran program
    {
        Console.WriteLine("bir sayı girin.");
        int sayi = Convert.ToInt32(Console.ReadLine());
        int karedeger = kareal(sayi);
        if (karedeger > 25)
        {
            Console.WriteLine("karesi 25'den büyüktür.");
        }
        else
        {
            Console.WriteLine("25'den küçüktür.");
        }
        Console.ReadLine();
    }
    static int kareal(int a)
    {
        return a * a;
    }
}
