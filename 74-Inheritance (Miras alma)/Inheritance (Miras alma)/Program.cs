namespace Inheritance__Miras_alma_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kedi kedi = new Kedi();
            kedi.hayvan_isim = "Titan";
            kedi.hayvan_cinsiyet = "erkek";
            kedi.hayvan_rengi = "beyaz";
            kedi.hayvan_yas = 6;
            kedi.kedinin_göz_rengi = "kahverengi";

            kedi.hayvanbilgisigöster();
            kedi.kedi();
            Console.ReadLine();
        }
    }
}
